using MedicostReact.Server.Data;
using MedicostReact.Server.DTOs.Request;
using MedicostReact.Server.DTOs.Response;
using MedicostReact.Server.Helpers;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Data;
using System.Data.Common;

namespace MedicostReact.Server.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly DbConnectionFactory _dbFactory;
        private readonly PasswordHelper _passwordHelper;

        // ✅ Constructor injection use karo
        public RoleRepository(DbConnectionFactory dbFactory, PasswordHelper passwordHelper)
        {
            _dbFactory = dbFactory;
            _passwordHelper = passwordHelper;
        }

        private async Task AddNotificationAsync(int userId, string title, string message, string moduleName, int referenceId)
        {
            using var conn = _dbFactory.CreateConnection();

            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = "notification_insert";

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new MySqlParameter("@p_user_id", userId));
            cmd.Parameters.Add(new MySqlParameter("@p_title", title));
            cmd.Parameters.Add(new MySqlParameter("@p_message", message));
            cmd.Parameters.Add(new MySqlParameter("@p_module_name", moduleName));
            cmd.Parameters.Add(new MySqlParameter("@p_reference_id", referenceId));

            await cmd.ExecuteNonQueryAsync();
        }

        #region Dashboard
        public async Task<DashboardResponseDto> GetDashboardAsync()
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("dashboard_summary", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new DashboardResponseDto
                {
                    TotalClients = Convert.ToInt32(reader["TotalClients"]),
                    TotalServices = Convert.ToInt32(reader["TotalServices"]),
                    TotalPackages = Convert.ToInt32(reader["TotalPackages"]),
                    TotalInquiries = Convert.ToInt32(reader["TotalInquiries"]),
                    TotalLeads = Convert.ToInt32(reader["TotalLeads"]),
                    TotalEstimates = Convert.ToInt32(reader["TotalEstimates"]),
                    TodayInquiries = Convert.ToInt32(reader["TodayInquiries"]),
                    TodayLeads = Convert.ToInt32(reader["TodayLeads"]),
                    TodayEstimates = Convert.ToInt32(reader["TodayEstimates"]),
                    MonthlyInquiries = Convert.ToInt32(reader["MonthlyInquiries"]),
                    MonthlyLeads = Convert.ToInt32(reader["MonthlyLeads"]),
                    MonthlyEstimates = Convert.ToInt32(reader["MonthlyEstimates"])
                };
            }

            return new DashboardResponseDto();
        }

        #endregion

        #region Role CRUD

        public async Task<bool> CreateRoleAsync(RoleRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("role_master_insert", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@p_role_name", request.RoleName);
            cmd.Parameters.AddWithValue("@p_page_id", request.PageIds);
            cmd.Parameters.AddWithValue("@p_role_staff_id", request.StaffId);
            cmd.Parameters.AddWithValue("@p_role_session", request.RoleSession);
            cmd.Parameters.AddWithValue("@p_role_status", request.RoleStatus);
            cmd.Parameters.AddWithValue("@p_role_created", DateTime.Now);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        public async Task<bool> UpdateRoleAsync(RoleRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("role_master_update", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@p_role_id", request.RoleId);
            cmd.Parameters.AddWithValue("@p_role_name", request.RoleName);
            cmd.Parameters.AddWithValue("@p_role_page_id", request.PageIds);
            cmd.Parameters.AddWithValue("@p_role_staff_id", request.StaffId);
            cmd.Parameters.AddWithValue("@p_role_session", request.RoleSession);
            cmd.Parameters.AddWithValue("@p_role_status", request.RoleStatus);
            cmd.Parameters.AddWithValue("@p_role_updated", DateTime.Now);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        public async Task<bool> DeleteRoleAsync(string id)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand(@"
        UPDATE role_master
        SET role_status = '0',
            role_updated = NOW()
        WHERE role_id = @p_role_id", conn);

            cmd.Parameters.AddWithValue("@p_role_id", id);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<List<RoleResponseDto>> GetRolesAsync()
        {
            var roles = new List<RoleResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("user_role_master_view", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                roles.Add(new RoleResponseDto
                {
                    RoleId = reader["user_role_id"]?.ToString(),
                    RoleName = reader["user_role_name"]?.ToString(),
                    RoleStatus = reader["user_role_sts"]?.ToString()
                });
            }

            return roles;
        }

        public async Task<List<PageResponseDto>> GetPagesAsync()
        {
            var pages = new List<PageResponseDto>();

            using var conn = (MySqlConnection)_dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("role_page_master_view", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                pages.Add(new PageResponseDto
                {
                    PageId = Convert.ToInt32(reader["page_id"]),
                    PageName = reader["page_name"]?.ToString() ?? "",
                    PageLink = reader["page_link"]?.ToString() ?? "",
                    PageIcon = reader["page_icon"]?.ToString() ?? "",
                    PageType = reader["page_type"]?.ToString() ?? ""
                });
            }

            return pages;
        }
        #endregion

        #region Client CRUD

        public async Task<bool> CreateClientAsync(ClientRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            var salt = _passwordHelper.GenerateSalt();
            var hashedPassword = _passwordHelper.HashPassword(request.Password!, salt);

            using var cmd = new MySqlCommand("client_registration_master_insert", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@p_user_role", request.ClientRole);
            cmd.Parameters.AddWithValue("@p_user_full_name", request.FullName);
            cmd.Parameters.AddWithValue("@p_user_email_address", request.Email);
            cmd.Parameters.AddWithValue("@p_user_mobile", request.Mobile);
            // cmd.Parameters.AddWithValue("@p_user_passwword", hashedPassword);
            cmd.Parameters.AddWithValue("@p_user_passwword", request.Password);
            cmd.Parameters.AddWithValue("@p_user_passwordhash", hashedPassword);
            cmd.Parameters.AddWithValue("@p_user_pass_salt", salt);
            cmd.Parameters.AddWithValue("@p_user_country", request.Country);
            cmd.Parameters.AddWithValue("@p_user_state", request.State);
            cmd.Parameters.AddWithValue("@p_user_city", request.City);
            cmd.Parameters.AddWithValue("@p_user_address", request.Address);
            cmd.Parameters.AddWithValue("@p_user_isfranchise", request.IsFranchise);
            cmd.Parameters.AddWithValue("@p_user_postel_code", request.PostalCode);

            cmd.Parameters.AddWithValue("@p_user_role_field1", request.RoleField1);
            cmd.Parameters.AddWithValue("@p_user_role_field2", request.RoleField2);
            cmd.Parameters.AddWithValue("@p_user_role_field3", request.RoleField3);
            cmd.Parameters.AddWithValue("@p_user_role_field4", request.RoleField4);
            cmd.Parameters.AddWithValue("@p_user_role_field5", request.RoleField5);
            cmd.Parameters.AddWithValue("@p_user_role_field6", request.RoleField6);
            cmd.Parameters.AddWithValue("@p_user_role_field7", request.RoleField7);
            cmd.Parameters.AddWithValue("@p_user_role_field8", request.RoleField8);
            cmd.Parameters.AddWithValue("@p_user_role_field9", request.RoleField9);
            cmd.Parameters.AddWithValue("@p_user_role_field10", request.RoleField10);

            cmd.Parameters.AddWithValue("@p_user_session", "1");
            cmd.Parameters.AddWithValue("@p_user_status", "1");
            cmd.Parameters.AddWithValue("@p_user_created", DateTime.Now);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }
        public async Task<bool> UpdateClientAsync(ClientRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("client_registration_master_update", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@p_client_id", request.ClientId);
            cmd.Parameters.AddWithValue("@p_user_role", request.ClientRole);
            cmd.Parameters.AddWithValue("@p_user_full_name", request.FullName);
            cmd.Parameters.AddWithValue("@p_user_email_address", request.Email);
            cmd.Parameters.AddWithValue("@p_user_mobile", request.Mobile);
            cmd.Parameters.AddWithValue("@p_user_country", request.Country);
            cmd.Parameters.AddWithValue("@p_user_state", request.State);
            cmd.Parameters.AddWithValue("@p_user_city", request.City);
            cmd.Parameters.AddWithValue("@p_user_address", request.Address);
            cmd.Parameters.AddWithValue("@p_user_isfranchise", request.IsFranchise);
            cmd.Parameters.AddWithValue("@p_user_postel_code", request.PostalCode);

            var rowsAffected = await cmd.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        public async Task<bool> DeleteClientAsync(string clientId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("client_registration_master_delete", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@p_client_id", clientId);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        public async Task<List<ClientResponseDto>> GetClientsAsync()
        {
            var clients = new List<ClientResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("client_registration_master_view", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@id", DBNull.Value);
            cmd.Parameters.AddWithValue("@rle", DBNull.Value);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                clients.Add(new ClientResponseDto
                {
                    ClientId = reader["client_id"]?.ToString(),
                    ClientRole = reader["client_role"]?.ToString(),
                    FullName = reader["client_full_name"]?.ToString(),
                    Email = reader["client_email_address"]?.ToString(),
                    Mobile = reader["client_mobile"]?.ToString(),
                    Country = reader["client_country"]?.ToString(),
                    State = reader["client_state"]?.ToString(),
                    City = reader["client_city"]?.ToString(),
                    Address = reader["client_address"]?.ToString(),
                    IsFranchise = reader["client_isfranchise"]?.ToString(),
                    PostalCode = reader["client_postel_code"]?.ToString(),
                    IsVerified = reader["client_isVerified"]?.ToString()
                });
            }

            return clients;
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM client_registration_master WHERE client_email_address = @email",
                conn);

            cmd.Parameters.AddWithValue("@email", email);

            var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            return count > 0;
        }

        public async Task<bool> MobileExistsAsync(string mobile)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM client_registration_master WHERE client_mobile = @mobile",
                conn);

            cmd.Parameters.AddWithValue("@mobile", mobile);

            var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            return count > 0;
        }
        public async Task<ClientRequestDto?> GetClientByEmailAsync(string email)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand(@"
        SELECT 
            client_id,
            client_email_address
        FROM client_registration_master
        WHERE client_email_address = @email
        LIMIT 1", conn);

            cmd.Parameters.AddWithValue("@email", email);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new ClientRequestDto
                {
                    ClientId = reader["client_id"].ToString(),
                    Email = reader["client_email_address"].ToString()
                };
            }

            return null;
        }
        #endregion

        #region Service Category CRUD

        public async Task<bool> CreateServiceCategoryAsync(ServiceCategoryRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = "services_categories_insert";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new MySqlParameter("@p_services_cat_name", request.ServiceCategoryName));
            cmd.Parameters.Add(new MySqlParameter("@p_services_cat_role", request.ServiceCategoryRole));
            cmd.Parameters.Add(new MySqlParameter("@p_services_cat_des", request.Description));
            cmd.Parameters.Add(new MySqlParameter("@p_services_role", request.ServicesRole));
            cmd.Parameters.Add(new MySqlParameter("@p_services_client_id", request.ClientId));
            cmd.Parameters.Add(new MySqlParameter("@p_services_cat_sess", request.SessionId));
            cmd.Parameters.Add(new MySqlParameter("@p_services_cat_sts", request.Status ? 1 : 0));
            cmd.Parameters.Add(new MySqlParameter("@p_services_cat_created", DateTime.Now));

            var result = await cmd.ExecuteNonQueryAsync();
            return result > 0;
        }

        public async Task<bool> UpdateServiceCategoryAsync(ServiceCategoryRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = "services_categories_update";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new MySqlParameter("@p_services_cat_id", request.ServiceCategoryId));
            cmd.Parameters.Add(new MySqlParameter("@p_services_cat_name", request.ServiceCategoryName));
            cmd.Parameters.Add(new MySqlParameter("@p_services_cat_role", request.ServiceCategoryRole));
            cmd.Parameters.Add(new MySqlParameter("@p_services_cat_des", request.Description));
            cmd.Parameters.Add(new MySqlParameter("@p_services_role", request.ServicesRole));
            cmd.Parameters.Add(new MySqlParameter("@p_services_client_id", request.ClientId));
            cmd.Parameters.Add(new MySqlParameter("@p_services_cat_sess", request.SessionId));
            cmd.Parameters.Add(new MySqlParameter("@p_services_cat_sts", request.Status ? 1 : 0));
            cmd.Parameters.Add(new MySqlParameter("@p_services_cat_updated", DateTime.Now));

            var result = await cmd.ExecuteNonQueryAsync();
            return result > 0;
        }

        public async Task<bool> DeleteServiceCategoryAsync(string id)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                UPDATE services_categories
                SET services_cat_sts = 0
                WHERE services_cat_id = @id
                AND services_cat_sts = 1";

            cmd.Parameters.Add(new MySqlParameter("@id", Convert.ToInt32(id)));

            var result = await cmd.ExecuteNonQueryAsync();
            return result > 0;
        }

        public async Task<List<ServiceCategoryResponseDto>> GetServiceCategoriesAsync()
        {
            var list = new List<ServiceCategoryResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = "services_categories_view";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new MySqlParameter("@crole", DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@cid", DBNull.Value));

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new ServiceCategoryResponseDto
                {
                    ServiceCategoryId = reader["services_cat_id"]?.ToString(),
                    ServiceCategoryName = reader["services_cat_name"]?.ToString(),
                    ServiceCategoryRole = reader["services_cat_role"]?.ToString(),
                    Description = reader["services_cat_des"]?.ToString(),
                    UserRoleId = reader["user_role_id"]?.ToString(),
                    UserRoleName = reader["user_role_name"]?.ToString(),
                    Status = reader["user_role_sts"].ToString() == "1"
                });
            }

            return list;
        }

        #endregion

        #region Service CRUD

        public async Task<bool> CreateServiceAsync(ServiceRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = "services_master_insert";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new MySqlParameter("@p_services_cat", request.ServiceCategoryId));
            cmd.Parameters.Add(new MySqlParameter("@p_services_name", request.ServiceName));
            cmd.Parameters.Add(new MySqlParameter("@p_services_description", request.Description));
            cmd.Parameters.Add(new MySqlParameter("@p_services_role_by", request.RoleBy));
            cmd.Parameters.Add(new MySqlParameter("@p_services_client_reg_id", request.ClientRegistrationId));
            cmd.Parameters.Add(new MySqlParameter("@p_services_sts", request.Status ? 1 : 0));
            cmd.Parameters.Add(new MySqlParameter("@p_services_sess", request.SessionId));
            cmd.Parameters.Add(new MySqlParameter("@p_created", DateTime.Now));

            var result = await cmd.ExecuteNonQueryAsync();
            return result > 0;
        }

        public async Task<bool> UpdateServiceAsync(ServiceRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = "services_master_update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new MySqlParameter("@p_services_id", request.ServiceId));
            cmd.Parameters.Add(new MySqlParameter("@p_services_cat", request.ServiceCategoryId));
            cmd.Parameters.Add(new MySqlParameter("@p_services_name", request.ServiceName));
            cmd.Parameters.Add(new MySqlParameter("@p_services_description", request.Description));
            cmd.Parameters.Add(new MySqlParameter("@p_services_role_by", request.RoleBy));
            cmd.Parameters.Add(new MySqlParameter("@p_services_client_reg_id", request.ClientRegistrationId));
            cmd.Parameters.Add(new MySqlParameter("@p_services_sts", request.Status ? 1 : 0));
            cmd.Parameters.Add(new MySqlParameter("@p_services_sess", request.SessionId));
            cmd.Parameters.Add(new MySqlParameter("@p_updated", DateTime.Now));

            var result = await cmd.ExecuteNonQueryAsync();
            return result > 0;
        }

        public async Task<bool> DeleteServiceAsync(string id)
        {
            if (!int.TryParse(id, out int serviceId))
                return false;

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
        UPDATE services_master
        SET services_sts = 0
        WHERE services_id = @id";

            cmd.Parameters.Add(new MySqlParameter("@id", serviceId));

            var result = await cmd.ExecuteNonQueryAsync();

            return result > 0;
        }

        public async Task<List<ServiceResponseDto>> GetServicesAsync()
        {
            var list = new List<ServiceResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = "services_master_view";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new MySqlParameter("@rle", DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@rid", DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@cat", DBNull.Value));

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new ServiceResponseDto
                {
                    ServiceId = reader["services_id"]?.ToString(),
                    ServiceName = reader["services_name"]?.ToString(),
                    ServiceCategoryId = reader["services_cat"]?.ToString(),
                    ServiceCategoryName = reader["services_cat_name"]?.ToString(),
                    Description = reader["services_description"]?.ToString(),
                    Status = true
                });
            }

            return list;
        }

        #endregion

        #region Client Service CRUD

        public async Task<bool> CreateClientServiceAsync(ClientServiceRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = "client_services_master_insert";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new MySqlParameter("@p_client_reg_id", request.ClientRegistrationId));
            cmd.Parameters.Add(new MySqlParameter("@p_client_service_cat", request.ServiceCategoryId));
            cmd.Parameters.Add(new MySqlParameter("@p_client_service", request.ServiceId));
            cmd.Parameters.Add(new MySqlParameter("@p_client_service_title", request.ServiceTitle));
            cmd.Parameters.Add(new MySqlParameter("@p_client_service_des", request.Description ?? (object)DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@p_client_service_date", request.ServiceDate ?? (object)DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@p_client_service_sts", request.Status ? 1 : 0));
            cmd.Parameters.Add(new MySqlParameter("@p_client_service_sess", request.SessionId ?? (object)DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@p_created", DateTime.Now));
            cmd.Parameters.Add(new MySqlParameter("@p_client_service_image", request.Image ?? (object)DBNull.Value));

            var result = await cmd.ExecuteNonQueryAsync();
            return result > 0;
        }
        public async Task<bool> UpdateClientServiceAsync(ClientServiceRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "client_services_master_update";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new MySqlParameter("@p_client_service_id", request.ClientServiceId));
            cmd.Parameters.Add(new MySqlParameter("@p_client_reg_id", request.ClientRegistrationId));
            cmd.Parameters.Add(new MySqlParameter("@p_client_service_cat", request.ServiceCategoryId));
            cmd.Parameters.Add(new MySqlParameter("@p_client_service", request.ServiceId));
            cmd.Parameters.Add(new MySqlParameter("@p_client_service_title", request.ServiceTitle));
            cmd.Parameters.Add(new MySqlParameter("@p_client_service_des", request.Description ?? (object)DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@p_client_service_date", request.ServiceDate ?? (object)DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@p_client_service_sts", request.Status ? 1 : 0));
            cmd.Parameters.Add(new MySqlParameter("@p_client_service_sess", request.SessionId ?? (object)DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@p_client_service_closed", request.ClosedDate ?? (object)DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@p_client_service_image", request.Image ?? (object)DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@p_updated", DateTime.Now));

            await cmd.ExecuteNonQueryAsync();
            return true;
        }
        public async Task<bool> DeleteClientServiceAsync(string id)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                UPDATE client_services_master
                SET client_service_sts = 0
                WHERE client_service_id = @id
                AND client_service_sts = 1";

            cmd.Parameters.Add(new MySqlParameter("@id", Convert.ToInt32(id)));

            var result = await cmd.ExecuteNonQueryAsync();
            return result > 0;
        }

        public async Task<List<ClientServiceResponseDto>> GetClientServicesAsync()
        {
            var list = new List<ClientServiceResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = "client_services_master_view";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new MySqlParameter("@rid", 10));
            cmd.Parameters.Add(new MySqlParameter("@sts", 1));
            cmd.Parameters.Add(new MySqlParameter("@id", DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@cat", DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@serv", DBNull.Value));

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new ClientServiceResponseDto
                {
                    ClientServiceId = Convert.ToInt32(reader["client_service_id"]),
                    ClientRegistrationId = Convert.ToInt32(reader["client_reg_id"]),
                    ServiceCategoryId = reader["client_service_cat"]?.ToString(),
                    ServiceId = reader["client_service"]?.ToString(),
                    ServiceTitle = reader["client_service_title"]?.ToString(),
                    Description = reader["client_service_des"]?.ToString(),
                    Status = Convert.ToInt32(reader["client_service_sts"]) == 1
                });
            }

            return list;
        }

        #endregion

        #region Package CRUD

        public async Task<bool> CreatePackageAsync(PackageRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = "client_packages_insert";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new MySqlParameter("@p_service_id", Convert.ToInt32(request.ClientServiceId)));
            cmd.Parameters.Add(new MySqlParameter("@p_name", request.PackageName));
            cmd.Parameters.Add(new MySqlParameter("@p_description", request.Description ?? (object)DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@p_base_price", request.BasePrice));
            cmd.Parameters.Add(new MySqlParameter("@p_base_currency", request.BaseCurrency));
            cmd.Parameters.Add(new MySqlParameter("@p_duration", request.Duration ?? (object)DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@p_created_by", request.CreatedBy));

            cmd.Parameters.Add(
                new MySqlParameter("@p_date",
                string.IsNullOrEmpty(request.PackageDate)
                    ? DateTime.Now
                    : DateTime.Parse(request.PackageDate))
            );

            // FIX HERE
            cmd.Parameters.Add(
                new MySqlParameter("@p_closed",
                string.IsNullOrEmpty(request.ClosedDate)
                    ? DateTime.Now
                    : DateTime.Parse(request.ClosedDate))
            );

            cmd.Parameters.Add(new MySqlParameter("@p_created", DateTime.Now));

            cmd.Parameters.Add(
                new MySqlParameter("@p_sess",
                string.IsNullOrEmpty(request.SessionId)
                    ? 0
                    : Convert.ToInt32(request.SessionId))
            );

            cmd.Parameters.Add(
                new MySqlParameter("@p_client_package_image",
                request.Image ?? (object)DBNull.Value)
            );

            var packageId =
            Convert.ToInt32(await cmd.ExecuteScalarAsync());

            await CreatePackageModerationAsync(packageId);

            return true;
        }

        public async Task<bool> UpdatePackageAsync(PackageRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = "client_packages_update";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new MySqlParameter("@p_client_package_id", Convert.ToInt32(request.PackageId)));
            cmd.Parameters.Add(new MySqlParameter("@p_client_package_service_id", Convert.ToInt32(request.ClientServiceId)));
            cmd.Parameters.Add(new MySqlParameter("@p_client_package_name", request.PackageName));
            cmd.Parameters.Add(new MySqlParameter("@p_client_package_description", request.Description ?? (object)DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@p_client_package_base_price", request.BasePrice));
            cmd.Parameters.Add(new MySqlParameter("@p_client_package_base_currency", request.BaseCurrency));
            cmd.Parameters.Add(new MySqlParameter("@p_client_package_duration", request.Duration ?? (object)DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@p_client_package_updated_at", DateTime.Now));
            cmd.Parameters.Add(new MySqlParameter("@p_client_package_image", request.Image ?? (object)DBNull.Value));

            cmd.Parameters.Add(
                new MySqlParameter("@p_client_package_sess",
                string.IsNullOrEmpty(request.SessionId)
                    ? 0
                    : Convert.ToInt32(request.SessionId))
            );

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        public async Task<bool> DeletePackageAsync(string id)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"
                UPDATE client_packages
                SET client_package_sts = 0
                WHERE client_package_id = @id";

            cmd.Parameters.Add(new MySqlParameter("@id", Convert.ToInt32(id)));

            var result = await cmd.ExecuteNonQueryAsync();
            return result > 0;
        }

        public async Task<List<PackageResponseDto>> GetPackagesAsync()
        {
            var list = new List<PackageResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = "client_packages_view";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new MySqlParameter("@sts", 1));
            cmd.Parameters.Add(new MySqlParameter("@rid", 1));
            cmd.Parameters.Add(new MySqlParameter("@id", DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@sid", DBNull.Value));

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new PackageResponseDto
                {
                    PackageId = reader["client_package_id"]?.ToString(),
                    ClientServiceId = reader["client_package_service_id"]?.ToString(),
                    PackageName = reader["client_package_name"]?.ToString(),
                    Description = reader["client_package_description"] == DBNull.Value
                        ? null
                        : reader["client_package_description"].ToString(),

                    BasePrice = reader["client_package_base_price"] == DBNull.Value
                        ? 0
                        : Convert.ToDecimal(reader["client_package_base_price"]),

                    BaseCurrency = reader["client_package_base_currency"]?.ToString(),
                    Duration = reader["client_package_duration"]?.ToString(),
                    Status = reader["client_package_sts"]?.ToString()
                });
            }

            return list;
        }

        #endregion

        #region Inquiry CRUD
        public async Task<List<InquiryResponseDto>> GetInquiriesByClientIdAsync(int clientId)
        {
            var list = new List<InquiryResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("inquiry_master_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_client_id", clientId);
            cmd.Parameters.AddWithValue("@p_inquiry_id", DBNull.Value);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new InquiryResponseDto
                {
                    InquiryId = Convert.ToInt32(reader["inquiry_id"]),
                    ClientId = Convert.ToInt32(reader["inquiry_client_id"]),
                    ServiceId = reader["inquiry_service_id"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["inquiry_service_id"]),
                    PackageId = reader["inquiry_package_id"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["inquiry_package_id"]),
                    Subject = reader["inquiry_subject"]?.ToString(),
                    Message = reader["inquiry_message"]?.ToString(),
                    Status = Convert.ToInt32(reader["inquiry_status"]),
                    CreatedDate = Convert.ToDateTime(reader["inquiry_created"])
                });
            }

            return list;
        }
        public async Task<bool> CreateInquiryAsync(InquiryRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("inquiry_master_insert", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_client_id", request.ClientId);
            cmd.Parameters.AddWithValue("@p_service_id", request.ServiceId);
            cmd.Parameters.AddWithValue("@p_package_id", request.PackageId);
            cmd.Parameters.AddWithValue("@p_subject", request.Subject);
            cmd.Parameters.AddWithValue("@p_message", request.Message);
            cmd.Parameters.AddWithValue("@p_status", 1);
            cmd.Parameters.AddWithValue("@p_sess", "1");
            cmd.Parameters.AddWithValue("@p_created", DateTime.Now);

            var inquiryId =
                Convert.ToInt32(
                    await cmd.ExecuteScalarAsync());

            await AddNotificationAsync(
             request.ClientId ?? 0,
             "New Inquiry",
             "New inquiry created successfully",
             "INQUIRY",
             inquiryId
 );

            return true;
        }

        public async Task<bool> UpdateInquiryStatusAsync(int inquiryId, int status)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("inquiry_master_update", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_inquiry_id", inquiryId);
            cmd.Parameters.AddWithValue("@p_status", status);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        public async Task<List<InquiryResponseDto>> GetInquiriesAsync()
        {
            var list = new List<InquiryResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("inquiry_master_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_client_id", DBNull.Value);
            cmd.Parameters.AddWithValue("@p_inquiry_id", DBNull.Value);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new InquiryResponseDto
                {
                    InquiryId = Convert.ToInt32(reader["inquiry_id"]),
                    ClientId = Convert.ToInt32(reader["inquiry_client_id"]),
                    ServiceId = reader["inquiry_service_id"] == DBNull.Value ? null : Convert.ToInt32(reader["inquiry_service_id"]),
                    PackageId = reader["inquiry_package_id"] == DBNull.Value ? null : Convert.ToInt32(reader["inquiry_package_id"]),
                    Subject = reader["inquiry_subject"]?.ToString(),
                    Message = reader["inquiry_message"]?.ToString(),
                    Status = Convert.ToInt32(reader["inquiry_status"]),
                    CreatedDate = Convert.ToDateTime(reader["inquiry_created"])
                });
            }

            return list;
        }

        public async Task<InquiryResponseDto?> GetInquiryByIdAsync(int inquiryId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("inquiry_master_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_client_id", DBNull.Value);
            cmd.Parameters.AddWithValue("@p_inquiry_id", inquiryId);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new InquiryResponseDto
                {
                    InquiryId = Convert.ToInt32(reader["inquiry_id"]),
                    ClientId = Convert.ToInt32(reader["inquiry_client_id"]),
                    ServiceId = reader["inquiry_service_id"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["inquiry_service_id"]),
                    PackageId = reader["inquiry_package_id"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["inquiry_package_id"]),
                    Subject = reader["inquiry_subject"]?.ToString(),
                    Message = reader["inquiry_message"]?.ToString(),
                    Status = Convert.ToInt32(reader["inquiry_status"]),
                    CreatedDate = Convert.ToDateTime(reader["inquiry_created"])
                };
            }

            return null;
        }

        #endregion

        #region Lead CRUD
        public async Task<LeadResponseDto?> GetLeadByIdAsync(int leadId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("lead_master_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_lead_id", leadId);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new LeadResponseDto
                {
                    LeadId = Convert.ToInt32(reader["lead_id"]),
                    InquiryId = Convert.ToInt32(reader["lead_inquiry_id"]),
                    HospitalId = reader["lead_hospital_id"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["lead_hospital_id"]),
                    Remarks = reader["lead_remarks"]?.ToString(),
                    Status = Convert.ToInt32(reader["lead_status"]),
                    CreatedDate = Convert.ToDateTime(reader["lead_created"])
                };
            }

            return null;
        }

        public async Task<List<LeadResponseDto>> GetLeadsByHospitalAsync(int hospitalId)
        {
            var list = new List<LeadResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("lead_master_by_hospital", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_hospital_id", hospitalId);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new LeadResponseDto
                {
                    LeadId = Convert.ToInt32(reader["lead_id"]),
                    InquiryId = Convert.ToInt32(reader["lead_inquiry_id"]),
                    HospitalId = reader["lead_hospital_id"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["lead_hospital_id"]),
                    Remarks = reader["lead_remarks"]?.ToString(),
                    Status = Convert.ToInt32(reader["lead_status"]),
                    CreatedDate = Convert.ToDateTime(reader["lead_created"])
                });
            }

            return list;
        }

        public async Task<List<LeadResponseDto>> GetLeadsByStatusAsync(int status)
        {
            var list = new List<LeadResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("lead_master_by_status", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_status", status);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new LeadResponseDto
                {
                    LeadId = Convert.ToInt32(reader["lead_id"]),
                    InquiryId = Convert.ToInt32(reader["lead_inquiry_id"]),
                    HospitalId = reader["lead_hospital_id"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["lead_hospital_id"]),
                    Remarks = reader["lead_remarks"]?.ToString(),
                    Status = Convert.ToInt32(reader["lead_status"]),
                    CreatedDate = Convert.ToDateTime(reader["lead_created"])
                });
            }

            return list;
        }
        public async Task<bool> CreateLeadAsync(LeadRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("lead_master_insert", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_inquiry_id", request.InquiryId);
            cmd.Parameters.AddWithValue("@p_hospital_id", request.HospitalId);
            cmd.Parameters.AddWithValue("@p_remarks", request.Remarks);
            cmd.Parameters.AddWithValue("@p_status", 1);
            cmd.Parameters.AddWithValue("@p_created", DateTime.Now);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        public async Task<List<LeadResponseDto>> GetLeadsAsync()
        {
            var list = new List<LeadResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("lead_master_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_lead_id", DBNull.Value);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new LeadResponseDto
                {
                    LeadId = Convert.ToInt32(reader["lead_id"]),
                    InquiryId = Convert.ToInt32(reader["lead_inquiry_id"]),
                    HospitalId = reader["lead_hospital_id"] == DBNull.Value
                                     ? null
                                     : Convert.ToInt32(reader["lead_hospital_id"]),
                    Remarks = reader["lead_remarks"]?.ToString(),
                    Status = Convert.ToInt32(reader["lead_status"])
                });
            }

            return list;
        }

        public async Task<bool> UpdateLeadStatusAsync(int leadId, int status)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("lead_master_update", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_lead_id", leadId);
            cmd.Parameters.AddWithValue("@p_status", status);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        public async Task<bool> DeleteLeadAsync(int leadId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("lead_master_delete", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_lead_id", leadId);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        #endregion

        #region Estimate CRUD
        public async Task<EstimateResponseDto?> GetEstimateByIdAsync(int estimateId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_estimate_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_estimate_id", estimateId);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new EstimateResponseDto
                {
                    EstimateId = Convert.ToInt32(reader["estimate_id"]),
                    LeadId = Convert.ToInt32(reader["estimate_lead_id"]),
                    MinPrice = Convert.ToDecimal(reader["estimate_min_price"]),
                    MaxPrice = Convert.ToDecimal(reader["estimate_max_price"]),
                    Currency = reader["estimate_currency"]?.ToString(),
                    Remarks = reader["estimate_remarks"]?.ToString(),
                    Status = Convert.ToInt32(reader["estimate_status"]),
                    CreatedDate = Convert.ToDateTime(reader["estimate_created"])
                };
            }

            return null;
        }
        public async Task<List<EstimateResponseDto>> GetEstimatesByLeadIdAsync(int leadId)
        {
            var list = new List<EstimateResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd =
                new MySqlCommand("hospital_estimate_by_lead", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_lead_id", leadId);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new EstimateResponseDto
                {
                    EstimateId = Convert.ToInt32(reader["estimate_id"]),
                    LeadId = Convert.ToInt32(reader["estimate_lead_id"]),
                    MinPrice = Convert.ToDecimal(reader["estimate_min_price"]),
                    MaxPrice = Convert.ToDecimal(reader["estimate_max_price"]),
                    Currency = reader["estimate_currency"]?.ToString(),
                    Remarks = reader["estimate_remarks"]?.ToString(),
                    Status = Convert.ToInt32(reader["estimate_status"]),
                    CreatedDate = Convert.ToDateTime(reader["estimate_created"])
                });
            }

            return list;
        }
        public async Task<List<EstimateResponseDto>> GetEstimatesByStatusAsync(int status)
        {
            var list = new List<EstimateResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd =
                new MySqlCommand("hospital_estimate_by_status", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_status", status);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new EstimateResponseDto
                {
                    EstimateId = Convert.ToInt32(reader["estimate_id"]),
                    LeadId = Convert.ToInt32(reader["estimate_lead_id"]),
                    MinPrice = Convert.ToDecimal(reader["estimate_min_price"]),
                    MaxPrice = Convert.ToDecimal(reader["estimate_max_price"]),
                    Currency = reader["estimate_currency"]?.ToString(),
                    Remarks = reader["estimate_remarks"]?.ToString(),
                    Status = Convert.ToInt32(reader["estimate_status"]),
                    CreatedDate = Convert.ToDateTime(reader["estimate_created"])
                });
            }

            return list;
        }
        public async Task<int> CreateEstimateAsync(EstimateRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_estimate_insert", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_lead_id", request.LeadId);
            cmd.Parameters.AddWithValue("@p_min_price", request.MinPrice);
            cmd.Parameters.AddWithValue("@p_max_price", request.MaxPrice);
            cmd.Parameters.AddWithValue("@p_currency", request.Currency);
            cmd.Parameters.AddWithValue("@p_remarks", request.Remarks);
            cmd.Parameters.AddWithValue("@p_status", 1);
            cmd.Parameters.AddWithValue("@p_created", DateTime.Now);

            await cmd.ExecuteNonQueryAsync();
            using var idCmd = new MySqlCommand("SELECT LAST_INSERT_ID()", conn);
            var newId = Convert.ToInt32(await idCmd.ExecuteScalarAsync());

            return newId;

        }

        public async Task<List<EstimateResponseDto>> GetEstimatesAsync()
        {
            var list = new List<EstimateResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_estimate_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_estimate_id", DBNull.Value);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new EstimateResponseDto
                {
                    EstimateId = Convert.ToInt32(reader["estimate_id"]),
                    LeadId = Convert.ToInt32(reader["estimate_lead_id"]),
                    MinPrice = Convert.ToDecimal(reader["estimate_min_price"]),
                    MaxPrice = Convert.ToDecimal(reader["estimate_max_price"]),
                    Currency = reader["estimate_currency"]?.ToString(),
                    Remarks = reader["estimate_remarks"]?.ToString(),
                    Status = Convert.ToInt32(reader["estimate_status"]),
                    CreatedDate = Convert.ToDateTime(reader["estimate_created"])
                });
            }

            return list;
        }

        public async Task<bool> UpdateEstimateStatusAsync(int estimateId, int status)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_estimate_update", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_estimate_id", estimateId);
            cmd.Parameters.AddWithValue("@p_status", status);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> DeleteEstimateAsync(int estimateId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_estimate_delete", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_estimate_id", estimateId);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        public async Task<int> GetHospitalUserIdAsync(int hospitalId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand(
                "SELECT h_profile_id FROM role_hospital_master WHERE h_id = @p_hospital_id", conn);

            cmd.Parameters.AddWithValue("@p_hospital_id", hospitalId);

            var result = await cmd.ExecuteScalarAsync();
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }
        #endregion

        #region Commission CRUD
        public async Task<List<CommissionResponseDto>> GetCommissionsByLeadIdAsync(int leadId)
        {
            var list = new List<CommissionResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("commission_master_by_lead", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_lead_id", leadId);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new CommissionResponseDto
                {
                    CommissionId = Convert.ToInt32(reader["commission_id"]),
                    LeadId = Convert.ToInt32(reader["commission_lead_id"]),
                    EstimateId = Convert.ToInt32(reader["commission_estimate_id"]),
                    CommissionAmount = Convert.ToDecimal(reader["commission_amount"]),
                    CommissionPercentage = Convert.ToDecimal(reader["commission_percentage"]),
                    Remarks = reader["commission_remarks"]?.ToString(),
                    Status = Convert.ToInt32(reader["commission_status"]),
                    CreatedDate = Convert.ToDateTime(reader["commission_created"])
                });
            }

            return list;
        }

        public async Task<CommissionResponseDto?> GetCommissionByIdAsync(int commissionId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("commission_master_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_commission_id", commissionId);

            using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            return new CommissionResponseDto
            {
                CommissionId = Convert.ToInt32(reader["commission_id"]),
                LeadId = Convert.ToInt32(reader["commission_lead_id"]),
                EstimateId = Convert.ToInt32(reader["commission_estimate_id"]),
                CommissionAmount = Convert.ToDecimal(reader["commission_amount"]),
                CommissionPercentage = Convert.ToDecimal(reader["commission_percentage"]),
                Remarks = reader["commission_remarks"]?.ToString(),
                Status = Convert.ToInt32(reader["commission_status"]),
                CreatedDate = Convert.ToDateTime(reader["commission_created"])
            };
        }
        public async Task<bool> CreateCommissionAsync(CommissionRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("commission_master_insert", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_lead_id", request.LeadId);
            cmd.Parameters.AddWithValue("@p_estimate_id", request.EstimateId);
            cmd.Parameters.AddWithValue("@p_amount", request.CommissionAmount);
            cmd.Parameters.AddWithValue("@p_percentage", request.CommissionPercentage);
            cmd.Parameters.AddWithValue("@p_remarks", request.Remarks);
            cmd.Parameters.AddWithValue("@p_status", 1);
            cmd.Parameters.AddWithValue("@p_created", DateTime.Now);

            await cmd.ExecuteNonQueryAsync();

            // Notification Insert
            using var notificationCmd = new MySqlCommand("notification_insert", conn);
            notificationCmd.CommandType = CommandType.StoredProcedure;

            notificationCmd.Parameters.AddWithValue("@p_user_id", 1);
            notificationCmd.Parameters.AddWithValue("@p_title", "Commission Created");
            notificationCmd.Parameters.AddWithValue("@p_message",
                $"Commission created successfully for Lead Id {request.LeadId}");
            notificationCmd.Parameters.AddWithValue("@p_module_name", "COMMISSION");
            notificationCmd.Parameters.AddWithValue("@p_reference_id", request.LeadId);

            await notificationCmd.ExecuteNonQueryAsync();

            return true;
        }

        public async Task<List<CommissionResponseDto>> GetCommissionsAsync()
        {
            var list = new List<CommissionResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("commission_master_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_commission_id", DBNull.Value);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new CommissionResponseDto
                {
                    CommissionId = Convert.ToInt32(reader["commission_id"]),
                    LeadId = Convert.ToInt32(reader["commission_lead_id"]),
                    EstimateId = Convert.ToInt32(reader["commission_estimate_id"]),
                    CommissionAmount = Convert.ToDecimal(reader["commission_amount"]),
                    CommissionPercentage = Convert.ToDecimal(reader["commission_percentage"]),
                    Remarks = reader["commission_remarks"]?.ToString(),
                    Status = Convert.ToInt32(reader["commission_status"]),
                    CreatedDate = Convert.ToDateTime(reader["commission_created"])
                });
            }

            return list;
        }

        public async Task<bool> UpdateCommissionStatusAsync(int commissionId, int status)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("commission_master_update", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_commission_id", commissionId);
            cmd.Parameters.AddWithValue("@p_status", status);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> DeleteCommissionAsync(int commissionId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("commission_master_delete", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_commission_id", commissionId);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        #endregion

        #region Lead Notes
        public async Task<bool> CreateLeadNoteAsync(LeadNoteRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("lead_note_insert", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_lead_id", request.LeadId);
            cmd.Parameters.AddWithValue("@p_note_text", request.NoteText);
            cmd.Parameters.AddWithValue("@p_created_by", request.CreatedBy);
            cmd.Parameters.AddWithValue("@p_created", DateTime.Now);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        public async Task<List<LeadNoteResponseDto>> GetLeadNotesAsync(int leadId)
        {
            var list = new List<LeadNoteResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("lead_note_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_lead_id", leadId);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new LeadNoteResponseDto
                {
                    NoteId = Convert.ToInt32(reader["note_id"]),
                    LeadId = Convert.ToInt32(reader["note_lead_id"]),
                    NoteText = reader["note_text"]?.ToString(),
                    CreatedBy = Convert.ToInt32(reader["note_created_by"]),
                    CreatedDate = Convert.ToDateTime(reader["note_created"])
                });
            }

            return list;
        }

        public async Task<bool> DeleteLeadNoteAsync(int noteId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("lead_note_delete", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_note_id", noteId);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }
        #endregion

        #region Medical Documents

        public async Task<bool> UploadMedicalDocumentAsync(MedicalDocumentUploadRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("medical_document_insert", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_inquiry_id", request.InquiryId);
            cmd.Parameters.AddWithValue("@p_file_name", request.File?.FileName);
            cmd.Parameters.AddWithValue("@p_file_url", request.FileUrl);
            cmd.Parameters.AddWithValue("@p_file_type", request.File?.ContentType);
            cmd.Parameters.AddWithValue("@p_access_level", request.AccessLevel);
            cmd.Parameters.AddWithValue("@p_created", DateTime.Now);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        public async Task<List<MedicalDocumentResponseDto>> GetMedicalDocumentsAsync(int? inquiryId)
        {
            var list = new List<MedicalDocumentResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("medical_document_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_document_id", DBNull.Value);
            cmd.Parameters.AddWithValue("@p_inquiry_id", inquiryId ?? (object)DBNull.Value);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new MedicalDocumentResponseDto
                {
                    DocumentId = Convert.ToInt32(reader["document_id"]),
                    InquiryId = Convert.ToInt32(reader["inquiry_id"]),
                    FileName = reader["file_name"]?.ToString(),
                    FileUrl = reader["file_url"]?.ToString(),
                    FileType = reader["file_type"]?.ToString(),
                    AccessLevel = reader["access_level"]?.ToString(),
                    ReviewStatus = reader["review_status"]?.ToString(),
                    ReviewNotes = reader["review_notes"]?.ToString(),
                    UploadedAt = Convert.ToDateTime(reader["uploaded_at"])
                });
            }

            return list;
        }

        public async Task<MedicalDocumentResponseDto?> GetMedicalDocumentByIdAsync(int documentId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("medical_document_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_document_id", documentId);
            cmd.Parameters.AddWithValue("@p_inquiry_id", DBNull.Value);

            using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            return new MedicalDocumentResponseDto
            {
                DocumentId = Convert.ToInt32(reader["document_id"]),
                InquiryId = Convert.ToInt32(reader["inquiry_id"]),
                FileName = reader["file_name"]?.ToString(),
                FileUrl = reader["file_url"]?.ToString(),
                FileType = reader["file_type"]?.ToString(),
                AccessLevel = reader["access_level"]?.ToString(),
                ReviewStatus = reader["review_status"]?.ToString(),
                ReviewNotes = reader["review_notes"]?.ToString(),
                UploadedAt = Convert.ToDateTime(reader["uploaded_at"])
            };
        }

        public async Task<bool> ReviewMedicalDocumentAsync(MedicalDocumentReviewRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("medical_document_review", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_document_id", request.DocumentId);
            cmd.Parameters.AddWithValue("@p_review_status", request.ReviewStatus);
            cmd.Parameters.AddWithValue("@p_review_notes", request.ReviewNotes);
            cmd.Parameters.AddWithValue("@p_reviewed_by", request.ReviewedBy);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        public async Task<bool> DeleteMedicalDocumentAsync(int documentId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("medical_document_delete", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_document_id", documentId);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        #endregion

        #region Hospital Assignment
        public async Task<bool> AssignHospitalAsync(HospitalAssignmentRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            // Hospital Assignment Insert
            using var cmd = new MySqlCommand("hospital_assignment_insert", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_lead_id", request.LeadId);
            cmd.Parameters.AddWithValue("@p_hospital_id", request.HospitalId);
            cmd.Parameters.AddWithValue("@p_assigned_by", request.AssignedBy);
            cmd.Parameters.AddWithValue("@p_remarks", request.Remarks);

            await cmd.ExecuteNonQueryAsync();

            // Notification Insert
            using var notificationCmd = new MySqlCommand("notification_insert", conn);
            notificationCmd.CommandType = CommandType.StoredProcedure;

            notificationCmd.Parameters.AddWithValue("@p_user_id", request.AssignedBy);
            notificationCmd.Parameters.AddWithValue("@p_title", "Hospital Assigned");
            notificationCmd.Parameters.AddWithValue("@p_message",
                $"Hospital assigned successfully for Lead Id {request.LeadId}");

            notificationCmd.Parameters.AddWithValue("@p_module_name", "HOSPITAL_ASSIGNMENT");
            notificationCmd.Parameters.AddWithValue("@p_reference_id", request.LeadId);

            await notificationCmd.ExecuteNonQueryAsync();

            return true;
        }

        public async Task<List<HospitalAssignmentResponseDto>> GetHospitalAssignmentsAsync(int? leadId, int? hospitalId)
        {
            var list = new List<HospitalAssignmentResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_assignment_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_assignment_id", DBNull.Value);
            cmd.Parameters.AddWithValue("@p_lead_id", leadId ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_hospital_id", hospitalId ?? (object)DBNull.Value);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new HospitalAssignmentResponseDto
                {
                    AssignmentId = Convert.ToInt32(reader["assignment_id"]),
                    LeadId = Convert.ToInt32(reader["lead_id"]),
                    HospitalId = Convert.ToInt32(reader["hospital_id"]),
                    AssignedBy = Convert.ToInt32(reader["assigned_by"]),
                    AssignedAt = Convert.ToDateTime(reader["assigned_at"]),
                    Status = reader["status"]?.ToString(),
                    Remarks = reader["remarks"]?.ToString(),
                    ResponseNotes = reader["response_notes"]?.ToString(),
                    EstimatedAmount = reader["estimated_amount"] == DBNull.Value
                                        ? null
                                        : Convert.ToDecimal(reader["estimated_amount"])
                });
            }

            return list;
        }

        public async Task<bool> UpdateHospitalAssignmentAsync(HospitalAssignmentRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_assignment_update", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_assignment_id", request.AssignmentId);
            cmd.Parameters.AddWithValue("@p_status", request.Status);
            cmd.Parameters.AddWithValue("@p_response_notes", request.ResponseNotes);
            cmd.Parameters.AddWithValue("@p_estimated_amount", request.EstimatedAmount);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        public async Task<bool> DeleteHospitalAssignmentAsync(int assignmentId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_assignment_delete", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_assignment_id", assignmentId);

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        #endregion

        #region Procedure CRUD
        public async Task<bool> CreateProcedureAsync(ProcedureRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("procedure_master_insert", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_procedure_name", request.ProcedureName);
            cmd.Parameters.AddWithValue("@p_slug", request.Slug);
            cmd.Parameters.AddWithValue("@p_speciality", request.Speciality);
            cmd.Parameters.AddWithValue("@p_category", request.Category);
            cmd.Parameters.AddWithValue("@p_description", request.Description);
            cmd.Parameters.AddWithValue("@p_aliases", request.Aliases);
            cmd.Parameters.AddWithValue("@p_complexity", request.Complexity);
            cmd.Parameters.AddWithValue("@p_seo_title", request.SeoTitle);
            cmd.Parameters.AddWithValue("@p_seo_description", request.SeoDescription);
            cmd.Parameters.AddWithValue("@p_recovery_category", request.RecoveryCategory);
            cmd.Parameters.AddWithValue("@p_recovery_time", request.RecoveryTime);
            cmd.Parameters.AddWithValue("@p_international_patient_eligible",
                request.InternationalPatientEligible ? 1 : 0);
            cmd.Parameters.AddWithValue("@p_created_by", request.CreatedBy);

            var result = await cmd.ExecuteNonQueryAsync();

            return result > 0;
        }
        public async Task<bool> UpdateProcedureAsync(ProcedureRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("procedure_master_update", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_procedure_id", request.ProcedureId);
            cmd.Parameters.AddWithValue("@p_procedure_name", request.ProcedureName);
            cmd.Parameters.AddWithValue("@p_slug", request.Slug);
            cmd.Parameters.AddWithValue("@p_speciality", request.Speciality);
            cmd.Parameters.AddWithValue("@p_category", request.Category);
            cmd.Parameters.AddWithValue("@p_description", request.Description);
            cmd.Parameters.AddWithValue("@p_aliases", request.Aliases);
            cmd.Parameters.AddWithValue("@p_seo_title", request.SeoTitle);
            cmd.Parameters.AddWithValue("@p_seo_description", request.SeoDescription);
            cmd.Parameters.AddWithValue("@p_complexity", request.Complexity);
            cmd.Parameters.AddWithValue("@p_recovery_category", request.RecoveryCategory);
            cmd.Parameters.AddWithValue("@p_recovery_time", request.RecoveryTime);
            cmd.Parameters.AddWithValue("@p_international_patient_eligible",
                request.InternationalPatientEligible ? 1 : 0);
            cmd.Parameters.AddWithValue("@p_updated_by", request.UpdatedBy);

            var result = await cmd.ExecuteNonQueryAsync();

            return result > 0;
        }
        public async Task<bool> DeleteProcedureAsync(int procedureId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("procedure_master_delete", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_procedure_id", procedureId);

            var result = await cmd.ExecuteNonQueryAsync();

            return result > 0;
        }
        public async Task<List<ProcedureResponseDto>> GetProceduresAsync()
        {
            var list = new List<ProcedureResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("procedure_master_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_procedure_id", DBNull.Value);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new ProcedureResponseDto
                {
                    ProcedureId = Convert.ToInt32(reader["procedure_id"]),
                    ProcedureName = reader["procedure_name"]?.ToString(),
                    Slug = reader["slug"]?.ToString(),
                    Speciality = reader["speciality"]?.ToString(),
                    Category = reader["category"]?.ToString(),
                    Description = reader["description"]?.ToString(),
                    Complexity = reader["complexity"]?.ToString(),
                    RecoveryCategory = reader["recovery_category"]?.ToString(),
                    RecoveryTime = reader["recovery_time"]?.ToString(),
                    InternationalPatientEligible =
                        Convert.ToInt32(reader["international_patient_eligible"]) == 1
                });
            }

            return list;
        }
        public async Task<ProcedureResponseDto?> GetProcedureByIdAsync(int procedureId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("procedure_master_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_procedure_id", procedureId);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new ProcedureResponseDto
                {
                    ProcedureId = Convert.ToInt32(reader["procedure_id"]),
                    ProcedureName = reader["procedure_name"]?.ToString(),
                    Slug = reader["slug"]?.ToString(),
                    Speciality = reader["speciality"]?.ToString(),
                    Category = reader["category"]?.ToString(),
                    Description = reader["description"]?.ToString(),
                    Complexity = reader["complexity"]?.ToString(),
                    RecoveryCategory = reader["recovery_category"]?.ToString(),
                    RecoveryTime = reader["recovery_time"]?.ToString(),
                    InternationalPatientEligible =
                        Convert.ToInt32(reader["international_patient_eligible"]) == 1
                };
            }

            return null;
        }

        #endregion

        #region Procedure Inclusion APIs
        public async Task<bool> CreateProcedureInclusionAsync(ProcedureInclusionRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("procedure_inclusion_insert", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_procedure_id", request.ProcedureId);
            cmd.Parameters.AddWithValue("@p_inclusion_name", request.InclusionName);
            cmd.Parameters.AddWithValue("@p_inclusion_description", request.InclusionDescription);

            var result = await cmd.ExecuteNonQueryAsync();

            return result > 0;
        }
        public async Task<bool> UpdateProcedureInclusionAsync(ProcedureInclusionRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("procedure_inclusion_update", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_inclusion_id", request.InclusionId);
            cmd.Parameters.AddWithValue("@p_procedure_id", request.ProcedureId);
            cmd.Parameters.AddWithValue("@p_inclusion_name", request.InclusionName);
            cmd.Parameters.AddWithValue("@p_inclusion_description", request.InclusionDescription);

            var result = await cmd.ExecuteNonQueryAsync();

            return result > 0;
        }
        public async Task<bool> DeleteProcedureInclusionAsync(int inclusionId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("procedure_inclusion_delete", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_inclusion_id", inclusionId);

            var result = await cmd.ExecuteNonQueryAsync();

            return result > 0;
        }
        public async Task<List<ProcedureInclusionResponseDto>> GetProcedureInclusionsAsync(int procedureId)
        {
            var list = new List<ProcedureInclusionResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("procedure_inclusion_view", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_procedure_id", procedureId);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new ProcedureInclusionResponseDto
                {
                    InclusionId = Convert.ToInt32(reader["inclusion_id"]),
                    ProcedureId = Convert.ToInt32(reader["procedure_id"]),
                    InclusionName = reader["inclusion_name"]?.ToString(),
                    InclusionDescription = reader["inclusion_description"]?.ToString()
                });
            }

            return list;
        }
        #endregion

        #region Procedure Exclusion APIs
        public async Task<bool> CreateProcedureExclusionAsync(ProcedureExclusionRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("procedure_exclusion_insert", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_procedure_id", request.ProcedureId);
            cmd.Parameters.AddWithValue("@p_exclusion_name", request.ExclusionName);
            cmd.Parameters.AddWithValue("@p_exclusion_description", request.ExclusionDescription);

            var result = await cmd.ExecuteNonQueryAsync();

            return result > 0;
        }
        public async Task<bool> UpdateProcedureExclusionAsync(ProcedureExclusionRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("procedure_exclusion_update", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_exclusion_id", request.ExclusionId);
            cmd.Parameters.AddWithValue("@p_procedure_id", request.ProcedureId);
            cmd.Parameters.AddWithValue("@p_exclusion_name", request.ExclusionName);
            cmd.Parameters.AddWithValue("@p_exclusion_description", request.ExclusionDescription);

            var result = await cmd.ExecuteNonQueryAsync();

            return result > 0;
        }
        public async Task<bool> DeleteProcedureExclusionAsync(int exclusionId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("procedure_exclusion_delete", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_exclusion_id", exclusionId);

            var result = await cmd.ExecuteNonQueryAsync();

            return result > 0;
        }
        public async Task<List<ProcedureExclusionResponseDto>> GetProcedureExclusionsAsync(int procedureId)
        {
            var list = new List<ProcedureExclusionResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("procedure_exclusion_view", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_procedure_id", procedureId);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new ProcedureExclusionResponseDto
                {
                    ExclusionId = Convert.ToInt32(reader["exclusion_id"]),
                    ProcedureId = Convert.ToInt32(reader["procedure_id"]),
                    ExclusionName = reader["exclusion_name"]?.ToString(),
                    ExclusionDescription = reader["exclusion_description"]?.ToString()
                });
            }

            return list;
        }
        #endregion

        #region Procedure FAQ
        public async Task<bool> CreateProcedureFaqAsync(ProcedureFaqRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("sp_procedure_faq_insert", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_procedure_id", request.ProcedureId);
            cmd.Parameters.AddWithValue("@p_question", request.Question);
            cmd.Parameters.AddWithValue("@p_answer", request.Answer);

            var result = await cmd.ExecuteNonQueryAsync();

            return result > 0;
        }
        public async Task<bool> UpdateProcedureFaqAsync(ProcedureFaqRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("sp_procedure_faq_update", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_faq_id", request.FaqId);
            cmd.Parameters.AddWithValue("@p_procedure_id", request.ProcedureId);
            cmd.Parameters.AddWithValue("@p_question", request.Question);
            cmd.Parameters.AddWithValue("@p_answer", request.Answer);

            var result = await cmd.ExecuteNonQueryAsync();

            return result > 0;
        }
        public async Task<bool> DeleteProcedureFaqAsync(int faqId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("sp_procedure_faq_delete", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_faq_id", faqId);

            var result = await cmd.ExecuteNonQueryAsync();

            return result > 0;
        }
        public async Task<List<ProcedureFaqResponseDto>> GetProcedureFaqsAsync(int procedureId)
        {
            var list = new List<ProcedureFaqResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("sp_procedure_faq_view", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_procedure_id", procedureId);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new ProcedureFaqResponseDto
                {
                    FaqId = Convert.ToInt32(reader["faq_id"]),
                    ProcedureId = Convert.ToInt32(reader["procedure_id"]),
                    Question = reader["question"]?.ToString(),
                    Answer = reader["answer"]?.ToString()
                });
            }

            return list;
        }
        #endregion

        #region Hospital Procedure Mapping
        public async Task<bool> CreateHospitalProcedureMappingAsync(HospitalProcedureMappingRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_procedure_mapping_insert", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_hospital_id", request.HospitalId);
            cmd.Parameters.AddWithValue("@p_procedure_id", request.ProcedureId);
            cmd.Parameters.AddWithValue("@p_created_by", request.CreatedBy);

            var result = await cmd.ExecuteNonQueryAsync();

            return result > 0;
        }
        public async Task<List<HospitalProcedureMappingResponseDto>> GetHospitalProcedureMappingsAsync()
        {
            var list = new List<HospitalProcedureMappingResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_procedure_mapping_view", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new HospitalProcedureMappingResponseDto
                {
                    MappingId = Convert.ToInt32(reader["mapping_id"]),
                    HospitalId = Convert.ToInt32(reader["hospital_id"]),
                    ProcedureId = Convert.ToInt32(reader["procedure_id"]),
                    HospitalName = reader["hospital_name"]?.ToString(),
                    ProcedureName = reader["procedure_name"]?.ToString()
                });
            }

            return list;
        }
        public async Task<bool> DeleteHospitalProcedureMappingAsync(int mappingId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_procedure_mapping_delete", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_mapping_id", mappingId);

            var result = await cmd.ExecuteNonQueryAsync();

            return result > 0;
        }
        #endregion

        #region Notification
        public async Task<bool> CreateNotificationAsync(NotificationRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "notification_insert";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new MySqlParameter("@p_user_id", request.UserId));
            cmd.Parameters.Add(new MySqlParameter("@p_title", request.Title));
            cmd.Parameters.Add(new MySqlParameter("@p_message", request.Message));
            cmd.Parameters.Add(new MySqlParameter("@p_module_name", request.ModuleName));
            cmd.Parameters.Add(new MySqlParameter("@p_reference_id", request.ReferenceId));

            var result = await cmd.ExecuteNonQueryAsync();
            return result > 0;
        }

        public async Task<List<NotificationResponseDto>> GetNotificationsAsync(int userId)
        {
            var list = new List<NotificationResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "notification_view";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new MySqlParameter("@p_user_id", userId));

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new NotificationResponseDto
                {
                    NotificationId = Convert.ToInt32(reader["notification_id"]),
                    Title = reader["title"]?.ToString(),
                    Message = reader["message"]?.ToString(),
                    ModuleName = reader["module_name"]?.ToString(),
                    ReferenceId = reader["reference_id"] == DBNull.Value
                                        ? 0
                                        : Convert.ToInt32(reader["reference_id"]),
                    IsRead = Convert.ToBoolean(reader["is_read"]),
                    CreatedAt = Convert.ToDateTime(reader["created_at"])
                });
            }

            return list;
        }

        public async Task<bool> MarkNotificationReadAsync(int notificationId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "notification_read";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new MySqlParameter("@p_notification_id", notificationId));

            var result = await cmd.ExecuteNonQueryAsync();
            return result > 0;
        }

        #endregion

        #region Package Moderation
        public async Task<bool> CreatePackageModerationAsync(int packageId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "package_moderation_insert";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new MySqlParameter("@p_package_id", packageId));

            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        public async Task<bool> ReviewPackageModerationAsync(PackageModerationRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "package_moderation_update";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new MySqlParameter("@p_package_id", request.PackageId));
            cmd.Parameters.Add(new MySqlParameter("@p_status", request.Status));
            cmd.Parameters.Add(new MySqlParameter("@p_remarks", request.Remarks ?? (object)DBNull.Value));
            cmd.Parameters.Add(new MySqlParameter("@p_reviewed_by", request.ReviewedBy));

            await cmd.ExecuteNonQueryAsync();
            return true;
        }
        public async Task<List<PackageModerationResponseDto>> GetPackageModerationsAsync()
        {
            var list = new List<PackageModerationResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "package_moderation_view";
            cmd.CommandType = CommandType.StoredProcedure;

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new PackageModerationResponseDto
                {
                    ModerationId = Convert.ToInt32(reader["moderation_id"]),
                    PackageId = Convert.ToInt32(reader["package_id"]),
                    PackageName = reader["client_package_name"]?.ToString(),
                    HospitalUserId = Convert.ToInt32(reader["hospital_user_id"]),  // ✅ Add
                    Status = reader["moderation_status"]?.ToString(),
                    Remarks = reader["moderation_remarks"] == DBNull.Value
                        ? null
                        : reader["moderation_remarks"].ToString(),
                    ReviewedBy = reader["reviewed_by"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(reader["reviewed_by"]),
                    ReviewedAt = reader["reviewed_at"] == DBNull.Value
                        ? null
                        : Convert.ToDateTime(reader["reviewed_at"]),
                    CreatedAt = Convert.ToDateTime(reader["created_at"])
                });
            }

            return list;
        }

        #endregion

        #region Hospital Management
        public async Task<bool> CreateHospitalAsync(HospitalCreateRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_master_insert", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            // Registration
            cmd.Parameters.AddWithValue("@p_full_name", request.FullName);
            cmd.Parameters.AddWithValue("@p_email", request.Email);
            cmd.Parameters.AddWithValue("@p_mobile", request.Mobile);
            cmd.Parameters.AddWithValue("@p_country", request.Country ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_state", request.State ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_city", request.City ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_address", request.Address ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_postal_code", request.PostalCode ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_created_by", request.CreatedBy);
            // Profile
            cmd.Parameters.AddWithValue("@p_profile_name", request.ProfileName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_profile_logo", request.ProfileLogo ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_profile_bio", request.ProfileBio ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_profile_phone", request.ProfilePhone ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_profile_email", request.ProfileEmail ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_map_url", request.MapUrl ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_working_hours", request.WorkingHours ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_establish_year", request.EstablishYear ?? (object)DBNull.Value);
            // Hospital Specific
            cmd.Parameters.AddWithValue("@p_credential_body", request.CredentialBody ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_ownership", request.Ownership ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_beds_no", request.BedsNo);
            cmd.Parameters.AddWithValue("@p_emergency_available", request.EmergencyAvailable ? 1 : 0);
            cmd.Parameters.AddWithValue("@p_ambulance_service", request.AmbulanceService ? 1 : 0);
            cmd.Parameters.AddWithValue("@p_specialized_department", request.SpecializedDepartment ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_doctors_no", request.DoctorsNo);
            cmd.Parameters.AddWithValue("@p_educational_qual", request.EducationalQualification ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_insurance_accepted", request.InsuranceAccepted ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_phone_1", request.Phone1 ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_phone_2", request.Phone2 ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_medical_system", request.MedicalSystem ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_care", request.Care ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_accommodation", request.Accommodation ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_international_service", request.InternationalPatientService ?? (object)DBNull.Value);

            var result = await cmd.ExecuteNonQueryAsync();
            return result > 0;
        }

        public async Task<bool> UpdateHospitalAsync(HospitalCreateRequestDto request)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_master_update", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_hospital_id", request.ClientId);
            // Registration
            cmd.Parameters.AddWithValue("@p_full_name", request.FullName);
            cmd.Parameters.AddWithValue("@p_mobile", request.Mobile);
            cmd.Parameters.AddWithValue("@p_country", request.Country ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_state", request.State ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_city", request.City ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_address", request.Address ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_postal_code", request.PostalCode ?? (object)DBNull.Value);
            // Profile
            cmd.Parameters.AddWithValue("@p_profile_name", request.ProfileName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_profile_logo", request.ProfileLogo ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_profile_bio", request.ProfileBio ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_profile_phone", request.ProfilePhone ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_profile_email", request.ProfileEmail ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_map_url", request.MapUrl ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_working_hours", request.WorkingHours ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_establish_year", request.EstablishYear ?? (object)DBNull.Value);
            // Hospital Specific
            cmd.Parameters.AddWithValue("@p_credential_body", request.CredentialBody ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_ownership", request.Ownership ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_beds_no", request.BedsNo);
            cmd.Parameters.AddWithValue("@p_emergency_available", request.EmergencyAvailable ? 1 : 0);
            cmd.Parameters.AddWithValue("@p_ambulance_service", request.AmbulanceService ? 1 : 0);
            cmd.Parameters.AddWithValue("@p_specialized_department", request.SpecializedDepartment ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_doctors_no", request.DoctorsNo);
            cmd.Parameters.AddWithValue("@p_educational_qual", request.EducationalQualification ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_insurance_accepted", request.InsuranceAccepted ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_phone_1", request.Phone1 ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_phone_2", request.Phone2 ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_medical_system", request.MedicalSystem ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_care", request.Care ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_accommodation", request.Accommodation ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@p_international_service", request.InternationalPatientService ?? (object)DBNull.Value);

            var result = await cmd.ExecuteNonQueryAsync();
            return result > 0;
        }

        public async Task<List<HospitalAdminResponseDto>> GetHospitalsAsync()
        {
            var list = new List<HospitalAdminResponseDto>();

            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_master_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_hospital_id", DBNull.Value);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                list.Add(MapHospital(reader));

            return list;
        }

        public async Task<HospitalAdminResponseDto?> GetHospitalByIdAsync(int hospitalId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_master_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_hospital_id", hospitalId);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
                return MapHospital(reader);

            return null;
        }

        public async Task<HospitalPerformanceDto?> GetHospitalPerformanceAsync(int hospitalId)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("hospital_performance_view", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_hospital_id", hospitalId);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new HospitalPerformanceDto
                {
                    HospitalId = hospitalId,
                    TotalPackages = Convert.ToInt32(reader["total_packages"]),
                    ApprovedPackages = Convert.ToInt32(reader["approved_packages"]),
                    TotalLeadsAssigned = Convert.ToInt32(reader["total_leads_assigned"]),
                    LeadsResponded = Convert.ToInt32(reader["leads_responded"])
                };
            }
            return null;
        }

        public async Task<bool> SetHospitalVerificationAsync(int hospitalId, bool isVerified)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand(@"
        UPDATE client_registration_master cr
        JOIN client_profile_master cp ON cp.c_reg_id = cr.client_id
        JOIN role_hospital_master h ON h.h_profile_id = cp.c_profile_id
        SET cr.client_isVerified = @verified, cr.client_updated = NOW()
        WHERE h.h_id = @id", conn);

            cmd.Parameters.AddWithValue("@verified", isVerified ? 1 : 0);
            cmd.Parameters.AddWithValue("@id", hospitalId);

            var result = await cmd.ExecuteNonQueryAsync();
            return result > 0;
        }

        public async Task<bool> SetHospitalStatusAsync(int hospitalId, bool isActive)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand(@"
                UPDATE client_registration_master cr
                JOIN client_profile_master cp ON cp.c_reg_id = cr.client_id
                JOIN role_hospital_master h ON h.h_profile_id = cp.c_profile_id
                SET cr.client_status = @status, cr.client_updated = NOW()
                WHERE h.h_id = @id", conn);

            cmd.Parameters.AddWithValue("@status", isActive ? 1 : 0);
            cmd.Parameters.AddWithValue("@id", hospitalId);

            var result = await cmd.ExecuteNonQueryAsync();
            return result > 0;
        }

        // Private helper - reader se DTO map karo
        private static HospitalAdminResponseDto MapHospital(DbDataReader reader)
        {
            // Helper functions
            static int SafeInt(DbDataReader r, string col) =>
                r[col] == DBNull.Value ? 0 : Convert.ToInt32(r[col]);

            static bool SafeBool(DbDataReader r, string col) =>
                r[col] != DBNull.Value && Convert.ToInt32(r[col]) == 1;

            static string? SafeStr(DbDataReader r, string col) =>
                r[col] == DBNull.Value ? null : r[col].ToString();

            static DateTime SafeDate(DbDataReader r, string col) =>
                r[col] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(r[col]);

            return new HospitalAdminResponseDto
            {
                HospitalId = SafeInt(reader, "h_id"),
                ProfileId = SafeInt(reader, "h_profile_id"),
                ClientId = SafeInt(reader, "c_reg_id"),

                // Registration
                FullName = SafeStr(reader, "client_full_name"),
                Email = SafeStr(reader, "client_email_address"),
                Mobile = SafeStr(reader, "client_mobile"),
                Country = SafeStr(reader, "client_country"),
                State = SafeStr(reader, "client_state"),
                City = SafeStr(reader, "client_city"),
                Address = SafeStr(reader, "client_address"),
                IsVerified = SafeBool(reader, "client_isVerified"),
                Status = SafeInt(reader, "client_status") == 1 ? "Active" : "Inactive",
                CreatedAt = SafeDate(reader, "client_created"),

                // Profile
                ProfileName = SafeStr(reader, "c_profile_name"),
                ProfileLogo = SafeStr(reader, "c_profile_logo"),
                ProfileBio = SafeStr(reader, "c_profile_bio"),
                ProfilePhone = SafeStr(reader, "c_profile_phone"),
                ProfileEmail = SafeStr(reader, "c_profile_email"),
                MapUrl = SafeStr(reader, "c_profile_map_url"),
                WorkingHours = SafeStr(reader, "c_profile_workingHours"),
                EstablishYear = SafeStr(reader, "c_profile_establish_year"),

                // Hospital Specific
                CredentialBody = SafeStr(reader, "h_credential_body"),
                Ownership = SafeStr(reader, "h_ownership"),
                BedsNo = SafeInt(reader, "h_beds_no"),
                EmergencyAvailable = SafeBool(reader, "h_emergency_available"),
                AmbulanceService = SafeBool(reader, "h_ambulance_service"),
                SpecializedDepartment = SafeStr(reader, "h_specialized_department"),
                DoctorsNo = SafeInt(reader, "h_doctorsNo"),
                EducationalQualification = SafeStr(reader, "h_educational_qualification"),
                InsuranceAccepted = SafeStr(reader, "h_issuranceAcepted"),
                Phone1 = SafeStr(reader, "h_phone_1"),
                Phone2 = SafeStr(reader, "h_phone_2"),
                MedicalSystem = SafeStr(reader, "h_medical_system"),
                Care = SafeStr(reader, "h_care"),
                Accommodation = SafeStr(reader, "h_accomodation"),
                InternationalPatientService = SafeStr(reader, "h_international_patient_service")
            };
        }

        #endregion

    }
}