using MedicostReact.Server.Data;
using MedicostReact.Server.DTOs.Response;
using MySql.Data.MySqlClient;
using System.Data;
using static MedicostReact.Server.DTOs.Request.HospitalRequest;
using static MedicostReact.Server.DTOs.Response.HospitalResponse;

namespace MedicostReact.Server.Repositories
{
    public class HospitalRepository : IHospitalRepository
    {
        private readonly DbConnectionFactory _dbFactory;

        public HospitalRepository(DbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        #region Dashboard

        public async Task<DashboardDto> GetDashboardAsync(int hospitalId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_dashboard_get", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_hospital_id", hospitalId);

            using var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync();
            var dashboard = new DashboardDto();

            if (await reader.ReadAsync())
            {
                dashboard.TotalAssignedLeads = ReadInt(reader, "total_assigned_leads");
                dashboard.TotalAssignedProcedures = ReadInt(reader, "total_assigned_procedures");
                dashboard.PendingLeads = ReadInt(reader, "pending_leads");
                dashboard.AcceptedLeads = ReadInt(reader, "accepted_leads");
            }

            if (await reader.NextResultAsync())
            {
                while (await reader.ReadAsync())
                {
                    dashboard.RecentLeads.Add(new RecentLeadDto
                    {
                        LeadId = ReadInt(reader, "lead_id"),
                        Status = reader["status"]?.ToString(),
                        AssignedAt = Convert.ToDateTime(reader["assigned_at"]),
                        Remarks = reader["lead_remarks"]?.ToString()
                    });
                }
            }

            return dashboard;
        }

        #endregion

        #region Procedures

        public async Task<List<AssignedProcedureDto>> GetAssignedProceduresAsync(int hospitalId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_assigned_procedures_view", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_hospital_id", hospitalId);

            using var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync();
            var result = new List<AssignedProcedureDto>();

            while (await reader.ReadAsync())
            {
                result.Add(new AssignedProcedureDto
                {
                    ProcedureId = ReadInt(reader, "procedure_id"),
                    ProcedureName = reader["procedure_name"]?.ToString(),
                    Speciality = reader["speciality"]?.ToString(),
                    Category = reader["category"]?.ToString(),
                    Complexity = reader["complexity"]?.ToString(),
                    RecoveryTime = reader["recovery_time"]?.ToString()
                });
            }

            return result;
        }

        #endregion

        #region Leads

        public async Task<List<AssignedLeadDto>> GetAssignedLeadsAsync(int hospitalId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_assigned_leads_get", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_hospital_id", hospitalId);

            using var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync();
            var leads = new List<AssignedLeadDto>();

            while (await reader.ReadAsync())
            {
                leads.Add(new AssignedLeadDto
                {
                    AssignmentId = ReadInt(reader, "assignment_id"),
                    LeadId = ReadInt(reader, "lead_id"),
                    HospitalId = ReadInt(reader, "hospital_id"),
                    AssignedBy = ReadInt(reader, "assigned_by"),
                    AssignedAt = Convert.ToDateTime(reader["assigned_at"]),
                    Status = reader["status"]?.ToString(),
                    InquiryId = ReadInt(reader, "lead_inquiry_id"),
                    Remarks = reader["lead_remarks"]?.ToString(),
                    EstimateId = ReadNullableInt(reader, "estimate_id"),
                    MinPrice = ReadNullableDecimal(reader, "estimate_min_price"),
                    MaxPrice = ReadNullableDecimal(reader, "estimate_max_price"),
                    Currency = reader["estimate_currency"]?.ToString()
                });
            }

