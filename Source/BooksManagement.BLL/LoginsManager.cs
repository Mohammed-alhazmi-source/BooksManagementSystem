using BooksManagement.DAL;
using BooksManagement.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BooksManagement.BLL
{
    public class LoginsManager : LoginModel
    {
        public enum enMode { Add = 1, Update = 2 };
        public enMode Mode;

        public LoginsManager() : base() => Mode = enMode.Add;

        public LoginsManager(long LoginID, string UserName, DateTime LoginDateTime, DateTime? LogoutDateTime)
            : base(LoginID, UserName, LoginDateTime, LogoutDateTime) => Mode = enMode.Update;

        public static LoginsManager FindByID(long LoginID)
        {
            string UserName = "";
            DateTime LoginDateTime = DateTime.Now;
            DateTime? LogoutDateTime = null;

            if (LoginsRepository.FindByID(LoginID, ref UserName, ref LoginDateTime, ref LogoutDateTime))
                return new LoginsManager(LoginID, UserName, LoginDateTime, LogoutDateTime);

            return null;
        }

        private bool _AddNewLogin()
        {
            this.LoginID = LoginsRepository.AddNewLogin(this.UserName, this.LoginDateTime);

            return (this.LoginID != -1);
        }

        private bool _Update()
        {
            return LoginsRepository.Update(this.LoginID, this.LogoutDateTime);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:    return _AddNewLogin();
                case enMode.Update: return _Update();
            }
            return false;
        }

        public static DataTable GetAllLogins()
        {
            return LoginsRepository.GetAllLogins();
        }
    }
}