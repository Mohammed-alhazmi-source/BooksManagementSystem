namespace BooksManagement.Models
{
    public abstract class SettingModel
    {
        public short SettingID { get; set; }
        public short DefaultDaysToBorrow { get; set; }
        public decimal DefaultPricePreDay { get; set; }

        protected SettingModel(short SettingID, short DefaultDaysToBorrow, decimal DefaultPricePreDay)
        {
            this.SettingID = SettingID;
            this.DefaultDaysToBorrow = DefaultDaysToBorrow;
            this.DefaultPricePreDay = DefaultPricePreDay;
        }
    }
}