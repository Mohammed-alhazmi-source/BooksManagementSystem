using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BooksManagement.DAL
{
    public class BorrowingRepository
    {
        public static bool FindByID
            (
              long BorrowID, ref long BookCopyID, ref long UserID, ref DateTime BorrowingDate,
              ref DateTime DueDate, ref DateTime? ActualReturnDate, ref bool BorrowStatus
            )
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Borrowing WHERE BorrowID = @BorrowID;";

            command.Parameters.AddWithValue("@BorrowID", BorrowID);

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
                    UserID = (long)reader["UserID"];
                    BorrowingDate = (DateTime)reader["BorrowingDate"];
                    DueDate = (DateTime)reader["DueDate"];

                    //ActualReturnDate
                    if (reader.IsDBNull(5))
                        ActualReturnDate = null;
                    else
                        ActualReturnDate = (DateTime)reader["ActualReturnDate"];

                    BorrowStatus = (bool)reader["BorrowStatus"];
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

        public static long AddNewBorrow
            (long BookCopyID, long UserID, DateTime BorrowingDate, DateTime DueDate)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"
                                    INSERT INTO Borrowing
                                               (BookCopyID,UserID ,BorrowingDate ,DueDate)
                                         VALUES
                                               (@BookCopyID,@UserID,@BorrowingDate, @DueDate);
                                    SELECT SCOPE_IDENTITY();";

            command.Parameters.AddWithValue("@BookCopyID", BookCopyID);
            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@BorrowingDate", BorrowingDate);
            command.Parameters.AddWithValue("@DueDate", DueDate);

            command.Connection = connection;

            object Result;
            long BorrowID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();

                if (Result != null && long.TryParse(Result.ToString(), out long InsertedID))
                    BorrowID = InsertedID;
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return BorrowID;
        }

        public static bool Update(long BorrowID, DateTime? ActualReturnDate, bool BorrowStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Borrowing
                                    SET ActualReturnDate = @ActualReturnDate, BorrowStatus = @BorrowStatus
                                    WHERE BorrowID = @BorrowID";

            if (ActualReturnDate == null)
                command.Parameters.AddWithValue("@ActualReturnDate", DBNull.Value);
            else
                command.Parameters.AddWithValue("@ActualReturnDate", ActualReturnDate);

            command.Parameters.AddWithValue("@BorrowStatus", BorrowStatus);
            command.Parameters.AddWithValue("@BorrowID", BorrowID);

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

        public static bool Delete(long BorrowID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Borrowing
                                    SET BorrowStatus = @BorrowStatus
                                    WHERE BorrowID = @BorrowID AND BorrowStatus = @Active;";

            command.Parameters.AddWithValue("@BorrowID", BorrowID);
            command.Parameters.AddWithValue("@BorrowStatus", false);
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

        public static bool ActiveBorrow(long BorrowID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Borrowing
                                    SET BorrowStatus = @BorrowStatus
                                    WHERE BorrowID = @BorrowID AND BorrowStatus = @InActive;";

            command.Parameters.AddWithValue("@BorrowID", BorrowID);
            command.Parameters.AddWithValue("@BorrowStatus", true);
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

        public static bool IsExists(long BorrowID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Borrowing WHERE BorrowID = @BorrowID";

            command.Parameters.AddWithValue("@BorrowID", BorrowID);

            command.Connection = connection;

            object Result;
            long borrowID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();

                if (Result != null && long.TryParse(Result.ToString(), out long ID))
                    borrowID = ID;
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return (borrowID > 0);
        }

        public static bool IsExistsAndActive(long BookCopyID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Borrowing 
                                    WHERE BookCopyID = @BookCopyID
                                    AND BorrowStatus = @BorrowStatus;";

            command.Parameters.AddWithValue("@BookCopyID", BookCopyID);
            command.Parameters.AddWithValue("@BorrowStatus", true);

            command.Connection = connection;

            bool isExistsAndActive = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                isExistsAndActive = reader.HasRows;
            }
            catch (Exception)
            {
                isExistsAndActive = false;
            }
            finally
            {
                connection.Close();
            }
            return isExistsAndActive;
        }

        public static DataTable GetAllBorrowing()
        {
            DataTable AllBorrowing = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterBorrowingView";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    AllBorrowing.Load(reader);
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return AllBorrowing;
        }

        public static DataTable GetAllInActiveBorrowing()
        {
            DataTable AllInActiveBorrowing = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterBorrowingView WHERE BorrowStatus = @BorrowStatus;";

            command.Parameters.AddWithValue("@BorrowStatus", false);

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    AllInActiveBorrowing.Load(reader);
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return AllInActiveBorrowing;
        }

        public static long GetBorrowIDForUser(long UserID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"
                                    SELECT 
			                         	Bo.BorrowID
			                        FROM
			                         	Borrowing Bo
		    	                    JOIN
			 	                        Users U
			                        ON
			                        	BO.UserID = U.UserID
			                        WHERE 
                                    Bo.BorrowID NOT IN
                                                      (
                                                        SELECT BorrowID FROM Fines 
                                                        WHERE UserID = @UserID
                                                       );";

            command.Parameters.AddWithValue("@UserID", UserID);

            command.Connection = connection;

            object Result;
            long BorrowID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();

                if (Result != null && long.TryParse(Result.ToString(), out long ID))
                    BorrowID = ID;
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return BorrowID;
        }

        public static long GetBorrowIDForUser(long UserID, long BookID, long BookCopyID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"
                                       SELECT 
                                          	Bo.BorrowID
                                       FROM
                                          	Borrowing Bo
                                       JOIN
                                          	BookCopies BC
                                       ON
                                          	Bo.BookCopyID = BC.BookCopyID
                                       JOIN
                                          	Users U
                                       ON
                                          	Bo.UserID = U.UserID
                                       JOIN
                                          	Books B
                                       ON
                                          	BC.BookID = B.BookID
                                       
                                       WHERE U.UserID        = @UserID              AND 
                                             Bo.BorrowStatus = @BorrowStatus        AND 
                                             B.BookID        = @BookID              AND 
                                             BC.BookCopyID   = @BookCopyID		     AND
                                       	  Bo.BorrowID IN
                                       	  (
                                       	   SELECT  
                                       			  Bo.BorrowID
                                       		FROM
                                       			Borrowing Bo
                                       		LEFT JOIN
                                       			Fines F
                                       		ON
                                       			Bo.BorrowID = F.BorrowID
                                       		WHERE 
                                       			F.BorrowID IS NULL AND Bo.ActualReturnDate <> Bo.DueDate
                                       	  );";
            //command.CommandText = @"
            //                        SELECT 
            //                        	Bo.BorrowID, Bo.BookCopyID,B.BookID, Bo.BorrowStatus
            //                        FROM
            //                        	Borrowing Bo
            //                        JOIN
            //                        	BookCopies BC
            //                        ON
            //                        	Bo.BookCopyID = BC.BookCopyID
            //                        JOIN
            //                        	Users U
            //                        ON
            //                        	Bo.UserID = U.UserID
            //                        JOIN
            //                        	Books B
            //                        ON
            //                        	BC.BookID = B.BookID
                                    
            //                        WHERE U.UserID        = @UserID              AND 
            //                              Bo.BorrowStatus = @BorrowStatus        AND 
            //                              B.BookID        = @BookID              AND 
            //                              BC.BookCopyID   = @BookCopyID
            //                        ;";

            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@BorrowStatus", false);
            command.Parameters.AddWithValue("@BookID", BookID);
            command.Parameters.AddWithValue("@BookCopyID", BookCopyID);

            command.Connection = connection;

            object Result;
            long BorrowID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();

                if (Result != null && long.TryParse(Result.ToString(), out long ID))
                    BorrowID = ID;
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return BorrowID;
        }

        public static List<long> GetAllBookCopiesBorrowedForUser(long UserID, long BookID)
        {
            List<long> bookCopies = new List<long>();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();


            //command.CommandText = @"
            //                        SELECT 
            //                        	BO.BookCopyID
            //                        FROM
            //                        	Borrowing Bo
            //                        LEFT JOIN
            //                        	Fines F
            //                        ON
            //                        	Bo.BorrowID = F.BorrowID
            //                        WHERE 
            //                        	F.BorrowID IS NULL AND Bo.ActualReturnDate <> Bo.DueDate";
            // هذا استعلام يرجع النسخ للمستخدم المؤهلة للغرامة يعني النسخة تم ارجاعها فعليا وهناك تاخير ولم تدفع الغرامة
            // على النسخة بعد
            command.CommandText = @"
                                    SELECT 
                                     Bo.BookCopyID
                                    FROM
                                    	Borrowing Bo
                                    JOIN
                                    	BookCopies BC
                                    ON
                                    	Bo.BookCopyID = BC.BookCopyID
                                    JOIN
                                    	Users U
                                    ON
                                    	Bo.UserID = U.UserID
                                    JOIN
                                    	Books B
                                    ON
                                    	BC.BookID = B.BookID
                                    LEFT JOIN
             Fines F
             ON Bo.BorrowID = F.BorrowID
                                    WHERE U.UserID = @UserID AND 
                                          Bo.BorrowStatus = @InActiveStatus AND
                                       B.BookID = @BookID AND
             F.BorrowID IS NULL AND
                                          --Bo.BookCopyID NOT IN (SELECT BookCopyID FROM MasterFinesView) AND
                                          Bo.ActualReturnDate <> Bo.DueDate;";

            command.Parameters.AddWithValue("@CopyStatus", true);
            command.Parameters.AddWithValue("@BookID", BookID);
            command.Parameters.AddWithValue("@InActiveStatus", false);
            command.Parameters.AddWithValue("@UserID", UserID);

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
    }
}