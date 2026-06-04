using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace Project1
{
    internal enum UserRole
    {
        User,
        Admin
    }

    internal sealed record AuthenticatedUser(int Id, string Username, UserRole Role, string Status)
    {
        public bool IsAdmin => Role == UserRole.Admin;
        public string DisplayRole => IsAdmin ? "Admin" : "Staff";

        public static AuthenticatedUser FromStatus(int id, string username, string? status)
        {
            string normalizedStatus = string.IsNullOrWhiteSpace(status) ? "User" : status.Trim();
            UserRole role = normalizedStatus.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                ? UserRole.Admin
                : UserRole.User;

            return new AuthenticatedUser(id, username, role, normalizedStatus);
        }
    }

    internal sealed record AuthResult(bool Succeeded, AuthenticatedUser? User, string Message)
    {
        public static AuthResult Success(AuthenticatedUser user, string message = "Login successful.") =>
            new(true, user, message);

        public static AuthResult Failure(string message) =>
            new(false, null, message);
    }

    internal sealed record RegistrationResult(bool Succeeded, string Message)
    {
        public static RegistrationResult Success(string message = "Registered successfully.") =>
            new(true, message);

        public static RegistrationResult Failure(string message) =>
            new(false, message);
    }

    internal static class AuthSession
    {
        public static AuthenticatedUser? CurrentUser { get; private set; }

        public static void SignIn(AuthenticatedUser user)
        {
            CurrentUser = user;
        }

        public static void SignOut()
        {
            CurrentUser = null;
        }
    }

    internal sealed class AuthenticationService
    {
        public AuthResult SignIn(string username, string password)
        {
            username = username.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return AuthResult.Failure("Enter both username and password.");
            }

            using SqlConnection connect = new(DatabaseConfig.ConnectionString);
            connect.Open();

            const string query = "SELECT TOP 1 id, username, password, status FROM users WHERE username = @username";
            using SqlCommand cmd = new(query, connect);
            cmd.Parameters.Add("@username", SqlDbType.VarChar, 256).Value = username;

            int id;
            string storedUsername;
            string storedPassword;
            string status;

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (!reader.Read())
                {
                    return AuthResult.Failure("Incorrect username or password.");
                }

                id = Convert.ToInt32(reader["id"]);
                storedUsername = reader["username"]?.ToString() ?? username;
                storedPassword = reader["password"]?.ToString() ?? string.Empty;
                status = reader["status"]?.ToString() ?? "User";
            }

            if (IsBlockedStatus(status))
            {
                return AuthResult.Failure("This account is disabled. Contact an admin.");
            }

            if (!PasswordHasher.Verify(password, storedPassword))
            {
                return AuthResult.Failure("Incorrect username or password.");
            }

            if (PasswordHasher.NeedsUpgrade(storedPassword))
            {
                UpdatePasswordHash(connect, id, PasswordHasher.Hash(password));
            }

            return AuthResult.Success(AuthenticatedUser.FromStatus(id, storedUsername, status));
        }

        public RegistrationResult RegisterUser(string username, string password, string confirmPassword)
        {
            username = username.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return RegistrationResult.Failure("Username and password are required.");
            }

            if (password.Trim().Length < 8)
            {
                return RegistrationResult.Failure("Invalid password. At least 8 characters are required.");
            }

            if (password != confirmPassword)
            {
                return RegistrationResult.Failure("Passwords do not match.");
            }

            using SqlConnection connect = new(DatabaseConfig.ConnectionString);
            connect.Open();

            const string checkUser = "SELECT COUNT(*) FROM users WHERE username = @username";
            using (SqlCommand checkCmd = new(checkUser, connect))
            {
                checkCmd.Parameters.Add("@username", SqlDbType.VarChar, 256).Value = username;
                int existingUsers = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (existingUsers > 0)
                {
                    return RegistrationResult.Failure($"{username} is already taken.");
                }
            }

            const string insertUser =
                "INSERT INTO users (username, password, status, date_created) VALUES (@username, @password, @status, @date)";

            using SqlCommand cmd = new(insertUser, connect);
            cmd.Parameters.Add("@username", SqlDbType.VarChar, 256).Value = username;
            cmd.Parameters.Add("@password", SqlDbType.VarChar, -1).Value = PasswordHasher.Hash(password);
            cmd.Parameters.Add("@status", SqlDbType.VarChar, 50).Value = "User";
            cmd.Parameters.Add("@date", SqlDbType.Date).Value = DateTime.Today;
            cmd.ExecuteNonQuery();

            return RegistrationResult.Success();
        }

        private static bool IsBlockedStatus(string status)
        {
            string normalized = status.Trim();
            return normalized.Equals("Inactive", StringComparison.OrdinalIgnoreCase)
                || normalized.Equals("Disabled", StringComparison.OrdinalIgnoreCase)
                || normalized.Equals("Blocked", StringComparison.OrdinalIgnoreCase)
                || normalized.Equals("Suspended", StringComparison.OrdinalIgnoreCase);
        }

        private static void UpdatePasswordHash(SqlConnection connect, int userId, string hash)
        {
            const string update = "UPDATE users SET password = @password WHERE id = @id";
            using SqlCommand cmd = new(update, connect);
            cmd.Parameters.Add("@password", SqlDbType.VarChar, -1).Value = hash;
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = userId;
            cmd.ExecuteNonQuery();
        }
    }

    internal static class PasswordHasher
    {
        private const string Prefix = "PBKDF2";
        private const int Iterations = 100_000;
        private const int SaltSize = 16;
        private const int KeySize = 32;

        public static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                KeySize);

            return $"{Prefix}$SHA256${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(key)}";
        }

        public static bool Verify(string password, string storedPassword)
        {
            if (IsHashed(storedPassword))
            {
                return VerifyHash(password, storedPassword);
            }

            return FixedTimeEquals(password, storedPassword);
        }

        public static bool NeedsUpgrade(string storedPassword) => !IsHashed(storedPassword);

        private static bool IsHashed(string storedPassword) =>
            storedPassword.StartsWith($"{Prefix}$", StringComparison.Ordinal);

        private static bool VerifyHash(string password, string storedPassword)
        {
            string[] parts = storedPassword.Split('$');

            if (parts.Length != 5
                || !parts[0].Equals(Prefix, StringComparison.Ordinal)
                || !parts[1].Equals("SHA256", StringComparison.Ordinal)
                || !int.TryParse(parts[2], out int iterations))
            {
                return false;
            }

            try
            {
                byte[] salt = Convert.FromBase64String(parts[3]);
                byte[] expectedKey = Convert.FromBase64String(parts[4]);
                byte[] actualKey = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    expectedKey.Length);

                return CryptographicOperations.FixedTimeEquals(actualKey, expectedKey);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static bool FixedTimeEquals(string left, string right)
        {
            byte[] leftBytes = Encoding.UTF8.GetBytes(left);
            byte[] rightBytes = Encoding.UTF8.GetBytes(right);

            return leftBytes.Length == rightBytes.Length
                && CryptographicOperations.FixedTimeEquals(leftBytes, rightBytes);
        }
    }
}
