using System;

namespace BooksManagement.Models
{
    public class LoginModel
    {
        public long LoginID { get; set; }
        public string UserName { get; set; }
        public DateTime LoginDateTime { get; set; }
        public DateTime? LogoutDateTime { get; set; }

        protected LoginModel()
        {
            LoginID = -1;
            UserName = "";
            LoginDateTime = DateTime.Now;
            LogoutDateTime = null;
        }

        protected LoginModel(long loginID, string userName, DateTime loginDateTime, DateTime? logoutDateTime)
        {
            LoginID = loginID;
            UserName = userName;
            LoginDateTime = loginDateTime;
            LogoutDateTime = logoutDateTime;
        }
    }
}