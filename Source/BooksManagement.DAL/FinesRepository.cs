using System;
using System.Data;
using System.Data.SqlClient;

namespace BooksManagement.DAL
{
    public class FinesRepository
    {
        public static bool FindByID(long FineID, ref long UserID, ref long BorrowID, ref decimal FineAmount,
            ref bool FineStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Fines WHERE FineID = @FineID;";

            command.Parameters.AddWithValue("@FineID", FineID);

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
                    BorrowID = (long)reader["BorrowID"];
                    FineAmount = (decimal)reader["FineAmount"];
                    FineStatus = (bool)reader["FineStatus"];
                }

                reader.Close();
            }
            catch (System.Exception)
            {
                IsFind = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFind;
        }

        public static long AddNewFine(long UserID, long BorrowID, decimal FineAmount)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"INSERT INTO Fines(UserID, BorrowID, FineAmount)
                                    VALUES(@UserID, @BorrowID, @FineAmount);
                                    SELECT SCOPE_IDENTITY();";

            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@BorrowID", BorrowID);
            command.Parameters.AddWithValue("@FineAmount", FineAmount);

            command.Connection = connection;

            object Result;
            long FineID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();

                if (Result != null && long.TryParse(Result.ToString(), out long InsertedID))
                    FineID = InsertedID;
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return FineID;
        }

        public static bool Update(long FineID, decimal FineAmount, bool FineStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Fines
                                    SET FineAmount = @FineAmount, FineStatus = @FineStatus
                                    WHERE FineID = @FineID;";

            command.Parameters.AddWithValue("@FineID", FineID);
            command.Parameters.AddWithValue("@FineAmount", FineAmount);
            command.Parameters.AddWithValue("FineStatus", FineStatus);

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

        public static bool Delete(long FineID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Fines
                                    SET FineStatus = @FineStatus
                                    WHERE FineID = @FineID AND FineStatus = @Active";

            command.Parameters.AddWithValue("@FineID", FineID);
            command.Parameters.AddWithValue("@FineStatus", false);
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

        public static bool ActiveFine(long FineID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Fines
                                    SET FineStatus = @FineStatus
                                    WHERE FineID = @FineID AND FineStatus = @InActive;";

            command.Parameters.AddWithValue("@FineID", FineID);
            command.Parameters.AddWithValue("@FineStatus", true);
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

        public static bool IsExists(long FineID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Fines WHERE FineID = @FineID";

            command.Parameters.AddWithValue("@FineID", FineID);

            command.Connection = connection;

            object Result;
            long fineID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();

                if (Result != null && long.TryParse(Result.ToString(), out long ID))
                    fineID = ID;
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return (fineID > 0);
        }

        public static DataTable GetAllFines()
        {
            DataTable AllFines = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterFinesView;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    AllFines.Load(reader);
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return AllFines;
        }

        public static DataTable GetAllInActiveFines()
        {
            DataTable AllInActiveFines = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterFinesView WHERE FineStatus = @FineStatus;";

            command.Parameters.AddWithValue("@FineStatus", false);

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    AllInActiveFines.Load(reader);
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return AllInActiveFines;
        }
    }
}