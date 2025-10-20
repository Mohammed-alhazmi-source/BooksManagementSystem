using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BooksManagement.DAL
{
    public class BooksRepository
    {
        public static bool FindByID
            (
             long BookID, ref string Title, ref string ISBN, ref DateTime Publisher,
             ref string BookImagePath, ref int CategoryID, ref string AdditionalDetails,
             ref bool BookStatus
            )
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = "SELECT TOP 1 * FROM Books WHERE BookID = @BookID;";

            command.Parameters.AddWithValue("@BookID", BookID);
            command.Connection = connection;

            bool IsFind = false;
            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    IsFind = true;
                    Title = (string)reader["Title"];
                    ISBN = (string)reader["ISBN"];
                    Publisher = (DateTime)reader["Publisher"];

                    // BookImagePath
                    if (reader.IsDBNull(4))
                        BookImagePath = "";
                    else
                        BookImagePath = (string)reader["BookImagePath"];

                    CategoryID = (int)reader["CategoryID"];

                    // AdditionalDetails
                    if (reader.IsDBNull(6))
                        AdditionalDetails = "";
                    else
                        AdditionalDetails = (string)reader["AdditionalDetials"];

                    BookStatus = (bool)reader["BookStatus"];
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


        public static bool FindByTitle
            (
             ref long BookID, string Title, ref string ISBN, ref DateTime Publisher,
             ref string BookImagePath, ref int CategoryID, ref string AdditionalDetails,
             ref bool BookStatus
            )
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = "SELECT TOP 1 * FROM Books WHERE Title = @Title;";
            command.Parameters.AddWithValue("@Title", Title);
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
                    ISBN = (string)reader["ISBN"];
                    Publisher = (DateTime)reader["Publisher"];

                    // BookImagePath
                    if (reader.IsDBNull(4))
                        BookImagePath = "";
                    else
                        BookImagePath = (string)reader["BookImagePath"];

                    CategoryID = (int)reader["CategoryID"];

                    //AdditionalDetials
                    if (reader.IsDBNull(6))
                        AdditionalDetails = "";
                    else
                        AdditionalDetails = (string)reader["AdditionalDetials"];

                    BookStatus = (bool)reader["BookStatus"];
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


        public static long AddNewBook
            (
                string Title, string ISBN, DateTime Publisher, string BookImagePath, int CategoryID,
                string AdditionalDetials, bool BookStatus
            )
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"
                                     INSERT INTO Books
                                                        (
		                                                 Title, ISBN, Publisher, BookImagePath, CategoryID,
		                                                 AdditionalDetials ,BookStatus
		                                             	)
                                     VALUES
                                           (
	                               	         @Title,@ISBN,@Publisher,@BookImagePath,@CategoryID,
                                             @AdditionalDetials, @BookStatus	                               	   
	                               	       );
		                             SELECT SCOPE_IDENTITY();
                                   ";

            command.Parameters.AddWithValue("@Title", Title);
            command.Parameters.AddWithValue("@ISBN", ISBN);
            command.Parameters.AddWithValue("@Publisher", Publisher);

            if (BookImagePath == "")
                command.Parameters.AddWithValue("@BookImagePath", DBNull.Value);
            else
                command.Parameters.AddWithValue("@BookImagePath", BookImagePath);

            command.Parameters.AddWithValue("@CategoryID", CategoryID);

            if (AdditionalDetials == "")
                command.Parameters.AddWithValue("@AdditionalDetials", DBNull.Value);
            else
                command.Parameters.AddWithValue("@AdditionalDetials", AdditionalDetials);

            command.Parameters.AddWithValue("@BookStatus", BookStatus);

            command.Connection = connection;

            object Result;
            long BookID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();
                if (Result != null && long.TryParse(Result.ToString(), out long InsertedID))
                    BookID = InsertedID;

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


        public static bool Update
            (
                long BookID, string Title, string ISBN, DateTime Publisher, string BookImagePath,
                int CategoryID, string AdditionalDetials, bool BookStatus
            )
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"
                                     UPDATE Books
                                     SET Title = @Title, ISBN = @ISBN, Publisher = @Publisher,
                                         BookImagePath = @BookImagePath, CategoryID = @CategoryID,
                                         AdditionalDetials = @AdditionalDetials, BookStatus = @BookStatus
                                    WHERE BookID = @BookID;
                                   ";

            command.Parameters.AddWithValue("@BookID", BookID);
            command.Parameters.AddWithValue("@Title", Title);
            command.Parameters.AddWithValue("@ISBN", ISBN);
            command.Parameters.AddWithValue("@Publisher", Publisher);
            command.Parameters.AddWithValue("@BookStatus", BookStatus);

            if (BookImagePath == "")
                command.Parameters.AddWithValue("@BookImagePath", DBNull.Value);
            else
                command.Parameters.AddWithValue("@BookImagePath", BookImagePath);

            command.Parameters.AddWithValue("@CategoryID", CategoryID);

            if (AdditionalDetials == "")
                command.Parameters.AddWithValue("@AdditionalDetials", DBNull.Value);
            else
                command.Parameters.AddWithValue("@AdditionalDetials", AdditionalDetials);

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


        public static bool Delete(long BookID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Books SET BookStatus = @BookStatus
                                    WHERE BookID = @BookID;";

            command.Parameters.AddWithValue("@BookID", BookID);
            command.Parameters.AddWithValue("@BookStatus", 0);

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

        public static bool ActiveBook(long BookID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Books 
                                    SET BookStatus = @BookStatus WHERE BookID = @BookID;";

            command.Parameters.AddWithValue("@BookID", BookID);
            command.Parameters.AddWithValue("@BookStatus", true);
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

        public static bool IsExistsAndActiveBook(long BookID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"
                                     SELECT TOP 1 * FROM Books 
                                     WHERE BookID = @BookID AND BookStatus = @BookStatus;
                                   ";

            command.Parameters.AddWithValue("@BookID", BookID);
            command.Parameters.AddWithValue("@BookStatus", 1);

            command.Connection = connection;

            bool IsExistsAndActive = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                IsExistsAndActive = reader.HasRows;
                
                reader.Close();
            }
            catch (Exception)
            {
                IsExistsAndActive = false;
            }
            finally
            {
                connection.Close();
            }
            return IsExistsAndActive;
        }

        public static bool IsExistsAndInActiveBook(long BookID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"
                                     SELECT TOP 1 * FROM Books 
                                     WHERE BookID = @BookID AND BookStatus = @BookStatus;
                                   ";

            command.Parameters.AddWithValue("@BookID", BookID);
            command.Parameters.AddWithValue("@BookStatus", false);

            command.Connection = connection;

            bool IsExistsAndInActive = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                IsExistsAndInActive = reader.HasRows;

                reader.Close();
            }
            catch (Exception)
            {
                IsExistsAndInActive = false;
            }
            finally
            {
                connection.Close();
            }
            return IsExistsAndInActive;
        }
        
        public static DataTable GetAllBooks()
        {
            DataTable ActiveBooks = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterBooksAndCategoriesView;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    ActiveBooks.Load(reader);
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }

            return ActiveBooks;
        }

        public static List<string> GetBooksNames()
        {
            List<string> BooksNames = new List<string>();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT Title FROM Books;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while(reader.Read())
                {
                    BooksNames.Add((string)reader["Title"]);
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

            return BooksNames;
        }

        public static List<string> GetAllBooksNames()
        {
            List<string> Books = new List<string>();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT Title FROM Books;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Books.Add((string)reader["Title"]);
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

            return Books;
        }

        public static long GetBookIDLastInserted()
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT MAX(BookID) AS BookID FROM Books;";

            command.Connection = connection;

            long BookID = -1;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while(reader.Read())
                {
                    BookID = (long)reader["BookID"];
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
            return BookID;
        }

        public static DataTable GetAllActiveBooks()
        {
            DataTable ActiveBooks = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterActiveBooksAndCategories;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    ActiveBooks.Load(reader);
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }

            return ActiveBooks;
        }

        public static DataTable GetAllInActiveBooks()
        {
            DataTable InActiveBooks = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterInActiveBooksAndCategories;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    InActiveBooks.Load(reader);
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }

            return InActiveBooks;
        }

        public static int GetBooksCount()
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT COUNT(*) AS BooksCount FROM Books 
                                    WHERE BookStatus = @BookStatus";

            command.Parameters.AddWithValue("@BookStatus", true);

            command.Connection = connection;

            int BooksCount = 0;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                    BooksCount = (int)reader["BooksCount"];

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return BooksCount;
        }

        public static List<string> GetBookAuthorsNames(string Title)
        {
            List<string> BookAuthorsNames = new List<string>();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"
                                    SELECT 
                                    	Book_Authors.AuthorName
                                    	FROM 
                                    (
                                    SELECT 
                                    	B.Title,A.AuthorName
                                    FROM
                                    	Books_Authors BA
                                    JOIN
                                    	Books B
                                    ON
                                    	BA.BookID = B.BookID
                                    JOIN
                                    	Authors A
                                    ON
                                    	BA.AuthorID = A.AuthorID
                                    GROUP BY B.Title,A.AuthorName
                                    HAVING B.Title = @Title
                                    )Book_Authors";

            command.Parameters.AddWithValue("@Title", Title);

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    BookAuthorsNames.Add((string)reader["AuthorName"]);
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
            return BookAuthorsNames;
        }
    }
}