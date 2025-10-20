using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BooksManagement.DAL
{
    public class UsersRepository
    {
        public static bool FindByID(long UserID, ref string UserName, ref string Phone, ref string Email,
                                    ref bool UserStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Users WHERE UserID = @UserID;";

            command.Parameters.AddWithValue("@UserID", UserID);

            command.Connection = connection;

            bool IsFind = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    IsFind = true;

                    UserName = (string)reader["UserName"];

                    //Phone
                    if (reader.IsDBNull(2))
                        Phone = "";
                    else
                        Phone = (string)reader["Phone"];

                    //Email
                    if (reader.IsDBNull(3))
                        Email = "";
                    else
                        Email = (string)reader["Email"];

                    UserStatus = (bool)reader["UserStatus"];
                }

                reader.Close();
            }
            catch (Exception)
            {
                IsFind = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFind;
        }

        public static bool FindByName(ref long UserID, string UserName, ref string Phone, ref string Email,
                            ref bool UserStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Users WHERE UserName = @UserName;";

            command.Parameters.AddWithValue("@UserName", UserName);

            command.Connection = connection;

            bool IsFind = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    IsFind = true;

                    UserID = (long)reader["UserID"];

                    //Phone
                    if (reader.IsDBNull(2))
                        Phone = "";
                    else
                        Phone = (string)reader["Phone"];

                    //Email
                    if (reader.IsDBNull(3))
                        Email = "";
                    else
                        Email = (string)reader["Email"];

                    UserStatus = (bool)reader["UserStatus"];
                }

                reader.Close();
            }
            catch (Exception)
            {
                IsFind = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFind;
        }

        public static long AddNewUser(string UserName, string Phone, string Email, bool UserStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"INSERT INTO Users(UserName, Phone, Email, UserStatus)
                                    VALUES (@UserName, @Phone, @Email, @UserStatus);
                                    SELECT SCOPE_IDENTITY();";

            command.Parameters.AddWithValue("@UserName", UserName);

            if (Phone == "")
                command.Parameters.AddWithValue("@Phone", DBNull.Value);
            else
                command.Parameters.AddWithValue("@Phone", Phone);

            if (Email == "")
                command.Parameters.AddWithValue("@Email", DBNull.Value);
            else
                command.Parameters.AddWithValue("@Email", Email);

            command.Parameters.AddWithValue("@UserStatus", UserStatus);

            command.Connection = connection;

            object Result;
            long UserID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();

                if (Result != null && long.TryParse(Result.ToString(), out long InsertedID))
                    UserID = InsertedID;
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return UserID;
        }

        public static bool Update(long UserID, string UserName, string Phone, string Email, bool UserStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Users 
                                    SET UserName = @UserName, Phone = @Phone, Email = @Email, 
                                        UserStatus = @UserStatus
                                    WHERE UserID = @UserID;";

            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@UserStatus", UserStatus);

            if (Phone == "")
                command.Parameters.AddWithValue("@Phone", DBNull.Value);
            else
                command.Parameters.AddWithValue("@Phone", Phone);

            if (Email == "")
                command.Parameters.AddWithValue("@Email", DBNull.Value);
            else
                command.Parameters.AddWithValue("@Email", Email);

            command.Connection = connection;

            int RowsAffected = 0;

            try
            {
                connection.Open();

                RowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return (RowsAffected > 0);
        }

        public static bool Delete(long UserID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Users 
                                    SET UserStatus = @UserStatus 
                                    WHERE UserID = @UserID AND UserStatus = @Active;";

            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@UserStatus", false);
            command.Parameters.AddWithValue("@Active", true);

            command.Connection = connection;

            int RowsAffected = 0;

            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return (RowsAffected > 0);
        }

        public static bool ActiveUser(long UserID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Users 
                                    SET UserStatus = @UserStatus 
                                    WHERE UserID = @UserID AND UserStatus = @InActive;";

            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@UserStatus", true);
            command.Parameters.AddWithValue("@InActive", false);

            command.Connection = connection;

            int RowsAffected = 0;

            try
            {
                connection.Open();
                RowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return (RowsAffected > 0);
        }

        public static bool IsExists(long UserID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Users 
                                    WHERE UserID = @UserID;";

            command.Parameters.AddWithValue("@UserID", UserID);

            command.Connection = connection;

            bool IsExists = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                IsExists = reader.HasRows;
            }
            catch (Exception)
            {
                IsExists = false;
            }
            finally
            {
                connection.Close();
            }
            return IsExists;
        }

        public static bool IsActiveAndExists(long UserID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Users 
                                    WHERE UserID = @UserID AND UserStatus = @UserStatus;";

            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@UserStatus", true);

            command.Connection = connection;

            bool IsExists = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                IsExists = reader.HasRows;
            }
            catch (Exception)
            {
                IsExists = false;
            }
            finally
            {
                connection.Close();
            }
            return IsExists;
        }

        public static DataTable GetAllActiveUsers()
        {
            DataTable ActiveUsers = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM Users WHERE UserStatus = @UserStatus;";
            command.Parameters.AddWithValue("@UserStatus", true);
            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    ActiveUsers.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return ActiveUsers;
        }

        public static DataTable GetAllInActiveUsers()
        {
            DataTable InActiveUsers = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM Users WHERE UserStatus = @UserStatus;";
            command.Parameters.AddWithValue("@UserStatus", false);
            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    InActiveUsers.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return InActiveUsers;
        }

        public static DataTable GetAllUsers()
        {
            DataTable Users = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterUsersView";
            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    Users.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return Users;
        }

        public static List<string> GetUsersNames()
        {
            List<string> usersNames = new List<string>();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT UserName FROM Users;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while(reader.Read())
                {
                    usersNames.Add((string)reader["UserName"]);
                }

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return usersNames;
        }

        public static long GetUserIDByUserName(string UserName)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 UserID  FROM Users WHERE UserName = @UserName";

            command.Parameters.AddWithValue("@UserName", UserName);

            command.Connection = connection;

            object Result;
            long UserID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();

                if (Result != null && long.TryParse(Result.ToString(), out long ID))
                    UserID = ID;
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return UserID;
        }

        public static int GetUsersCount()
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT COUNT(*) AS UsersCount FROM Users
                                    WHERE UserStatus = @UserStatus";

            command.Parameters.AddWithValue("@UserStatus", true);

            command.Connection = connection;

            int UsersCount = 0;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                    UsersCount = (int)reader["UsersCount"];

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return UsersCount;
        }
    }
}