using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BooksManagement.DAL
{
    public class CategoriesRepository
    {
        public static bool FindByID(int CategoryID, ref string CategoryName, ref bool CategoryStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Categories 
                                    WHERE CategoryID = @CategoryID";

            command.Connection = connection;
            command.Parameters.AddWithValue("@CategoryID", CategoryID);

            bool IsFound = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    IsFound = true;

                    CategoryName = (string)reader["CategoryName"];
                    CategoryStatus = (bool)reader["CategoryStatus"];
                }
                reader.Close();
            }
            catch (Exception)
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }

        public static bool FindByName(ref int CategoryID, string CategoryName, bool CategoryStatus = true)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT * FROM Categories
                                    WHERE CategoryName = @CategoryName AND
                                          CategoryStatus = @CategoryStatus;";

            command.Connection = connection;
            command.Parameters.AddWithValue("@CategoryName", CategoryName);
            command.Parameters.AddWithValue("@CategoryStatus", CategoryStatus);

            bool IsFound = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    IsFound = true;
                    CategoryID = (int)reader["CategoryID"];
                    CategoryStatus = (bool)reader["CategoryStatus"];
                }
                reader.Close();
            }
            catch (Exception)
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }

        public static int AddNewCategory(string CategoryName)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"INSERT INTO Categories(CategoryName) VALUES(@CategoryName);
                                    SELECT SCOPE_IDENTITY();
                                   ";

            command.Connection = connection;
            command.Parameters.AddWithValue("@CategoryName", CategoryName);

            int CategoryID = -1;
            object Result;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();
                if(Result != null && int.TryParse(Result.ToString(), out int InsertedID))
                {
                    CategoryID = InsertedID;
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }

            return CategoryID;
        }

        public static bool Update(int CategoryID, string CategoryName, bool CategoryStatus)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Categories 
                                    SET CategoryName = @CategoryName,
                                    CategoryStatus = @CategoryStatus
                                    WHERE CategoryID = @CategoryID;";

            command.Parameters.AddWithValue("@CategoryID", CategoryID);
            command.Parameters.AddWithValue("@CategoryName", CategoryName);
            command.Parameters.AddWithValue("@CategoryStatus", CategoryStatus);

            int RowsAffected = 0;

            command.Connection = connection;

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

        public static bool Delete(int CategoryID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();
            
            command.CommandText = @"UPDATE Categories 
                                    SET CategoryStatus = @CategoryStatus
                                    WHERE CategoryID = @CategoryID;
                                   ";

            command.Connection = connection;
            command.Parameters.AddWithValue("@CategoryID", CategoryID);
            command.Parameters.AddWithValue("@CategoryStatus", false);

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

        public static bool ActiveCategory(long CategoryID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"UPDATE Categories 
                                    SET CategoryStatus = @CategoryStatus WHERE CategoryID = @CategoryID;";

            command.Parameters.AddWithValue("@CategoryID", CategoryID);
            command.Parameters.AddWithValue("@CategoryStatus", true);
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

        public static bool IsExistsAndActiveCategory(int CategoryID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Categories 
                                    WHERE CategoryID = @CategoryID AND CategoryStatus = @CategoryStatus;";

            command.Connection = connection;
            command.Parameters.AddWithValue("@CategoryID", CategoryID);
            command.Parameters.AddWithValue("@CategoryStatus", true);

            bool IsExists_Active = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                IsExists_Active = reader.HasRows;
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return IsExists_Active;
        }

        public static bool IsExistsAndInActiveCategory(int CategoryID)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT TOP 1 * FROM Categories 
                                    WHERE CategoryID = @CategoryID AND CategoryStatus = @CategoryStatus;";

            command.Connection = connection;
            command.Parameters.AddWithValue("@CategoryID", CategoryID);
            command.Parameters.AddWithValue("@CategoryStatus", false);

            bool IsExists_InActive = false;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                IsExists_InActive = reader.HasRows;
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return IsExists_InActive;
        }

        public static DataTable GetAllCategories()
        {
            DataTable Categories = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();
            command.CommandText = @" SELECT * FROM MasterCategoriesView;";

            command.Connection = connection;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    Categories.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return Categories;
        }

        public static DataTable GetAllActiveCategories()
        {
            DataTable dtActiveCategories = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();
            command.CommandText = @"
                                    SELECT 
                                    	CategoryID AS 'معرف الصنف',
                                    	CategoryName AS 'نوع الصنف' 
                                    	FROM
                                    Categories
                                    WHERE CategoryStatus = @CategoryStatus;";

            command.Connection = connection;
            command.Parameters.AddWithValue("@CategoryStatus", 1);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    dtActiveCategories.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return dtActiveCategories;
        }

        public static DataTable GetAllInActiveCategories()
        {
            DataTable dtInActiveCategories = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();
            command.CommandText = @"
                                    SELECT 
                                    	CategoryID AS 'معرف الصنف',
                                    	CategoryName AS 'نوع الصنف' 
                                    	FROM
                                    Categories
                                    WHERE CategoryStatus = @CategoryStatus;";

            command.Connection = connection;
            command.Parameters.AddWithValue("@CategoryStatus", 0);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    dtInActiveCategories.Load(reader);

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return dtInActiveCategories;
        }

        public static string[] GetDistinctCategoryStatus()
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT DISTINCT 
                                    	[الحالة] 
                                    FROM
                                    	MasterCategoriesView;";

            command.Connection = connection;

            HashSet<string> CategoryStatus = new HashSet<string>();

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    CategoryStatus.Add((string)reader["الحالة"]);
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

            return CategoryStatus.ToArray();
        }

        public static int GetCategoriesCount()
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT COUNT(*) AS CategoriesCount FROM Categories 
                                    WHERE CategoryStatus = @CategoryStatus";

            command.Parameters.AddWithValue("@CategoryStatus", true);

            command.Connection = connection;

            int CategoriesCount = 0;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                    CategoriesCount = (int)reader["CategoriesCount"];

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return CategoriesCount;
        }
    }
}