using MedicostReact.Server.Data;
using MedicostReact.Server.DTOs.Request;
using MedicostReact.Server.DTOs.Response;
using MySql.Data.MySqlClient;
using System.Data;

namespace MedicostReact.Server.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly DbConnectionFactory _dbFactory;

        public AuthRepository(DbConnectionFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        // ✅ Admin data fetch — password verify Service mein hoga
        public async Task<AdminLoginData?> GetAdminByUsernameAsync(string username, string password, string type)
        {
            using var conn = (MySqlConnection)_dbFactory.CreateConnection();
            await conn.OpenAsync();

            // Session fetch
            var data = new AdminLoginData();
            using var sessionCmd = new MySqlCommand("session_master_view", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            sessionCmd.Parameters.AddWithValue("@sts", "1");
            using var sessionReader = await sessionCmd.ExecuteReaderAsync();
            if (await sessionReader.ReadAsync())
            {
                data.CurrentSessionId = sessionReader[0]?.ToString() ?? "";
                data.CurrentSession = sessionReader[1]?.ToString() ?? "";
            }
            await sessionReader.CloseAsync();

            // ✅ Purana SP — plain text password
            using var cmd = new MySqlCommand("admin_login_view", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@unme", username);
            cmd.Parameters.AddWithValue("@pass", password);
            cmd.Parameters.AddWithValue("@typ", type);

            using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            data.Username = reader["admin_username"]?.ToString() ?? "";
            data.Type = reader["admin_type"]?.ToString() ?? "";

            return data;
        }

        // ✅ Client data fetch — password verify Service mein hoga
        public async Task<ClientLoginData?> GetClientByEmailAsync(string email)
        {
            using var conn = (MySqlConnection)_dbFactory.CreateConnection();
            await conn.OpenAsync();

            using var cmd = new MySqlCommand("client_registration_master_login", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@mail", email);

            using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            return new ClientLoginData
            {
                Id = Convert.ToInt32(reader["client_id"]),
                Email = reader["client_email_address"]?.ToString() ?? "",
                Role = reader["client_role"]?.ToString() ?? "",
                PasswordHash = reader["client_passwordhash"]?.ToString() ?? "",
                Salt = reader["client_pass_salt"]?.ToString() ?? "",
                IsActive = true, // ✅ SP mein WHERE client_status = 1 — matlab active hai
                IsFranchise = reader["client_isfranchise"] != DBNull.Value
                                && Convert.ToInt32(reader["client_isfranchise"]) == 1,
                IsVerified = reader["client_isVerified"] != DBNull.Value
                                && Convert.ToInt32(reader["client_isVerified"]) == 1,
                IsLegacyHash = false,
                HospitalId = reader["hospital_id"] != DBNull.Value ?
                Convert.ToInt32(reader["hospital_id"]) : null
            };
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM client_registration_master WHERE client_email_address = @email",
                conn);
            cmd.Parameters.AddWithValue("@email", email);
            return Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
        }

        public async Task SaveResetTokenAsync(string email, string token, DateTime expiresAt)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = new MySqlCommand("password_reset_token_create", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_email", email);
            cmd.Parameters.AddWithValue("@p_token", token);
            cmd.Parameters.AddWithValue("@p_expires_at", expiresAt);
            await cmd.ExecuteNonQueryAsync();
        }

        // ✅ Token valid + expiry check
        public async Task<bool> IsResetTokenValidAsync(string token)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = new MySqlCommand(
                @"SELECT COUNT(*) FROM password_reset_tokens
                  WHERE token = @token
                  AND expires_at > UTC_TIMESTAMP()
                  AND is_used = 0",
                conn);
            cmd.Parameters.AddWithValue("@token", token);
            return Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;
        }

        public async Task<bool> ExecuteResetPasswordAsync(string token, string hash, string salt)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = new MySqlCommand("password_reset_execute", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@p_token", token);
            cmd.Parameters.AddWithValue("@p_password_hash", hash);
            cmd.Parameters.AddWithValue("@p_salt", salt);
            await cmd.ExecuteNonQueryAsync();
            return true;
        }

        // ✅ Legacy hash migration ke liye
        public async Task UpdatePasswordHashAsync(int clientId, string hash, string salt)
        {
            using var conn = _dbFactory.CreateConnection();
            await conn.OpenAsync();
            using var cmd = new MySqlCommand(
                @"UPDATE client_registration_master
                  SET client_passwordhash = @hash,
                      client_pass_salt    = @salt,
                      is_legacy_hash      = 0
                  WHERE client_id = @id",
                conn);
            cmd.Parameters.AddWithValue("@hash", hash);
            cmd.Parameters.AddWithValue("@salt", salt);
            cmd.Parameters.AddWithValue("@id", clientId);
            await cmd.ExecuteNonQueryAsync();
        }
    }
}