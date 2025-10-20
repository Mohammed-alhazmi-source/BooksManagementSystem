using BooksManagement.DAL;
using BooksManagement.Models;
using System;
using System.Data;

namespace BooksManagement.BLL
{
    public class AccountsManager : AccountModel
    {
        public enum enMode {Add = 1, Update = 2};
        public enMode Mode;

        public AccountsManager() : base() => Mode = enMode.Add;

        private AccountsManager(long AccountID, string UserName, string Password, short Permission)
            : base(AccountID, UserName, Password, Permission) => Mode = enMode.Update;


        public static AccountsManager FindByID(long AccountID)
        {
            string UserName = "";
            string Password = "";
            short Permission = 0;

            if (AccountsRepository.FindByID(AccountID, ref UserName, ref Password, ref Permission))
                return new AccountsManager(AccountID, UserName, Password, Permission);

            return null;
        }

        public static AccountsManager FindByUserNameAndPassword(string UserName, string Password)
        {
            long AccountID = -1;
            short Permission = 0;

            if (AccountsRepository.FindByUserNameAndPassword(ref AccountID, UserName, Password, ref Permission))
                return new AccountsManager(AccountID, UserName, Password, Permission);

            return null;
        }

        private bool _AddNewAccount()
        {
            this.AccountID = AccountsRepository.AddNewAccount(this.UserName, this.Password, this.Permission);

            return (this.AccountID != -1);
        }

        private bool _Update()
        {
            return AccountsRepository.Update(this.AccountID, this.UserName, this.Password, this.Permission);
        }

        public static bool Delete(long AccountID)
        {
            return AccountsRepository.Delete(AccountID);
        }

        public static bool IsExists(long AccountID)
        {
            return AccountsRepository.IsExists(AccountID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:    return _AddNewAccount();
                case enMode.Update: return _Update();
            }

            return false;
        }

        public static DataTable GetAllAccounts()
        {
            return AccountsRepository.GetAllAccounts();
        }

        public static string EncryptPassword(string Password, char Key = '3')
        {
            string PasswordEncrypted = string.Empty;

            for (short Counter = 0; Counter < Password.Length; Counter++)
            {
                PasswordEncrypted += Convert.ToChar(Password[Counter] + Key);
            }

            return PasswordEncrypted;
        }

        public static string DecryptPassword(string Password, char Key = '3')
        {
            string PasswordDecrypted = string.Empty;

            for (short Counter = 0; Counter < Password.Length; Counter++)
            {
                PasswordDecrypted += Convert.ToChar(Password[Counter] - Key);
            }

            return PasswordDecrypted;
        }
    }
}