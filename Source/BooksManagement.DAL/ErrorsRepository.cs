using System;
using System.Data.SqlClient;

namespace BooksManagement.DAL
{
    public class ErrorsRepository
    {
        public static long AddNewError(string TableName, string MessageError,
                                       DateTime ErrorDateTime, string StackTrace)
        {
            SqlConnection connection = new SqlConnection(ConnectionSettings.ConnectionString);

            SqlCommand command = new SqlCommand();

            command.CommandText = @"INSERT INTO Errors(TableName, MessageError, ErrorDateTime, StackTrace)
                                    VALUES(@TableName, @MessageError, @ErrorDateTime, @StackTrace);
                                    SELECT SCOPE_IDENTITY();";

            command.Parameters.AddWithValue("@TableName", TableName);
            command.Parameters.AddWithValue("@MessageError", MessageError);
            command.Parameters.AddWithValue("@ErrorDateTime", ErrorDateTime);

            if (StackTrace == "")
                command.Parameters.AddWithValue("@StackTrace", DBNull.Value);
            else
                command.Parameters.AddWithValue("@StackTrace", StackTrace);

            object Result;
            long ErrorID = -1;

            try
            {
                connection.Open();

                Result = command.ExecuteScalar();

                if (Result != null && long.TryParse(Result.ToString(), out long ID))
                    ErrorID = ID;
            }
            catch (Exception)
            {
            }
            finally
            {
                connection.Close();
            }
            return ErrorID;
        }
    }
}