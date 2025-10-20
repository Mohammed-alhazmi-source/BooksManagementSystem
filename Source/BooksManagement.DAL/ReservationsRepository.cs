using System;
using System.Data;
using System.Data.SqlClient;

namespace BooksManagement.DAL
{
    public class ReservationsRepository
    {
        public static bool FindByID
                                    (
                                       long ReservationID, ref long FK_UserID,
                                       ref long FK_BookCopyID,
                                       ref DateTime ReservationDate, ref bool ReservationStatus,
                                       ref bool RecordStatus
                                    )
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Reservations
                                    WHERE ReservationID = @ReservationID;";

            command.Parameters.AddWithValue("@ReservationID", ReservationID);

            command.Connection = connection;

            bool IsFind = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    IsFind = true;

                    FK_UserID = (long)reader["UserID"];
                    FK_BookCopyID = (long)reader["BookCopyID"];
                    ReservationDate = (DateTime)reader["ReservationDate"];
                    ReservationStatus = (bool)reader["ReservationStatus"];
                    RecordStatus = (bool)reader["RecordStatus"];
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


        public static long AddNewReservation
            (
              long UserID, long BookCopyID, DateTime ReservationDate,
              bool ReservationStatus, bool RecordStatus
            )
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"INSERT INTO Reservations
                                       (
                                          UserID, BookCopyID,ReservationDate,
                                          ReservationStatus,RecordStatus
                                       ) 
                                    VALUES
                                       (
                                         @UserID, @BookCopyID, @ReservationDate, 
                                         @ReservationStatus, @RecordStatus
                                       );
                                    SELECT SCOPE_IDENTITY();";

            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@BookCopyID", BookCopyID);
            command.Parameters.AddWithValue("@ReservationDate", ReservationDate);
            command.Parameters.AddWithValue("@ReservationStatus", ReservationStatus);
            command.Parameters.AddWithValue("@RecordStatus", RecordStatus);

            command.Connection = connection;

            object Result;
            long ReservationID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();

                if (Result != null && long.TryParse(Result.ToString(), out long InsertedID))
                    ReservationID = InsertedID;
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return ReservationID;
        }


        public static bool Update(long ReservationID, bool ReservationStatus, bool RecordStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Reservations
                                    SET ReservationStatus = @ReservationStatus,
                                        RecordStatus = @RecordStatus
                                    WHERE ReservationID = @ReservationID;";

            command.Parameters.AddWithValue("@ReservationStatus", ReservationStatus);
            command.Parameters.AddWithValue("@RecordStatus", RecordStatus);
            command.Parameters.AddWithValue("@ReservationID", ReservationID);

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

        public static bool Delete(long ReservationID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Reservations
                                   SET RecordStatus = @RecordStatus
                                   WHERE ReservationID = @ReservationID AND RecordStatus = @Active;";

            command.Parameters.AddWithValue("@ReservationID", ReservationID);
            command.Parameters.AddWithValue("@RecordStatus", false);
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

        public static bool ActiveReservation(long ReservationID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Reservations
                                    SET RecordStatus = @RecordStatus
                                    WHERE ReservationID = @ReservationID AND RecordStatus = @InActive";

            command.Parameters.AddWithValue("@ReservationID", ReservationID);
            command.Parameters.AddWithValue("@RecordStatus", true);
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

        public static bool IsExists(long ReservationID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);
            
            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Reservations WHERE ReservationID = @ReservationID";

            command.Parameters.AddWithValue("@ReservationID", ReservationID);

            command.Connection = connection;

            object Result;
            long reservationID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();

                if (Result != null && long.TryParse(Result.ToString(), out long ID))
                    reservationID = ID;
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return (reservationID > 0);
        }

        public static DataTable GetAllReservations()
        {
            DataTable Reservations = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterReservationsView;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    Reservations.Load(reader);
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return Reservations;
        }

        public static DataTable GetAllInActiveReservations()
        {
            DataTable InActiveReservations = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterReservationsView WHERE RecordStatus = @RecordStatus;";

            command.Parameters.AddWithValue("@RecordStatus", false);

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    InActiveReservations.Load(reader);
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return InActiveReservations;
        }
    }
}