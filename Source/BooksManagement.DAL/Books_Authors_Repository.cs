using System;
using System.Data;
using System.Data.SqlClient;

namespace BooksManagement.DAL
{
    public class Books_Authors_Repository
    {
        private static bool FindByName(ref long ID, ref long AuthorID, ref long BookID, 
            ref bool Status, string SearchName)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Books_Authors 
                                    WHERE AuthorID = @AuthorID OR BookName = @BookID;";

            command.Parameters.AddWithValue("@AuthorID", AuthorID);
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
                    ID = (long)reader["BAID"];
                    AuthorID = (long)reader["AuthorID"];
                    BookID = (long)reader["BookID"];
                    Status = (bool)reader["Book_Author_Status"];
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

        public static bool FindByID(long ID, ref long AuthorID, ref long BookID,
                                    ref bool Status)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Books_Authors 
                                    WHERE BAID = @BAID;";

            command.Parameters.AddWithValue("@BAID", ID);

            command.Connection = connection;

            bool IsFind = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    IsFind = true;
                    ID = (long)reader["BAID"];
                    AuthorID = (long)reader["AuthorID"];
                    BookID = (long)reader["BookID"];
                    Status = (bool)reader["Book_Author_Status"];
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


        public static long AddNew_BookAndAuthor(long AuthorID, long BookID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"INSERT INTO Books_Authors(AuthorID,BookID)
                                    VALUES(@AuthorID,@BookID);
                                    SELECT SCOPE_IDENTITY();";

            command.Parameters.AddWithValue("@AuthorID", AuthorID);
            command.Parameters.AddWithValue("@BookID", BookID);

            command.Connection = connection;

            object Result;
            long ID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();
                
                if (Result != null && long.TryParse(Result.ToString(), out long InsertedID))
                    ID = InsertedID;
            }
            catch (Exception)
            {
                ID = -1;
            }
            finally
            {
                connection.Close();
            }

            return ID;
        }

        public static long GetAuthorIDByName(string AuthorName)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = "SELECT AuthorID FROM Authors WHERE AuthorName = @AuthorName;";

            command.Parameters.AddWithValue("@AuthorName", AuthorName);

            command.Connection = connection;

            long AuthorID = -1;
            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while(reader.Read())
                {
                    AuthorID = (long)reader["AuthorID"];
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

            return AuthorID;
        }

        public static long GetBookIDByName(string BookName)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = "SELECT BookID FROM Books WHERE Title = @BookName;";

            command.Parameters.AddWithValue("@BookName", BookName);

            command.Connection = connection;

            long BookID = -1;
            connection.Open();

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                BookID = (long)reader["BookID"];
            }
            reader.Close();

            //long BookID = -1;
            //try
            //{
            //    connection.Open();

            //    SqlDataReader reader = command.ExecuteReader();

            //    while (reader.Read())
            //    {
            //        BookID = (long)reader["BookID"];
            //    }
            //    reader.Close();
            //}
            //catch (Exception)
            //{
            //}
            //finally
            //{
            //    connection.Close();
            //}

            return BookID;


        }

        public static bool IsExistsBookIDAndAuthorID(long AuthorID, long BookID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM Books_Authors 
                                    WHERE AuthorID = @AuthorID AND BookID = @BooKID;";

            command.Parameters.AddWithValue("@AuthorID", AuthorID);
            command.Parameters.AddWithValue("@BookID", BookID);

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

        public static DataTable GetAllBooks_Authors()
        {
            DataTable AllBooks_Authors = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = "SELECT * FROM MasterBooksAndAuthorsView;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    AllBooks_Authors.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return AllBooks_Authors;
        }
    }
}