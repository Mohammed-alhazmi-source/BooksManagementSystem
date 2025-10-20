namespace BooksManagement.Models
{
    public abstract class FineModel
    {
        public long FineID { get; set; }
        public long UserID { get; set; }
        public long BorrowID { get; set; }
        public decimal FineAmount { get; set; }
        public bool FineStatus { get; set; }

        protected FineModel()
        {
            FineID = -1;
            UserID = -1;
            BorrowID = -1;
            FineAmount = 0m;
            FineStatus = true;
        }

        protected FineModel(long fineID, long userID, long borrowID, decimal fineAmount, bool fineStatus)
        {
            FineID = fineID;
            UserID = userID;
            BorrowID = borrowID;
            FineAmount = fineAmount;
            FineStatus = fineStatus;
        }
    }
}