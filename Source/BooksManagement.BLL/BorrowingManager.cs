using BooksManagement.Models;
using BooksManagement.DAL;
using System;
using System.Data;
using System.Collections.Generic;

namespace BooksManagement.BLL
{
    public class BorrowingManager : BorrowModel
    {
        enum enMode { Add = 1 , Update = 2 };
        enMode Mode;

        public BorrowingManager() : base() => Mode = enMode.Add;

        private BorrowingManager
            (
                long BorrowID, long BookCopyID, long UserID,
                DateTime BorrowingDate, DateTime DueDate,
                DateTime? ActualReturnDate, bool BorrowStatus
            ) :
            base
            (
                BorrowID, BookCopyID, UserID, BorrowingDate, DueDate, ActualReturnDate, BorrowStatus
            )

        {
            Mode = enMode.Update;
        }

        public static BorrowingManager FindByID(long BorrowID)
        {
            long BookCopyID = -1;
            long UserID = -1;
            DateTime BorrowingDate = DateTime.Now;
            DateTime DueDate = DateTime.Now;
            DateTime? ActualReturnDate = null;
            bool BorrowStatus = false;


            bool IsFind = BorrowingRepository.FindByID(BorrowID, ref BookCopyID, ref UserID,
                                                       ref BorrowingDate, ref DueDate,
                                                       ref ActualReturnDate, ref BorrowStatus);

            if(IsFind)
            {
                return new BorrowingManager(BorrowID, BookCopyID, UserID, BorrowingDate, DueDate,
                                            ActualReturnDate, BorrowStatus);
            }

            return null;
        }

        private bool _AddNewBorrow()
        {
            this.DueDate = this.BorrowingDate.AddDays(SettingsManager.GetDefaultDaysToBorrow());

            this.BorrowID = BorrowingRepository.AddNewBorrow
                (
                   this.BookCopyID, this.UserID, this.BorrowingDate, this.DueDate
                );

            return (this.BorrowID != -1);
        }

        private bool _Update()
        {
            if (this.ActualReturnDate < this.DueDate || this.ActualReturnDate == null)
                this.ActualReturnDate = null;

            return BorrowingRepository.Update(this.BorrowID, this.ActualReturnDate, this.BorrowStatus);
        }

        public static bool Delete(long BorrowID)
        {
            return BorrowingRepository.Delete(BorrowID);
        }

        public static bool ActiveBorrow(long BorrowID)
        {
            return BorrowingRepository.ActiveBorrow(BorrowID);
        }       

        public static bool IsExists(long BorrowID)
        {
            return BorrowingRepository.IsExists(BorrowID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add: return _AddNewBorrow();
                case enMode.Update: return _Update();
            }
            return false;
        }

        public static DataTable GetAllBorrowing()
        {
            return BorrowingRepository.GetAllBorrowing();
        }

        public static DataTable GetAllInActiveBorrowing()
        {
            return BorrowingRepository.GetAllInActiveBorrowing();
        }

        public static long GetBorrowIDForUser(long UserID)
        {
            return BorrowingRepository.GetBorrowIDForUser(UserID);
        }

        public static long GetBorrowIDForUser(long UserID, long BookID, long BookCopyID)
        {
            return BorrowingRepository.GetBorrowIDForUser(UserID, BookID, BookCopyID);
        }

        public static List<long> GetAllBookCopiesBorrowedForUser(long UserID, long BookID)
        {
            return BorrowingRepository.GetAllBookCopiesBorrowedForUser(UserID, BookID);
        }

        public static bool IsExistsAndActive(long BookCopyID)
        {
            return BorrowingRepository.IsExistsAndActive(BookCopyID);
        }
    }
}