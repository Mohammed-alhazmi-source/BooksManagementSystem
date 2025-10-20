using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BooksManagement.DAL
{
    public class AuthorsRepository
    {
        public static bool FindByID(long AuthorID, ref string AuthorName, ref string Phone,
                                    ref string Email, ref bool AuthorStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"
                                    SELECT TOP 1 * FROM Authors
                                    WHERE AuthorID = @AuthorID;
                                   ";

            command.Parameters.AddWithValue("@AuthorID", AuthorID);

            command.Connection = connection;

            bool IsFind = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while(reader.Read())
                {
                    IsFind = true;
                    AuthorName = (string)reader["AuthorName"];

                    //Phone
                    if (reader.IsDBNull(2))
                        Phone = "";
                    else
                        Phone = (string)reader["Phone"];

                    // Email
                    if (reader.IsDBNull(3))
                        Email = "";
                    else
                        Email = (string)reader["Email"];

                    AuthorStatus = (bool)reader["AuthorStatus"];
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


        public static bool FindByName(ref long AuthorID, string AuthorName, ref string Phone,
                            ref string Email, ref bool AuthorStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"
                                    SELECT TOP 1 * FROM Authors
                                    WHERE AuthorName = @AuthorName;
                                   ";

            command.Parameters.AddWithValue("@AuthorName", AuthorName);

            command.Connection = connection;

            bool IsFind = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    IsFind = true;
                    AuthorID = (long)reader["AuthorID"];

                    //Phone
                    if (reader.IsDBNull(2))
                        Phone = "";
                    else
                        Phone = (string)reader["Phone"];

                    // Email
                    if (reader.IsDBNull(3))
                        Email = "";
                    else
                        Email = (string)reader["Eamil"];

                    AuthorStatus = (bool)reader["AuthorStatus"];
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

        public static long AddNewAuthor(string AuthorName, string Phone, string Email, bool AuthorStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"
                                     INSERT INTO Authors(AuthorName, Phone, Email, AuthorStatus)
                                     VALUES(@AuthorName, @Phone, @Email, @AuthorStatus);
                                     SELECT SCOPE_IDENTITY();
                                   ";

            command.Parameters.AddWithValue("@AuthorName", AuthorName);

            if (Phone == "")
                command.Parameters.AddWithValue("@Phone", DBNull.Value);
            else
                command.Parameters.AddWithValue("@Phone", Phone);

            if (Email == "")
                command.Parameters.AddWithValue("@Email", DBNull.Value);
            else
                command.Parameters.AddWithValue("@Email", Email);

            command.Parameters.AddWithValue("@AuthorStatus", AuthorStatus);

            command.Connection = connection;

            object Result;
            long AuthorID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();

                if (Result != null && long.TryParse(Result.ToString(), out long InsertedID))
                    AuthorID = InsertedID;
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

        public static bool Update(long AuthorID, string AuthorName, string Phone, string Email, bool AuthorStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Authors 
                                    SET AuthorName = @AuthorName, Phone = @Phone, Email = @Email,
                                    AuthorStatus = @AuthorStatus
                                    WHERE AuthorID = @AuthorID;
                                   ";

            command.Parameters.AddWithValue("@AuthorID", AuthorID);
            command.Parameters.AddWithValue("@AuthorName", AuthorName);
            command.Parameters.AddWithValue("@AuthorStatus", AuthorStatus);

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

        public static bool Delete(long AuthorID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Authors 
                                    SET AuthorStatus = @AuthorStatus 
                                    WHERE AuthorID = @AuthorID AND AuthorStatus = @Active;";

            command.Parameters.AddWithValue("@AuthorID", AuthorID);
            command.Parameters.AddWithValue("@AuthorStatus", false);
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

        public static bool ActiveAuthor(long AuthorID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Authors 
                                    SET AuthorStatus = @AuthorStatus 
                                    WHERE AuthorID = @AuthorID AND AuthorStatus = @InActive;";

            command.Parameters.AddWithValue("@AuthorID", AuthorID);
            command.Parameters.AddWithValue("@AuthorStatus", true);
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

        public static bool IsExistsAndActiveAuthor(long AuthorID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Authors 
                                    WHERE AuthorID = @AuthorID AND AuthorStatus = @AuthorStatus;
                                    ";

            command.Parameters.AddWithValue("@AuthorID", AuthorID);
            command.Parameters.AddWithValue("@AuthorStatus", 1);

            command.Connection = connection;

            bool IsExists_Active = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                IsExists_Active = reader.HasRows;
            }
            catch (Exception)
            {
                IsExists_Active = false;
            }
            finally
            {
                connection.Close();
            }
            return IsExists_Active;
        }

        public static bool IsExistsAndInActiveAuthor(long AuthorID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Authors 
                                    WHERE AuthorID = @AuthorID AND AuthorStatus = @AuthorStatus;
                                    ";

            command.Parameters.AddWithValue("@AuthorID", AuthorID);
            command.Parameters.AddWithValue("@AuthorStatus", 0);

            command.Connection = connection;

            bool IsExists_InActive = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                IsExists_InActive = reader.HasRows;
            }
            catch (Exception)
            {
                IsExists_InActive = false;
            }
            finally
            {
                connection.Close();
            }
            return IsExists_InActive;
        }

        public static long GetAuthorIDByName(string AuthorName)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1  AuthorID FROM Authors WHERE AuthorName = @AuthorName;";

            command.Parameters.AddWithValue("@AuthorName", AuthorName);

            command.Connection = connection;

            object Result;
            long AuthorID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();

                if (Result != null && long.TryParse(Result.ToString(), out long ID))
                    AuthorID = ID;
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

        public static List<string> GetAuthorsNames()
        {
            List<string> AuthorsNames = new List<string>();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT AuthorName FROM Authors;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    AuthorsNames.Add((string)reader["AuthorName"]);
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

            return AuthorsNames;
        }

        public static DataTable GetAllAuthors()
        {
            DataTable Authors = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterAuthorsView;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    Authors.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return Authors;
        }

        public static DataTable GetAllActiveAuthors()
        {
            DataTable ActiveAuthors = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM MasterAuthorsView;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                
                if (reader.HasRows)
                    ActiveAuthors.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return ActiveAuthors;
        }

        public static DataTable GetAllInActiveAuthors()
        {
            DataTable InActiveAuthors = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM Authors WHERE AuthorStatus = @AuthorStatus;";
            command.Parameters.AddWithValue("@AuthorStatus", false);
            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    InActiveAuthors.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return InActiveAuthors;
        }

        public static int GetAuthorsCount()
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT COUNT(*) AS AuthorsCount FROM Authors 
                                    WHERE AuthorStatus = @AuthorStatus";

            command.Parameters.AddWithValue("@AuthorStatus", true);

            command.Connection = connection;

            int AuthorsCount = 0;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                    AuthorsCount = (int)reader["AuthorsCount"];

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return AuthorsCount;
        }

        public static List<string> GetBooksNamesForAuthor(string AuthorName)
        {
            List<string> BooksNamesForAuthor = new List<string>();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"
                                    SELECT 
                                    	B.Title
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
                                    WHERE A.AuthorName = @AuthorName
                                    GROUP BY B.Title
                                    ";

            command.Parameters.AddWithValue("@AuthorName", AuthorName);

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    BooksNamesForAuthor.Add((string)reader["Title"]);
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
            return BooksNamesForAuthor;
        }

        public static DataTable GetAuthorsTheBooksMax()
        {
            DataTable authorsTheBooksMax = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = "SELECT * FROM MasterAuthorsTheBooksMax;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    authorsTheBooksMax.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return authorsTheBooksMax;
        }

        public static DataTable GetAuthorsTheBooksMin()
        {
            DataTable authorsTheBooksMin = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = "SELECT * FROM MasterAuthorsTheBooksMin;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    authorsTheBooksMin.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return authorsTheBooksMin;
        }
    }
}