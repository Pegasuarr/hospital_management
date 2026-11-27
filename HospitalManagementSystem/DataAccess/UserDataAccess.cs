using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Microsoft.Data.SqlClient;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Helpers;

namespace HospitalManagementSystem.DataAccess
{
    public class UserDataAccess
    {
        public User? Authenticate(string username, string role)
        {
            string query = DatabaseHelper.IsPostgreSql
                ? @"SELECT UserID, Username, Password, FullName, Role, IsActive, CreatedAt 
                   FROM Users 
                   WHERE LOWER(Username) = LOWER(@Username)
                     AND (
                          LOWER(Role) = LOWER(@Role)
                          OR (@Role IN ('Admin', 'Administrator') AND LOWER(Role) IN ('admin', 'administrator'))
                     )
                     AND IsActive = TRUE"
                : @"SELECT UserID, Username, Password, FullName, Role, IsActive, CreatedAt 
                   FROM Users 
                   WHERE LOWER(Username) = LOWER(@Username)
                     AND (
                          LOWER(Role) = LOWER(@Role)
                          OR (@Role IN ('Admin', 'Administrator') AND LOWER(Role) IN ('admin', 'administrator'))
                     )
                     AND IsActive = 1";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@Username", username.Trim()),
                new SqlParameter("@Role", role.Trim())
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new User
                {
                    UserID = Convert.ToInt32(row["UserID"]),
                    Username = row["Username"].ToString() ?? "",
                    Password = row["Password"].ToString() ?? "",
                    FullName = row["FullName"].ToString() ?? "",
                    Role = row["Role"].ToString() ?? "",
                    IsActive = Convert.ToBoolean(row["IsActive"]),
                    CreatedAt = Convert.ToDateTime(row["CreatedAt"])
                };
            }
            return null;
        }

        public User? GetUserByRole(string role)
        {
            string query = DatabaseHelper.IsPostgreSql
                ? @"SELECT UserID, Username, Password, FullName, Role, IsActive, CreatedAt 
                   FROM Users 
                   WHERE (
                          LOWER(Role) = LOWER(@Role)
                          OR (@Role IN ('Admin', 'Administrator') AND LOWER(Role) IN ('admin', 'administrator'))
                   )
                   AND IsActive = TRUE
                   ORDER BY UserID ASC
                   LIMIT 1"
                : @"SELECT TOP 1 UserID, Username, Password, FullName, Role, IsActive, CreatedAt 
                   FROM Users 
                   WHERE (
                          LOWER(Role) = LOWER(@Role)
                          OR (@Role IN ('Admin', 'Administrator') AND LOWER(Role) IN ('admin', 'administrator'))
                   )
                   AND IsActive = 1
                   ORDER BY UserID ASC";

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@Role", role.Trim())
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new User
                {
                    UserID = Convert.ToInt32(row["UserID"]),
                    Username = row["Username"].ToString() ?? "",
                    Password = row["Password"].ToString() ?? "",
                    FullName = row["FullName"].ToString() ?? "",
                    Role = row["Role"].ToString() ?? "",
                    IsActive = Convert.ToBoolean(row["IsActive"]),
                    CreatedAt = Convert.ToDateTime(row["CreatedAt"])
                };
            }
            return null;
        }

        public DataTable GetAllUsers()
        {
            string query = @"SELECT UserID, Username, FullName, Role, IsActive, CreatedAt 
                             FROM Users 
                             ORDER BY UserID DESC";
            return DatabaseHelper.ExecuteQuery(query);
        }

        public bool AddUser(User user)
        {
            string query = @"INSERT INTO Users (Username, Password, FullName, Role, IsActive)
                             VALUES (@Username, @Password, @FullName, @Role, @IsActive)";

            string hashedPassword = PasswordHelper.HashPassword(user.Password);

            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@Username", user.Username.Trim()),
                new SqlParameter("@Password", hashedPassword),
                new SqlParameter("@FullName", user.FullName.Trim()),
                new SqlParameter("@Role", user.Role),
                new SqlParameter("@IsActive", user.IsActive)
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateUser(User user, bool updatePassword = false)
        {
            string query;
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@UserID", user.UserID),
                new SqlParameter("@FullName", user.FullName.Trim()),
                new SqlParameter("@Role", user.Role),
                new SqlParameter("@IsActive", user.IsActive)
            };

            if (updatePassword && !string.IsNullOrWhiteSpace(user.Password))
            {
                query = @"UPDATE Users 
                          SET FullName = @FullName, Role = @Role, IsActive = @IsActive, Password = @Password 
                          WHERE UserID = @UserID";
                parameters.Add(new SqlParameter("@Password", PasswordHelper.HashPassword(user.Password)));
            }
            else
            {
                query = @"UPDATE Users 
                          SET FullName = @FullName, Role = @Role, IsActive = @IsActive 
                          WHERE UserID = @UserID";
            }

            return DatabaseHelper.ExecuteNonQuery(query, parameters.ToArray()) > 0;
        }

        public bool DeleteUser(int userId)
        {
            string query = "DELETE FROM Users WHERE UserID = @UserID";
            SqlParameter[] parameters = new[] { new SqlParameter("@UserID", userId) };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool ChangePassword(int userId, string newPassword)
        {
            string query = "UPDATE Users SET Password = @Password WHERE UserID = @UserID";
            SqlParameter[] parameters = new[]
            {
                new SqlParameter("@UserID", userId),
                new SqlParameter("@Password", PasswordHelper.HashPassword(newPassword))
            };
            return DatabaseHelper.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}
