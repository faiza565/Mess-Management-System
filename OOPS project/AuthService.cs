using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Text;

namespace OOPS_project
{
    public static class AuthService
    {
        public static Person? Authenticate(string email, string password, Role expectedRole)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT Email, Password, FullName, EmployeeNumber, ContactNumber, Role FROM Users WHERE Email = @email AND Password = @password";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@password", password);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string roleStr = reader["Role"].ToString();
                            Role role = Enum.Parse<Role>(roleStr);
                            if (role != expectedRole) return null;
                            string fullName = reader["FullName"].ToString();
                            string empNo = reader["EmployeeNumber"].ToString();
                            string contact = reader["ContactNumber"].ToString();
                            return role switch
                            {
                                Role.User => new User(email, password, fullName, empNo, contact),
                                Role.Admin => new Admin(email, password, fullName, empNo, contact),
                                Role.ChefSupervisor => new ChefSupervisor(email, password, fullName, empNo, contact),
                                _ => null
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}


