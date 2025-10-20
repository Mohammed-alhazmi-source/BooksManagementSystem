using BooksManagement.Models;
using BooksManagement.DAL;
using System.Data;

namespace BooksManagement.BLL
{
    public class FinesManager : FineModel
    {
        enum enMode { Add = 1, Update = 2}
        enMode Mode;

        public FinesManager() : base() => Mode = enMode.Add;

        private FinesManager(long FineID, long UserID, long BorrowID, decimal FineAmount, bool FineStatus)
            : base(FineID, UserID, BorrowID, FineAmount, FineStatus) => Mode = enMode.Update;

        public static FinesManager FindByID(long FineID)
        {
            long UserID = -1;
            long BorrowID = -1;
            decimal FineAmount = 0m;
            bool FineStatus = false;

            if (FinesRepository.FindByID(FineID, ref UserID, ref BorrowID, ref FineAmount, ref FineStatus))
                return new FinesManager(FineID, UserID, BorrowID, FineAmount, FineStatus);

            return null;
        }

        private bool _AddNewFine()
        {
            this.FineID = FinesRepository.AddNewFine(this.UserID, this.BorrowID, this.FineAmount);

            return (this.FineID != -1);
        }

        private bool _Update()
        {
            return FinesRepository.Update(this.FineID, this.FineAmount, this.FineStatus);
        }

        public static bool Delete(long FineID)
        {
            return FinesRepository.Delete(FineID);
        }

        public static bool ActiveFine(long FineID)
        {
            return FinesRepository.ActiveFine(FineID);
        }

        public static bool IsExists(long FineID)
        {
            return FinesRepository.IsExists(FineID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add: return _AddNewFine();
                case enMode.Update: return _Update();
            }
            return false;
        }

        public static DataTable GetAllFines()
        {
            return FinesRepository.GetAllFines();
        }

        public static DataTable GetAllInActiveFines()
        {
            return FinesRepository.GetAllInActiveFines();
        }
    }
}