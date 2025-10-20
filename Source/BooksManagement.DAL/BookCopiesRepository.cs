using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BooksManagement.DAL
{
    public class BookCopiesRepository
    {
        public static bool FindByName(ref long BookCopyID, string BookName, ref bool BookCopyStatus,
                                      ref bool RecordStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM MasterBooksAndBookCopiesView 
                                    WHERE BookName = @BookName;";

            command.Parameters.AddWithValue("@BookName", BookName);

            command.Connection = connection;

            bool IsFind = false;

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    IsFind = true;
                    BookCopyID = (long)reader["BookCopyID"];
                    BookCopyStatus = (bool)reader["CopyStatus"];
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

        public static bool FindByID(long BookCopyID, ref long BookID, ref bool BookCopyStatus,
                              ref bool RecordStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM BookCopies 
                                    WHERE BookCopyID = @BookCopyID;";

            command.Parameters.AddWithValue("@BookCopyID", BookCopyID);

            command.Connection = connection;

            bool IsFind = false;

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    IsFind = true;
                    BookID = (long)reader["BookID"];
                    BookCopyStatus = (bool)reader["CopyStatus"];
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

        public static long AddNewBookCopy(long BookID, bool BookCopyStatus, bool RecordStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"INSERT INTO BookCopies(BookID, CopyStatus, RecordStatus)
                                    VALUES(@BookID,@CopyStatus,@RecordStatus);
                                    SELECT SCOPE_IDENTITY();";

            command.Parameters.AddWithValue("@BookID", BookID);
            command.Parameters.AddWithValue("@CopyStatus", BookCopyStatus);
            command.Parameters.AddWithValue("@RecordStatus", RecordStatus);

            command.Connection = connection;

            object Result;
            long BookCopyID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();

                if (Result != null && long.TryParse(Result.ToString(), out long InsertedID))
                    BookCopyID = InsertedID;
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return BookCopyID;
        }

        public static long GetBookIDByBookName(string BookName)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT BookID FROM Books WHERE Title = @BookName";

            command.Parameters.AddWithValue("@BookName", BookName);

            command.Connection = connection;

            object Result;
            long BookID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();
                
                if (Result != null && long.TryParse(Result.ToString(), out long ID))
                    BookID = ID;
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return BookID;
        }

        public static bool Update(long BookCopyID, bool BookCopyStatus, bool RecordStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE BookCopies
                                    SET CopyStatus   = @BookCopyStatus,
                                    RecordStatus     = @RecordStatus
                                    WHERE BookCopyID = @BookCopyID;";

            command.Parameters.AddWithValue("@BookCopyID", BookCopyID);
            command.Parameters.AddWithValue("@BookCopyStatus", BookCopyStatus);
            command.Parameters.AddWithValue("@RecordStatus", RecordStatus);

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

        public static bool Delete(long BookCopyID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE BookCopies 
                                    SET RecordStatus = @RecordStatus
                                    WHERE BookCopyID = @BookCopyID AND RecordStatus = @RecordActive;";

            command.Parameters.AddWithValue("@BookCopyID", BookCopyID);
            command.Parameters.AddWithValue("@RecordStatus", false);
            command.Parameters.AddWithValue("@RecordActive", true);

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

        public static bool ActiveBookCopy(long BookCopyID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE BookCopies 
                                    SET RecordStatus = @RecordStatus
                                    WHERE BookCopyID = @BookCopyID AND RecordStatus = @InActive";

            command.Parameters.AddWithValue("@BookCopyID", BookCopyID);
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

        public static bool IsExistsBy(long BookCopyID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM BookCopies 
                                    WHERE BookCopyID = @BookCopyID;";

            command.Parameters.AddWithValue("@BookCopyID", BookCopyID);          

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

        public static DataTable GetAllActiveBookCopies()
        {
            DataTable ActiveBookCopies = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterBooksAndBookCopiesView WHERE RecordStatus = @Status";

            command.Parameters.AddWithValue("@Status", true);

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    ActiveBookCopies.Load(reader);
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return ActiveBookCopies;
        }

        public static DataTable GetAllInActiveBookCopies()
        {
            DataTable InActiveBookCopies = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterBooksAndBookCopiesView WHERE RecordStatus = @Status";

            command.Parameters.AddWithValue("@Status", false);

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    InActiveBookCopies.Load(reader);
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return InActiveBookCopies;
        }

        public static List<long> GetAllCopiesActiveForBook(long BookID)
        {
            List<long> bookCopies = new List<long>();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"
                                    SELECT 
                                    	BC.BookCopyID
                                    FROM
                                    	BookCopies BC
                                    JOIN
                                    	Books B
                                    ON
                                    	B.BookID = BC.BookID
                                    WHERE 
                                    	BC.CopyStatus = @CopyStatus AND B.BookID = @BookID;";

            command.Parameters.AddWithValue("@CopyStatus", true);
            command.Parameters.AddWithValue("@BookID", BookID);

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while(reader.Read())
                {
                    bookCopies.Add((long)reader["BookCopyID"]);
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
            return bookCopies;
        }

        public static List<long> GetAllCopiesForBook(long BookID)
        {
            List<long> bookCopies = new List<long>();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"
                                    SELECT 
                                    	BC.BookCopyID
                                    FROM
                                    	BookCopies BC
                                    JOIN
                                    	Books B
                                    ON
                                    	B.BookID = BC.BookID
                                    WHERE 
                                    	B.BookID = @BookID";

            command.Parameters.AddWithValue("@BookID", BookID);

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    bookCopies.Add((long)reader["BookCopyID"]);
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
            return bookCopies;
        }

        public static DataTable GetBooksCopiesFreeSpace()
        {
            DataTable bookCopies = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterBooksCopiesFreeSpace";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    bookCopies.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return bookCopies;
        }

        public static DataTable GetBooksCopiesBorrowed()
        {
            DataTable bookCopies = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterBooksCopiesBorrowed;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    bookCopies.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return bookCopies;
        }

        public static DataTable GetBooksCopiesTheLate()
        {
            DataTable booksCopiesTheLate = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterBooksCopiesTheLate;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    booksCopiesTheLate.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return booksCopiesTheLate;
        }

        public static DataTable GetBookCopyMaxReservation()
        {
            DataTable bookCopyMaxReservation = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = "SELECT * FROM MasterBookCopyMaxReservation;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    bookCopyMaxReservation.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return bookCopyMaxReservation;
        }

        public static DataTable GetBookCopyMinReservation()
        {
            DataTable bookCopyMinReservation = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = "SELECT * FROM MasterBookCopyMinReservation;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    bookCopyMinReservation.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return bookCopyMinReservation;
        }

        public static DataTable GetBookCopiesMax()
        {
            DataTable bookCopiesMax = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterBookCopiesMax;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    bookCopiesMax.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return bookCopiesMax;
        }

        public static DataTable GetBookCopiesMin()
        {
            DataTable bookCopiesMin = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = "SELECT * FROM MasterBookCopiesMin;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    bookCopiesMin.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return bookCopiesMin;
        }
    }
}