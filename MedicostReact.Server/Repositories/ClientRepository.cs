using MedicostReact.Server.Data;
using MedicostReact.Server.DTOs.Request;
using MedicostReact.Server.Exceptions;
using MySql.Data.MySqlClient;
using System.Data;
using System.Data.Common;

namespace MedicostReact.Server.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly DbConnectionFactory _dbFactory;

        public ClientRepository(DbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        // ✅ Fixed — DbDataReader (base class) use kiya, MySqlDataReader nahi
        private static List<Dictionary<string, object?>> ReadAll(DbDataReader reader)
        {
            var result = new List<Dictionary<string, object?>>();
            while (reader.Read())
            {
                var row = new Dictionary<string, object?>();
                for (int i = 0; i < reader.FieldCount; i++)
                    row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                result.Add(row);
            }
            return result;
        }

        private static async Task<List<Dictionary<string, object?>>> ReadAllAsync(DbDataReader reader)
        {
            var result = new List<Dictionary<string, object?>>();
            while (await reader.ReadAsync())
            {
                var row = new Dictionary<string, object?>();
                for (int i = 0; i < reader.FieldCount; i++)
                    row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                result.Add(row);
            }
            return result;
        }

        #region Client Profile

        public async Task<object> GetProfileAsync(int clientId, int hospitalId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("client_profile_master_view", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@regid", clientId);
            cmd.Parameters.AddWithValue("@roleid", hospitalId);

            using var reader = await cmd.ExecuteReaderAsync();
            var result = await ReadAllAsync(reader);

            if (result.Count == 0)
                throw new NotFoundException("Profile not found.");

            return result[0];
        }

        public async Task<bool> ProfileExistsAsync(int clientId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM client_profile_master WHERE c_reg_id = @clientId", conn);
            cmd.Parameters.AddWithValue("@clientId", clientId);

            return Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
        }

        public async Task<bool> CreateProfileAsync(int clientId, int hospitalId, ClientProfileRequestDto request, string? logoPath)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();
            using var transaction = await conn.BeginTransactionAsync();

            try
            {
                // Step 1: Main profile insert
                int profileId;
                using (var cmd = new MySqlCommand("client_profile_master_insert", conn, (MySqlTransaction)transaction)
                {
                    CommandType = CommandType.StoredProcedure
                })
                {
                    cmd.Parameters.AddWithValue("@p_c_role_id", hospitalId);
                    cmd.Parameters.AddWithValue("@p_c_reg_id", clientId);
                    cmd.Parameters.AddWithValue("@p_c_profile_name", request.FullName ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_c_profile_slug", request.Slug ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_c_profile_logo", logoPath ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_c_profile_bio", request.Bio ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_c_profile_phone", request.Phone ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_c_profile_email", request.Email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_c_profile_map_url", request.MapUrl ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_c_profile_workingHours", request.WorkingHours ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_c_profile_sts", 1);
                    cmd.Parameters.AddWithValue("@p_c_profile_sess", Guid.NewGuid().ToString());
                    cmd.Parameters.AddWithValue("@p_created", DateTime.UtcNow);
                    cmd.Parameters.AddWithValue("@p_c_profile_establish_year", request.EstablishYear ?? (object)DBNull.Value);

                    var scalar = await cmd.ExecuteScalarAsync();
                    profileId = Convert.ToInt32(scalar);
                }

                if (profileId == 0)
                    throw new AppValidationException("Profile insert failed — profile_id not returned.");

                // Step 2: Role-specific insert
                await InsertRoleDataAsync(conn, (MySqlTransaction)transaction, profileId, hospitalId, request);

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateProfileAsync(int clientId, int hospitalId, ClientProfileRequestDto request, string? logoPath)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();
            using var transaction = await conn.BeginTransactionAsync();

            try
            {
                // Existing logo preserve karo
                string? finalLogoPath = logoPath;
                if (finalLogoPath == null)
                {
                    using var logoCmd = new MySqlCommand(
                        "SELECT c_profile_logo FROM client_profile_master WHERE c_profile_id = @pid",
                        conn, (MySqlTransaction)transaction);
                    logoCmd.Parameters.AddWithValue("@pid", request.ProfileId);
                    finalLogoPath = (await logoCmd.ExecuteScalarAsync())?.ToString();
                }

                using (var cmd = new MySqlCommand("client_profile_master_update", conn, (MySqlTransaction)transaction)
                {
                    CommandType = CommandType.StoredProcedure
                })
                {
                    cmd.Parameters.AddWithValue("@p_c_profile_id", request.ProfileId);
                    cmd.Parameters.AddWithValue("@p_c_role_id", hospitalId);
                    cmd.Parameters.AddWithValue("@p_c_reg_id", clientId);
                    cmd.Parameters.AddWithValue("@p_c_profile_name", request.FullName ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_c_profile_slug", request.Slug ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_c_profile_logo", finalLogoPath ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_c_profile_bio", request.Bio ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_c_profile_phone", request.Phone ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_c_profile_email", request.Email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_c_profile_map_url", request.MapUrl ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_c_profile_workingHours", request.WorkingHours ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_c_profile_establish_year", request.EstablishYear ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_c_profile_sts", 1);
                    cmd.Parameters.AddWithValue("@p_c_profile_sess", Guid.NewGuid().ToString());
                    cmd.Parameters.AddWithValue("@p_updated", DateTime.UtcNow);

                    await cmd.ExecuteNonQueryAsync();
                }

                await UpdateRoleDataAsync(conn, (MySqlTransaction)transaction, hospitalId, request);

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> DeleteProfileAsync(int clientId, int hospitalId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();
            using var transaction = await conn.BeginTransactionAsync();

            try
            {
                // Profile ID fetch karo
                using var getCmd = new MySqlCommand(
                    "SELECT c_profile_id FROM client_profile_master WHERE c_reg_id = @clientId",
                    conn, (MySqlTransaction)transaction);
                getCmd.Parameters.AddWithValue("@clientId", clientId);
                var scalar = await getCmd.ExecuteScalarAsync();

                if (scalar == null)
                    throw new NotFoundException("Profile not found.");

                var profileId = Convert.ToInt32(scalar);

                // Role table delete
                var roleTable = hospitalId switch
                {
                    1 => ("role_hospital_master", "h_profile_id"),
                    2 => ("role_clinical_lab", "cl_profile_id"),
                    3 => ("role_diagnostic_center", "dc_profile_id"),
                    4 => ("role_doctorclinic_master", "doctor_profile_id"),
                    _ => throw new AppValidationException($"Invalid role: {hospitalId}")
                };

                using (var cmd = new MySqlCommand(
                    $"DELETE FROM {roleTable.Item1} WHERE {roleTable.Item2} = @profileId",
                    conn, (MySqlTransaction)transaction))
                {
                    cmd.Parameters.AddWithValue("@profileId", profileId);
                    await cmd.ExecuteNonQueryAsync();
                }

                // Main profile delete
                using (var cmd = new MySqlCommand(
                    "DELETE FROM client_profile_master WHERE c_profile_id = @profileId",
                    conn, (MySqlTransaction)transaction))
                {
                    cmd.Parameters.AddWithValue("@profileId", profileId);
                    await cmd.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<string?> GetSlugByProfileIdAsync(int profileId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = new MySqlCommand(
                "SELECT c_profile_slug FROM client_profile_master WHERE c_profile_id = @profileId", conn);
            cmd.Parameters.AddWithValue("@profileId", profileId);
            return (await cmd.ExecuteScalarAsync())?.ToString();
        }

        #endregion

        #region Client Documents

        public async Task<object> GetDocumentsAsync(int clientId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = new MySqlCommand("client_documents_master_view", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@sts", 1);
            cmd.Parameters.AddWithValue("@sess", DBNull.Value);
            cmd.Parameters.AddWithValue("@id", clientId);
            using var reader = await cmd.ExecuteReaderAsync();
            return await ReadAllAsync(reader);
        }

        public async Task<bool> UploadDocumentAsync(int clientId, string documentName, string? filePath)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            var now = DateTime.UtcNow;
            var financialYear = $"{now.Year}-{(now.Year + 1).ToString()[^2..]}";

            using var cmd = new MySqlCommand("client_documents_master_insert", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_doc_clientId", clientId);
            cmd.Parameters.AddWithValue("@p_doc_name", documentName);
            cmd.Parameters.AddWithValue("@p_document", filePath ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_doc_session", financialYear);
            cmd.Parameters.AddWithValue("@p_doc_sts", 1);
            cmd.Parameters.AddWithValue("@p_doc_created", DateTime.UtcNow);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteDocumentAsync(int clientId, int documentId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = new MySqlCommand(@"
                UPDATE client_documents_master
                SET c_doc_sts = 0, c_updated = @updated
                WHERE c_doc_id = @documentId AND c_doc_clientId = @clientId", conn);
            cmd.Parameters.AddWithValue("@documentId", documentId);
            cmd.Parameters.AddWithValue("@clientId", clientId);
            cmd.Parameters.AddWithValue("@updated", DateTime.UtcNow);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        #endregion

        #region Hospital Search

        public async Task<object> GetHospitalsAsync(string? country, int? serviceId, int? hospitalId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = new MySqlCommand("role_hospital_master_search", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@ctry", string.IsNullOrWhiteSpace(country) ? DBNull.Value : country);
            cmd.Parameters.AddWithValue("@sid", serviceId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@id", hospitalId ?? (object)DBNull.Value);

            using var reader = await cmd.ExecuteReaderAsync();
            var rows = await ReadAllAsync(reader);

            var grouped = rows
                .GroupBy(r => r["c_profile_id"])
                .Select(g =>
                {
                    var first = g.First();
                    var hospital = new Dictionary<string, object?>(first);

                    var packageKeys = new[]
                    {
                "client_package_id", "client_package_service_id", "client_package_name",
                "client_package_description", "client_package_base_price", "client_package_base_currency",
                "client_package_duration", "client_package_created_by", "client_package_date",
                "client_package_closed", "client_package_image", "client_package_sess",
                "client_package_sts", "client_package_created_at", "client_package_updated_At"
                    };

                    foreach (var key in packageKeys)
                        hospital.Remove(key);

                    hospital["packages"] = g.Select(row =>
                        packageKeys.ToDictionary(k => k, k => row.ContainsKey(k) ? row[k] : null)
                    ).ToList();

                    return hospital;
                }).ToList();

            // ✅ Single hospital ho toh direct object return karo
            if (hospitalId.HasValue)
                return grouped.FirstOrDefault() ?? throw new NotFoundException("Hospital not found.");

            return grouped;
        }
        #endregion

        #region Client Services

        public async Task<object> GetServicesAsync()
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = new MySqlCommand("client_services_master_view", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            using var reader = await cmd.ExecuteReaderAsync();
            return await ReadAllAsync(reader);
        }

        public async Task<bool> CreateServiceAsync(int clientId, ClientMedicalServiceRequestDto request, string? imagePath)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = new MySqlCommand("client_services_master_insert", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_client_reg_id", clientId);
            cmd.Parameters.AddWithValue("@p_client_service_cat", request.ServiceCategory);
            cmd.Parameters.AddWithValue("@p_client_service", request.Service);
            cmd.Parameters.AddWithValue("@p_client_service_title", request.ServiceTitle);
            cmd.Parameters.AddWithValue("@p_client_service_des", request.ServiceDescription);
            cmd.Parameters.AddWithValue("@p_client_service_date", request.ServiceDate);
            cmd.Parameters.AddWithValue("@p_client_service_sts", 1);
            cmd.Parameters.AddWithValue("@p_client_service_sess", 1);
            cmd.Parameters.AddWithValue("@p_created", DateTime.UtcNow);
            cmd.Parameters.AddWithValue("@p_client_service_image", imagePath ?? (object)DBNull.Value);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> UpdateServiceAsync(int clientId, ClientMedicalServiceRequestDto request, string? imagePath)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = new MySqlCommand("client_services_master_update", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_client_service_id", request.ServiceId);
            cmd.Parameters.AddWithValue("@p_client_reg_id", clientId);
            cmd.Parameters.AddWithValue("@p_client_service_cat", request.ServiceCategory);
            cmd.Parameters.AddWithValue("@p_client_service", request.Service);
            cmd.Parameters.AddWithValue("@p_client_service_title", request.ServiceTitle);
            cmd.Parameters.AddWithValue("@p_client_service_des", request.ServiceDescription);
            cmd.Parameters.AddWithValue("@p_client_service_sts", 1);
            cmd.Parameters.AddWithValue("@p_client_service_sess", 1);
            cmd.Parameters.AddWithValue("@p_updated", DateTime.UtcNow);
            cmd.Parameters.AddWithValue("@p_client_service_image", imagePath ?? (object)DBNull.Value);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteServiceAsync(int serviceId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = new MySqlCommand("client_services_master_delete", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_client_service_id", serviceId);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        #endregion

        #region Client Packages

        public async Task<object> GetPackagesAsync(int clientId, int? packageId, int? serviceId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = new MySqlCommand("client_packages_view", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            // Single fetch ho toh sts filter mat lao, list ho toh sirf active
            cmd.Parameters.AddWithValue("@sts", packageId.HasValue ? DBNull.Value : (object)"1");
            cmd.Parameters.AddWithValue("@rid", clientId);
            cmd.Parameters.AddWithValue("@id", packageId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@sid", serviceId ?? (object)DBNull.Value);

            using var reader = await cmd.ExecuteReaderAsync();
            return await ReadAllAsync(reader);
        }

        #endregion

        #region Private Helpers

        private static async Task InsertRoleDataAsync(
            MySqlConnection conn,
            MySqlTransaction transaction,
            int profileId,
            int roleId,
            ClientProfileRequestDto r)
        {
            var spName = roleId switch
            {
                1 => "role_hospital_master_insert",
                2 => "role_clinical_lab_insert",
                3 => "role_diagnostic_center_insert",
                4 => "role_doctorclinic_master_insert",
                _ => throw new AppValidationException($"Invalid roleId: {roleId}")
            };

            using var cmd = new MySqlCommand(spName, conn, transaction)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddRoleParams(cmd, profileId, roleId, r, isUpdate: false);
            await cmd.ExecuteNonQueryAsync();
        }

        private static async Task UpdateRoleDataAsync(
            MySqlConnection conn,
            MySqlTransaction transaction,
            int roleId,
            ClientProfileRequestDto r)
        {
            var spName = roleId switch
            {
                1 => "role_hospital_master_update",
                2 => "role_clinical_lab_update",
                3 => "role_diagnostic_center_update",
                4 => "role_doctorclinic_master_update",
                _ => throw new AppValidationException($"Invalid roleId: {roleId}")
            };

            using var cmd = new MySqlCommand(spName, conn, transaction)
            {
                CommandType = CommandType.StoredProcedure
            };

            AddRoleParams(cmd, 0, roleId, r, isUpdate: true);
            await cmd.ExecuteNonQueryAsync();
        }

        private static void AddRoleParams(
            MySqlCommand cmd,
            int profileId,
            int roleId,
            ClientProfileRequestDto r,
            bool isUpdate)
        {
            var now = DateTime.UtcNow;
            var sess = Guid.NewGuid().ToString();

            switch (roleId)
            {
                case 1:
                    if (isUpdate)
                        cmd.Parameters.AddWithValue("@p_h_id", r.HospitalId);
                    else
                        cmd.Parameters.AddWithValue("@p_h_profile_id", profileId);

                    cmd.Parameters.AddWithValue("@p_h_credential_body", r.HospitalCredentialBody ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_ownership", r.HospitalOwnership ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_beds_no", r.HospitalBedsNo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_emergency_available", r.HospitalEmergencyAvailable ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_ambulance_service", r.HospitalAmbulanceService ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_specialized_department", r.HospitalSpecializedDepartment ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_doctorsNo", r.HospitalDoctorsNo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_educational_qualification", r.HospitalEducationalQualification ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_issuranceAcepted", r.HospitalInsuranceAccepted ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_sts", 1);
                    cmd.Parameters.AddWithValue("@p_h_sess", sess);
                    cmd.Parameters.AddWithValue(isUpdate ? "@p_updated" : "@p_created", now);
                    cmd.Parameters.AddWithValue("@p_h_phone_1", r.HospitalPhone1 ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_phone_2", r.HospitalPhone2 ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_mail", r.HospitalMail ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_city", r.HospitalCity ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_state", r.HospitalState ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_country", r.HospitalCountry ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_medical_system", r.HospitalMedicalSystem ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_care", r.HospitalCare ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_international_patient_service", r.HospitalInternationalPatientService ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_h_accomodation", r.HospitalAccommodation ?? (object)DBNull.Value);

                    break;

                case 2:
                    if (isUpdate) { cmd.Parameters.AddWithValue("@p_cl_id", r.ClinicalLabId); cmd.Parameters.AddWithValue("@p_cl_profile_id", r.ProfileId); }
                    else cmd.Parameters.AddWithValue("@p_cl_profile_id", profileId);
                    cmd.Parameters.AddWithValue("@p_cl_lab_type", r.ClinicalLabType ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_cl_accreditation_bodies", r.ClinicalAccreditationBodies ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_cl_lab_ownership", r.ClinicalLabOwnership ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_cl_sample_service", r.ClinicalSampleService ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_cl_staff_count", r.ClinicalStaffCount ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_cl_digital_reporting", r.ClinicalSpecializedDepartment ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_cl_sts", 1);
                    cmd.Parameters.AddWithValue("@p_cl_sess", sess);
                    cmd.Parameters.AddWithValue(isUpdate ? "@p_updated" : "@p_created", now);
                    break;

                case 3:
                    if (isUpdate) { cmd.Parameters.AddWithValue("@p_dc_id", r.DiagnosticId); cmd.Parameters.AddWithValue("@p_dc_profile_id", r.ProfileId); }
                    else cmd.Parameters.AddWithValue("@p_dc_profile_id", profileId);
                    cmd.Parameters.AddWithValue("@p_dc_type", r.DiagnosticType ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_dc_imaging_available", r.DiagnosticImagingAvailable ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_dc_machine_details", r.DiagnosticMachineDetails ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_dc_emergencyscan", r.DiagnosticEmergencyScan ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_dc_ownership", r.DiagnosticOwnership ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_dc_sts", 1);
                    cmd.Parameters.AddWithValue("@p_dc_sess", sess);
                    cmd.Parameters.AddWithValue(isUpdate ? "@p_updated" : "@p_created", now);
                    break;

                case 4:
                    if (isUpdate) { cmd.Parameters.AddWithValue("@p_doctor_id", r.DoctorId); cmd.Parameters.AddWithValue("@p_doctor_profile_id", r.ProfileId); }
                    else cmd.Parameters.AddWithValue("@p_doctor_profile_id", profileId);
                    cmd.Parameters.AddWithValue("@p_doctor_name", r.DoctorName ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_doctor_qualification", r.DoctorQualification ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_doctor_specialization", r.DoctorSpecialization ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_doctor_experience", r.DoctorExperience ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_doctor_medical_reg_no", r.DoctorMedicalRegNo ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_doctor_fee", r.DoctorFee ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_doctor_online_appointment", r.DoctorOnlineAppointment ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_doctor_language", r.DoctorLanguage ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_doctor_sts", 1);
                    cmd.Parameters.AddWithValue("@p_doctor_sess", sess);
                    cmd.Parameters.AddWithValue(isUpdate ? "@p_updated" : "@p_created", now);
                    break;
            }
        }

        #endregion
    }
}