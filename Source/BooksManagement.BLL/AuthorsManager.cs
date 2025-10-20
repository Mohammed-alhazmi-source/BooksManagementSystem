using BooksManagement.Models;
using BooksManagement.DAL;
using System.Data;
using System.Collections.Generic;

namespace BooksManagement.BLL
{
    public class AuthorsManager : AuthorModel
    {
        enum enMode { Add = 1, Update = 2 };
        enMode Mode;

        public AuthorsManager() : base()
        {
            Mode = enMode.Add;
        }

        private AuthorsManager(long AuthorID, string AuthorName, string Phone, string Email,
                               bool AuthorStatus) : base(AuthorID, AuthorName, Phone, Email, AuthorStatus)
        {
            Mode = enMode.Update;
        }

        public static AuthorsManager FindByID(long AuthorID)
        {
            string AuthorName = string.Empty;
            string Phone = string.Empty;
            string Email = string.Empty;
            bool AuthorStatus = false;

            bool IsFind = AuthorsRepository.FindByID(AuthorID, ref AuthorName, ref Phone, ref Email, ref AuthorStatus);

            if (IsFind)
                return new AuthorsManager(AuthorID, AuthorName, Phone, Email, AuthorStatus);

            return null;
        }

        public static AuthorsManager FindByName(string AuthorName)
        {
            long AuthorID = -1;
            string Phone = string.Empty;
            string Email = string.Empty;
            bool AuthorStatus = false;

            bool IsFind = AuthorsRepository.FindByName(ref AuthorID, AuthorName, ref Phone, ref Email, ref AuthorStatus);

            if (IsFind)
                return new AuthorsManager(AuthorID, AuthorName, Phone, Email, AuthorStatus);

            return null;
        }

        private bool _IsPhoneOrEmail_NotNull()
        {
            if (this.Phone != "" && this.Email == "")
                return true;

            else if (this.Phone == "" && this.Email != "")
                return true;

            else if (this.Phone != "" && this.Email != "")
                return true;

            return false;
        }

        private bool _AddNewAuthor()
        {
            if (_IsPhoneOrEmail_NotNull())
            {

                this.AuthorID =
                    AuthorsRepository.AddNewAuthor(this.AuthorName, this.Phone, this.Email,
                                                   this.AuthorStatus);
            }

            return (this.AuthorID != -1);
        }

        private bool _Update()
        {
            if (_IsPhoneOrEmail_NotNull())
            {
                if (AuthorsRepository.Update(this.AuthorID, this.AuthorName, this.Phone, this.Email,
                                                this.AuthorStatus))
                    return true;
            }

            return false;
        }

        public static bool Delete(long AuthorID)
        {
            return AuthorsRepository.Delete(AuthorID);
        }

        public static bool ActiveAuthor(long AuthorID)
        {
            return AuthorsRepository.ActiveAuthor(AuthorID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add: return _AddNewAuthor();
                case enMode.Update: return _Update();
            }

            return false;
        }

        public static bool IsExistsAndActiveAuthor(long AuthorID)
        {
            return AuthorsRepository.IsExistsAndActiveAuthor(AuthorID);
        }

        public static bool IsExistsAndInActiveAuthor(long AuthorID)
        {
            return AuthorsRepository.IsExistsAndInActiveAuthor(AuthorID);
        }

        public static long GetAuthorIDByName(string AuthorName)
        {
            return AuthorsRepository.GetAuthorIDByName(AuthorName);
        }
        public static List<string> GetAuthorsNames()
        {
            return AuthorsRepository.GetAuthorsNames();
        }

        public static DataTable GetAllAuthors()
        {
            return AuthorsRepository.GetAllAuthors();
        }

        public static DataTable GetAllActiveAuthors()
        {
            return AuthorsRepository.GetAllActiveAuthors();
        }

        public static DataTable GetAllInActiveAuthors()
        {
            return AuthorsRepository.GetAllInActiveAuthors();
        }

        public static int GetAuthorsCount()
        {
            return AuthorsRepository.GetAuthorsCount();
        }

        public static List<string> GetBooksNamesForAuthor(string AuthorName)
        {
            return AuthorsRepository.GetBooksNamesForAuthor(AuthorName);
        }

        public static DataTable GetAuthorsTheBooksMax()
        {
            return AuthorsRepository.GetAuthorsTheBooksMax();
        }

        public static DataTable GetAuthorsTheBooksMin()
        {
            return AuthorsRepository.GetAuthorsTheBooksMin();
        }
    }
}