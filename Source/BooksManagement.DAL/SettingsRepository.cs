using System;
using System.Data;
using System.Data.SqlClient;

namespace BooksManagement.DAL
{
    public class SettingsRepository
    {
        public static bool Find(short SettingID,ref short DefaultDaysToBorrow, ref decimal DefaultPricePreDay)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();
            command.CommandText = "SELECT TOP 1 * FROM Settings WHERE SettingID = @SettingID;";
            command.Connection = connection;
            command.Parameters.AddWithValue("@SettingID", SettingID);

            bool IsFound = false;
            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while(reader.Read())
                {
                    IsFound = true;

                    if (reader["DefaultDaysToBorrow"] is null)
                        DefaultDaysToBorrow = -1;
                    else
                        DefaultDaysToBorrow = (short)reader["DefaultDaysToBorrow"];

                    if (reader["DefaultPricePreDay"] is null)
                        DefaultPricePreDay = -1m;
                    else
                        DefaultPricePreDay = (decimal)reader["DefaultPricePreDay"];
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

        public static bool Update(short SettingID, short DefaultDaysToBorrow, decimal DefaultPricePreDay)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();
          
            command.CommandText = @"
                                    UPDATE Settings
                                    SET DefaultDaysToBorrow = @DefaultDaysToBorrow,
                                    DefaultPricePreDay = @DefaultPricePreDay
                                    WHERE SettingID = @SettingID;";

            command.Connection = connection;
            command.Parameters.AddWithValue("@SettingID", SettingID);
            command.Parameters.AddWithValue("@DefaultDaysToBorrow", DefaultDaysToBorrow);
            command.Parameters.AddWithValue("@DefaultPricePreDay", DefaultPricePreDay);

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

        public static short GetDefaultDaysToBorrow()
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT DefaultDaysToBorrow FROM Settings;";

            command.Connection = connection;

            short DaysToBorrow = 0;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                    DaysToBorrow = (short)reader["DefaultDaysToBorrow"];

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return DaysToBorrow;
        }

        public static decimal GetDefaultPricePreDay()
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"SELECT DefaultPricePreDay FROM Settings;";

            command.Connection = connection;
            
            decimal PricePreDay = 0;

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                    PricePreDay = (decimal)reader["DefaultPricePreDay"];

                reader.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return PricePreDay;
        }

        public static DataTable GetAllSettings()
        {
            DataTable dtSettings = new DataTable();

            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = "SELECT * FROM Settings;";
            command.Connection = connection;

            try
            {
                connection.Open();
                
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                    dtSettings.Load(reader);
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }

            return dtSettings;
        }
    }
}