            return leads;
        }

        public async Task<bool> RespondToLeadAsync(int hospitalId, HospitalLeadRespondRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_lead_respond", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_assignment_id", request.AssignmentId);
            cmd.Parameters.AddWithValue("@p_hospital_id", hospitalId);
            cmd.Parameters.AddWithValue("@p_status", request.Status ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_response_notes", request.ResponseNotes ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_estimated_amount", request.EstimatedAmount ?? (object)DBNull.Value);

            // ✅ rows check karo — pehle hamesha true tha
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        #endregion

        #region Package Pricing

        public async Task<bool> SubmitPackagePriceAsync(HospitalPackagePricingRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_package_price_insert", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            AddPackageParams(cmd, request);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> UpdatePackagePriceAsync(HospitalPackagePricingRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_package_price_update", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_package_id", request.PackageId);
            AddPackageParams(cmd, request);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<List<HospitalPackageResponseDto>> GetMyPackagesAsync(int hospitalId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_package_price_list", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_hospital_id", hospitalId);

            using var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync();
            var result = new List<HospitalPackageResponseDto>();

            while (await reader.ReadAsync())
                result.Add(MapPackageFromReader(reader));

            return result;
        }

        public async Task<HospitalPackageResponseDto?> GetPackageByIdAsync(int hospitalId, int packageId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_package_price_get", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_hospital_id", hospitalId);
            cmd.Parameters.AddWithValue("@p_package_id", packageId);

            using var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? MapPackageFromReader(reader) : null;
        }

        public async Task<bool> ResubmitPackageAsync(int hospitalId, int packageId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_package_resubmit", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_hospital_id", hospitalId);
            cmd.Parameters.AddWithValue("@p_package_id", packageId);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        #endregion

        #region Profile

        public async Task<HospitalProfileResponseDto?> GetProfileAsync(int hospitalId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_profile_get", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_hospital_id", hospitalId);

            using var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync()) return null;

            return new HospitalProfileResponseDto
            {
                HospitalId = ReadInt(reader, "hospital_id"),
                HospitalName = reader["hospital_name"]?.ToString(),
                ContactPerson = reader["contact_person"]?.ToString(),
                Email = reader["email"]?.ToString(),
                Phone = reader["phone"]?.ToString(),
                WhatsApp = reader["whatsapp"]?.ToString(),
                InternationalPatientDesk = ReadBool(reader, "international_patient_desk"),
                AirportPickup = ReadBool(reader, "airport_pickup"),
                TranslatorAvailable = ReadBool(reader, "translator_available"),
                VisaAssistance = ReadBool(reader, "visa_assistance"),
                CityId = ReadNullableInt(reader, "city_id"),
                Address = reader["address"]?.ToString(),
                Accreditation = reader["accreditation"]?.ToString(),
                Website = reader["website"]?.ToString()
            };
        }

        public async Task<bool> UpdateProfileAsync(HospitalProfileUpdateRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_profile_update", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_hospital_id", request.HospitalId);
            cmd.Parameters.AddWithValue("@p_contact_person", request.ContactPerson ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_email", request.Email ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_phone", request.Phone ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_whatsapp", request.WhatsApp ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_international_patient_desk", NullableBoolToInt(request.InternationalPatientDesk));
            cmd.Parameters.AddWithValue("@p_airport_pickup", NullableBoolToInt(request.AirportPickup));
            cmd.Parameters.AddWithValue("@p_translator_available", NullableBoolToInt(request.TranslatorAvailable));
            cmd.Parameters.AddWithValue("@p_visa_assistance", NullableBoolToInt(request.VisaAssistance));

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        #endregion

        #region Notifications

        public async Task<List<HospitalResponse.NotificationResponseDto>> GetNotificationsAsync(int hospitalId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_notifications_get", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_hospital_id", hospitalId);

            using var reader = (MySqlDataReader)await cmd.ExecuteReaderAsync();
            var result = new List<HospitalResponse.NotificationResponseDto>();

            while (await reader.ReadAsync())
            {
                result.Add(new HospitalResponse.NotificationResponseDto
                {
                    NotificationId = ReadInt(reader, "notification_id"),
                    Title = reader["title"]?.ToString(),
                    Message = reader["message"]?.ToString(),
                    ModuleName = reader["module_name"]?.ToString(),
                    ReferenceId = ReadNullableInt(reader, "reference_id"),
                    IsRead = ReadBool(reader, "is_read"),
                    CreatedAt = reader["created_at"] != DBNull.Value
                                        ? Convert.ToDateTime(reader["created_at"]) : null
                });
            }

            return result;
        }

        public async Task<bool> MarkNotificationReadAsync(int hospitalId, int notificationId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_notification_read", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_hospital_id", hospitalId);
            cmd.Parameters.AddWithValue("@p_notification_id", notificationId);
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        #endregion

        #region Private Helpers

        // ✅ Duplicate package params — ek jagah
        private static void AddPackageParams(MySqlCommand cmd, HospitalPackagePricingRequestDto r)
        {
            cmd.Parameters.AddWithValue("@p_hospital_id", r.HospitalId);
            cmd.Parameters.AddWithValue("@p_procedure_id", r.ProcedureId);
            cmd.Parameters.AddWithValue("@p_base_price", r.BasePrice);
            cmd.Parameters.AddWithValue("@p_min_price", r.MinPrice);
            cmd.Parameters.AddWithValue("@p_max_price", r.MaxPrice);
            cmd.Parameters.AddWithValue("@p_currency", r.Currency ?? "INR");
            cmd.Parameters.AddWithValue("@p_room_category", r.RoomCategory ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_stay_days", r.StayDays);
            cmd.Parameters.AddWithValue("@p_icu_included", r.IcuIncluded ? 1 : 0);
            cmd.Parameters.AddWithValue("@p_icu_days", r.IcuDays ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_implant_included", r.ImplantIncluded ? 1 : 0);
            cmd.Parameters.AddWithValue("@p_implant_category", r.ImplantCategory ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_robotic_included", r.RoboticIncluded ? 1 : 0);
            cmd.Parameters.AddWithValue("@p_valid_until", r.ValidUntil ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_internal_notes", r.InternalNotes ?? (object)DBNull.Value);
        }

        // ✅ Safe reader helpers
        private static int ReadInt(MySqlDataReader r, string col)
            => r[col] != DBNull.Value ? Convert.ToInt32(r[col]) : 0;

        private static int? ReadNullableInt(MySqlDataReader r, string col)
            => r[col] != DBNull.Value ? Convert.ToInt32(r[col]) : null;

        private static decimal? ReadNullableDecimal(MySqlDataReader r, string col)
            => r[col] != DBNull.Value ? Convert.ToDecimal(r[col]) : null;

        // ✅ tinyint(1) safe — Convert.ToBoolean crash karta tha
        private static bool ReadBool(MySqlDataReader r, string col)
            => r[col] != DBNull.Value && Convert.ToInt32(r[col]) == 1;

        // ✅ Nullable bool → DB int
        private static object NullableBoolToInt(bool? value)
            => value.HasValue ? (value.Value ? 1 : 0) : DBNull.Value;

        private static HospitalPackageResponseDto MapPackageFromReader(MySqlDataReader reader)
        {
            return new HospitalPackageResponseDto
            {
                PackageId = ReadInt(reader, "package_id"),
                HospitalId = ReadInt(reader, "hospital_id"),
                ProcedureId = ReadInt(reader, "procedure_id"),
                ProcedureName = reader["procedure_name"]?.ToString(),
                BasePrice = ReadNullableDecimal(reader, "base_price") ?? 0,
                MinPrice = ReadNullableDecimal(reader, "min_price") ?? 0,
                MaxPrice = ReadNullableDecimal(reader, "max_price") ?? 0,
                Currency = reader["currency"]?.ToString() ?? "INR",
                RoomCategory = reader["room_category"]?.ToString(),
                StayDays = ReadInt(reader, "stay_days"),
                IcuIncluded = ReadBool(reader, "icu_included"),
                IcuDays = ReadNullableInt(reader, "icu_days"),
                ImplantIncluded = ReadBool(reader, "implant_included"),
                ImplantCategory = reader["implant_category"]?.ToString(),
                RoboticIncluded = ReadBool(reader, "robotic_included"),
                ValidUntil = reader["valid_until"] != DBNull.Value
                                        ? Convert.ToDateTime(reader["valid_until"]) : null,
                AvailabilityStatus = reader["availability_status"]?.ToString(),
                ModerationStatus = reader["moderation_status"]?.ToString(),
                InternalNotes = reader["internal_notes"]?.ToString(),
                CreatedAt = reader["created_at"] != DBNull.Value
                                        ? Convert.ToDateTime(reader["created_at"]) : null,
                UpdatedAt = reader["updated_at"] != DBNull.Value
                                        ? Convert.ToDateTime(reader["updated_at"]) : null
            };
        }

        #endregion
    }
}