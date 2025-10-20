using System;

namespace BooksManagement.Models
{
    public abstract class ReservationModel
    {
        public long PK_ReservationID { get; set; }
        public long FK_UserID { get; set; }
        public long FK_BookCopyID { get; set; }
        public DateTime ReservationDate { get; set; }
        public bool ReservationStatus { get; set; }
        public bool RecordStatus { get; set; }

        protected ReservationModel()
        {
            PK_ReservationID = -1;
            FK_UserID = -1;
            FK_BookCopyID = -1;
            ReservationDate = DateTime.Now;
            ReservationStatus = false;
            RecordStatus = true;
        }

        protected ReservationModel(long pK_ReservationID, long fK_UserID_Name, long fK_BookCopyID,
                                   DateTime reservationDate, bool reservationStatus,
                                   bool recordStatus)
        {
            PK_ReservationID = pK_ReservationID;
            FK_UserID = fK_UserID_Name;
            FK_BookCopyID = fK_BookCopyID;            
            ReservationDate = reservationDate;
            ReservationStatus = reservationStatus;
            RecordStatus = recordStatus;
        }

    }
}