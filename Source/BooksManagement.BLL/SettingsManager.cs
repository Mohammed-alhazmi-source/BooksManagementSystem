using System;
using BooksManagement.Models;
using BooksManagement.DAL;
using System.Data;

namespace BooksManagement.BLL
{
    public class SettingsManager : SettingModel
    {
        enum enMode { Update = 1};
        enMode Mode;

        private SettingsManager(short SettingID, short DefaultDaysToBorrow, decimal DefaultPricePreDay)
            : base(SettingID, DefaultDaysToBorrow, DefaultPricePreDay)
        {
            Mode = enMode.Update;
        }

        public static SettingsManager Find(short SettingID)
        {
            short DefaultDaysToBorrow = 0;
            decimal DefaultPricePreDay = 0;

            if (SettingsRepository.Find(SettingID, ref DefaultDaysToBorrow, ref DefaultPricePreDay))
                return new SettingsManager(SettingID, DefaultDaysToBorrow, DefaultPricePreDay);

            return null;
        }

        public static DataTable GetAllSettings()
        {
            return SettingsRepository.GetAllSettings();
        }

        private bool _Update()
        {
            return SettingsRepository.Update(this.SettingID, this.DefaultDaysToBorrow, this.DefaultPricePreDay);
        }

        public static short GetDefaultDaysToBorrow()
        {
            return SettingsRepository.GetDefaultDaysToBorrow();
        }

        public static decimal GetDefaultPricePreDay()
        {
            return SettingsRepository.GetDefaultPricePreDay();
        }

        public bool Save()
        {
            switch(Mode)
            {
                case enMode.Update:
                    return _Update();
            }
            return false;
        }
    }
}