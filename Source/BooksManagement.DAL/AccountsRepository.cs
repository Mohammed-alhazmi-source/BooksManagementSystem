using System;
using System.Data;
using System.Data.SqlClient;

namespace BooksManagement.DAL
{
    public class AccountsRepository
    {
        public static bool FindByID(long AccountID, ref string UserName, ref string Password, ref short Permission)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Accounts WHERE AccountID = @AccountID;";

            command.Parameters.AddWithValue("@AccountID", AccountID);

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
                    Password = (string)reader["Password"];
                    Permission = (short)reader["Permission"];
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

        public static bool FindByUserNameAndPassword(ref long AccountID, string UserName, 
                                                     string Password, ref short Permission)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Accounts WHERE 
                                    UserName = @UserName AND Password = @Password;";

            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);

            command.Connection = connection;

            bool IsFind = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                
                while (reader.Read())
                {
                    IsFind = true;
                    AccountID = (long)reader["AccountID"];
                    Permission = (short)reader["Permission"];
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

        public static long AddNewAccount(string UserName, string Password, short Permission)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"INSERT INTO Accounts(UserName, Password, Permission)
                                    VALUES(@UserName, @Password, @Permission);
                                    SELECT SCOPE_IDENTITY();";

            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@Permission", Permission);

            command.Connection = connection;

            object Result;
            long AccountID = -1;

            try
            {
                connection.Open();
                Result = command.ExecuteScalar();

                if (Result != null && long.TryParse(Result.ToString(), out long InsertedID))
                    AccountID = InsertedID;
            }
            catch (Exception)
            {
                AccountID = -1;
            }
            finally
            {
                connection.Close();
            }
            return AccountID;
        }

        public static bool Update(long AccountID, string UserName, string Password, short Permission)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Accounts                                   
                                    SET UserName = @UserName, Password = @Password, Permission = @Permission
                                    WHERE AccountID = @AccountID;";

            command.Parameters.AddWithValue("@AccountID", AccountID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("Password", Password);
            command.Parameters.AddWithValue("@Permission", Permission);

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

        public static bool Delete(long AccountID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"DELETE FROM Accounts WHERE AccountID = @AccountID;";

            command.Parameters.AddWithValue("@AccountID", AccountID);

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

        public static bool IsExists(long AccountID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Accounts WHERE AccountID = @AccountID;";

            command.Parameters.AddWithValue("@AccountID", AccountID);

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

        public static DataTable GetAllAccounts()
        {
            DataTable getAllAccounts = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM Accounts";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    getAllAccounts.Load(reader);
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return getAllAccounts;
        }
    }
}
