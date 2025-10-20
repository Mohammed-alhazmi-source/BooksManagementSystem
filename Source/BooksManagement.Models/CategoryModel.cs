namespace BooksManagement.Models
{
    public abstract class CategoryModel
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public bool CategoryStatus { get; set; }

        public CategoryModel()
        {
            CategoryID = -1;
            CategoryName = string.Empty;
            CategoryStatus = true;
        }

        protected CategoryModel(int categoryID, string categoryName, bool categoryStatus)
        {
            CategoryID = categoryID;
            CategoryName = categoryName;
            CategoryStatus = categoryStatus;
        }
    }
}