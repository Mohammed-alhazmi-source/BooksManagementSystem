using System;

namespace BooksManagement.Models
{
    public abstract class ErrorModel
    {     
        public long ErrorID { get; set; }
        public string TableName { get; set; }
        public string MessageError { get; set; }
        public DateTime ErrorDateTime { get; set; }
        public string StackTrace { get; set; }

        protected ErrorModel()
        {
            ErrorID = -1;
            TableName = "";
            MessageError = "";
            ErrorDateTime = DateTime.Now;
            StackTrace = "";
        }

        //protected ErrorModel(long errorID, string tableName, string messageError, 
        //                     DateTime errorDateTime, string stackTrace)
        //{
        //    ErrorID = errorID;
        //    TableName = tableName;
        //    MessageError = messageError;
        //    ErrorDateTime = errorDateTime;
        //    StackTrace = stackTrace;
        //}
    }
}