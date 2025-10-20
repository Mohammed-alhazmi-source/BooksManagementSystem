using System;
using System.Data;
using System.Data.SqlClient;

namespace BooksManagement.DAL
{
    public class LoginsRepository
    {
        public static bool FindByID(long LoginID, ref string UserName, 
                                    ref DateTime LoginDateTime, ref DateTime? LogoutDateTime)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Logins WHERE LoginID = @LoginID;";

            command.Parameters.AddWithValue("@LoginID", LoginID);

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
                    LoginDateTime = (DateTime)reader["LoginDateTime"];

                    if (reader.IsDBNull(3))
                        LogoutDateTime = null;
                    else
                        LogoutDateTime = (DateTime?)reader["LogoutDateTime"];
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

        public static long AddNewLogin(string UserName, DateTime LoginDateTime)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"INSERT INTO Logins(UserName,LoginDateTime)
                                    VALUES(@UserName, @LoginDateTime);
                                    SELECT SCOPE_IDENTITY();";

            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("LoginDateTime", LoginDateTime);

            command.Connection = connection;

            object Result;
            long LoginID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();

                if (Result != null && long.TryParse(Result.ToString(), out long InsertedID))
                    LoginID = InsertedID;
            }
            catch (Exception)
            {
                LoginID = -1;
            }
            finally
            {
                connection.Close();
            }
            return LoginID;
        }

        public static bool Update(long LoginID, DateTime? LogoutDateTime)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Logins 
                                    SET LogoutDateTime = @LogoutDateTime 
                                    WHERE LoginID = @LoginID;";

            command.Parameters.AddWithValue("@LoginID", LoginID);

            if (LogoutDateTime == null)
                command.Parameters.AddWithValue("@LogoutDateTime", DBNull.Value);
            else
                command.Parameters.AddWithValue("@LogoutDateTime", LogoutDateTime);

            command.Connection = connection;

            int RowsAffected = 0;

            try
            {
                connection.Open();

                RowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception)
            {
                RowsAffected = 0;
            }
            finally
            {
                connection.Close();
            }
            return (RowsAffected > 0);
        }

        public static DataTable GetAllLogins()
        {
            DataTable Logins = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = "SELECT * FROM MasterAllLogins;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    Logins.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return Logins;
        }
    }
}