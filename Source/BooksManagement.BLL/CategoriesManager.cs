using BooksManagement.Models;
using BooksManagement.DAL;
using System;
using System.Data;

namespace BooksManagement.BLL
{
    public class CategoriesManager : CategoryModel
    {
        enum enMode { Add = 1, Update = 2};
        enMode Mode;

        public CategoriesManager():base()
        {
            Mode = enMode.Add;
        }

        protected CategoriesManager(int CategoryID, string CategoryName,bool CategoryStatus) 
            : base(CategoryID, CategoryName,CategoryStatus) 
        {
            Mode = enMode.Update;
        }

        public static CategoriesManager FindByID(int CategoryID)
        {
            string CategoryName = string.Empty;
            bool CategoryStatus = false;

            if (CategoriesRepository.FindByID(CategoryID, ref CategoryName, ref CategoryStatus))
                return new CategoriesManager(CategoryID, CategoryName, CategoryStatus);

            return null;
        }

        public static CategoriesManager FindByName(string CategoryName)
        {
            int CategoryID = -1;
            bool CategoryStatus = false;

            if (CategoriesRepository.FindByName(ref CategoryID, CategoryName))
                return new CategoriesManager(CategoryID, CategoryName, CategoryStatus);

            return null;
        }

        private bool _AddNewCategory()
        {
            this.CategoryID = CategoriesRepository.AddNewCategory(this.CategoryName);
            return (this.CategoryID != -1);
        }

        private bool _Update()
        {
            return CategoriesRepository.Update(this.CategoryID, this.CategoryName,this.CategoryStatus);
        }

        public static bool Delete(int CategoryID)
        {
            return CategoriesRepository.Delete(CategoryID);
        }

        public static bool ActiveCategory(int CategoryID)
        {
            return CategoriesRepository.ActiveCategory(CategoryID);
        }

        public static bool IsExistsAndActiveCategory(int CategoryID)
        {
            return (CategoriesRepository.IsExistsAndActiveCategory(CategoryID));
        }

        public static bool IsExistsAndInActiveCategory(int CategoryID)
        {
            return (CategoriesRepository.IsExistsAndInActiveCategory(CategoryID));
        }

        public static DataTable GetAllCategories()
        {
            return CategoriesRepository.GetAllCategories();
        }

        public static DataTable GetAllActiveCategories()
        {
            return CategoriesRepository.GetAllActiveCategories();           
        }

        public static DataTable GetAllInActiveCategories()
        {
            return CategoriesRepository.GetAllInActiveCategories();
        }

        public static string[] GetDistinctCategoryStatus()
        {
            return CategoriesRepository.GetDistinctCategoryStatus();
        }

        public static int GetCategoriesCount()
        {
            return CategoriesRepository.GetCategoriesCount();
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.Add:
                    return _AddNewCategory();
                case enMode.Update:
                    return _Update();
            }

            return false;
        }
    }
}