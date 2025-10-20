using BooksManagement.DAL;
using BooksManagement.Models;
using System;
using System.Data;

namespace BooksManagement.BLL
{
    public class ReservationsManager : ReservationModel
    {
        enum enMode { Add = 1, Update = 2 };
        enMode Mode;

        public ReservationsManager() : base() => Mode = enMode.Add;

        private ReservationsManager(
                                        long PK_ReservationID, long FK_UserID, long FK_BookCopyID, 
                                        DateTime ReservationDate, 
                                        bool ReservationStatus, bool RecordStatus
                                    
                                   ) : base
                                            (
                                              PK_ReservationID, FK_UserID, FK_BookCopyID, 
                                              ReservationDate, ReservationStatus, RecordStatus
                                            )
        {
            Mode = enMode.Update;
        }

        public static ReservationsManager FindByID(long ReservationID)
        {
            long FK_UserID = -1;
            long FK_BookCopyID = -1;
            DateTime ReservationDate = DateTime.Now;
            bool ReservationStatus = false;
            bool RecordStatus = false;


            bool IsFind = ReservationsRepository.FindByID
                                                         (
                                                            ReservationID, ref FK_UserID,
                                                            ref FK_BookCopyID,
                                                            ref ReservationDate, ref ReservationStatus,
                                                            ref RecordStatus
                                                         );

            if (IsFind)
            {
                return new ReservationsManager
                                              (
                                                ReservationID, FK_UserID, FK_BookCopyID,
                                                ReservationDate, ReservationStatus, RecordStatus
                                              );
            }

            return null;
        }

        private bool _AddNewReservation()
        {
            this.PK_ReservationID =
                ReservationsRepository.AddNewReservation(
                                                          this.FK_UserID, this.FK_BookCopyID,
                                                          this.ReservationDate, this.ReservationStatus,
                                                          this.RecordStatus
                                                        );

            return (this.PK_ReservationID != -1);
        }

        private bool _Update()
        {
            return ReservationsRepository.Update(this.PK_ReservationID, this.ReservationStatus, this.RecordStatus);
        }

        public static bool Delete(long  ReservationID)
        {
            return ReservationsRepository.Delete(ReservationID);
        }

        public static bool ActiveReservation(long ReservationID)
        {
            return ReservationsRepository.ActiveReservation(ReservationID);
        }

        public static bool IsExists(long ReservationID)
        {
            return ReservationsRepository.IsExists(ReservationID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add: return _AddNewReservation();
                case enMode.Update: return _Update();
            }
            return false;
        }

        public static DataTable GetAllReservations()
        {
            return ReservationsRepository.GetAllReservations();
        }

        public static DataTable GetAllInActiveReservations()
        {
            return ReservationsRepository.GetAllInActiveReservations();
        }
    }
}