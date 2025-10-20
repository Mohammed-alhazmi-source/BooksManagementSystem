using BooksManagement.Models;
using BooksManagement.DAL;
using System.Data;
using System.Collections.Generic;


namespace BooksManagement.BLL
{
    public class UsersManager : UserModel
    {
        enum enMode { Add = 1, Update = 2 };
        enMode Mode;

        public UsersManager() : base() => Mode = enMode.Add;

        private UsersManager(long UserID, string UserName, string Phone, string Email, bool UserStatus)
            : base(UserID, UserName, Phone, Email, UserStatus) => Mode = enMode.Update;

        public static UsersManager FindByID(long UserID)
        {
            string UserName = "";
            string Phone = "";
            string Email = "";
            bool UserStatus = false;

            if (UsersRepository.FindByID(UserID, ref UserName, ref Phone, ref Email, ref UserStatus))
                return new UsersManager(UserID, UserName, Phone, Email, UserStatus);

            return null;
        }

        public static UsersManager FindByName(string UserName)
        {
            long UserID = -1;
            string Phone = "";
            string Email = "";
            bool UserStatus = false;

            if (UsersRepository.FindByName(ref UserID, UserName, ref Phone, ref Email, ref UserStatus))
                return new UsersManager(UserID, UserName, Phone, Email, UserStatus);

            return null;
        }


        private bool _AddNewUser()
        {
            this.UserID = UsersRepository.AddNewUser(UserName, Phone, Email, UserStatus);

            return (this.UserID != -1);
        }

        private bool _Update()
        {
            return UsersRepository.Update(this.UserID, this.UserName, this.Phone, this.Email, this.UserStatus);
        }

        public static bool Delete(long UserID)
        {
            return UsersRepository.Delete(UserID);
        }

        public static bool ActiveUser(long UserID)
        {
            return UsersRepository.ActiveUser(UserID);
        }

        public static bool IsExists(long UserID)
        {
            return UsersRepository.IsExists(UserID);
        }

        public static bool IsActiveAndExists(long UserID)
        {
            return UsersRepository.IsActiveAndExists(UserID);
        }

        public static DataTable GetAllUsers()
        {
            return UsersRepository.GetAllUsers();
        }
        
        public static DataTable GetAllActiveUsers()
        {
            return UsersRepository.GetAllActiveUsers();
        }

        public static DataTable GetAllInActiveUsers()
        {
            return UsersRepository.GetAllInActiveUsers();
        }

        public static List<string> GetUsersNames()
        {
            return UsersRepository.GetUsersNames();
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add: return _AddNewUser();                    
                case enMode.Update: return _Update();
            }

            return false;
        }

        public static long GetUserIDByUserName(string UserName)
        {
            return UsersRepository.GetUserIDByUserName(UserName);
        }

        public static int GetUsersCount()
        {
            return UsersRepository.GetUsersCount();
        }
    }
}