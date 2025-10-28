using MyFinances.DTO;
using MyFinances.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MyFinances.ViewModels
{
    public class CategoryVM : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private ObservableCollection<ExpenseRevenueCategoryDTO> _categories = new ObservableCollection<ExpenseRevenueCategoryDTO>();

        public ObservableCollection<ExpenseRevenueCategoryDTO> Categories
        {
            get => _categories;
            set  
            {
                if(value != null)
                {
                    _categories = value;
                    OnPropertyChanged(nameof(Categories));
                }
            }
        }
        private bool _showExpenses = true;
        public bool ShowExpenses
        {
            get => _showExpenses;
            set
            {
                _showExpenses = value;
                OnPropertyChanged(nameof(ShowExpenses));
                FilterCategories(value);
            }
        }
        private List<ExpenseRevenueCategoryDTO> _dbList = new List<ExpenseRevenueCategoryDTO>();

        private IAppServices _services;

        public CategoryVM(IAppServices services)
        {
            _services = services;
            LoadCategories();
            AddCommand = new TemplateCommand(_ => AddCategory());
            DeleteCommand = new TemplateCommand( c=> DeleteCategory( c as ExpenseRevenueCategoryDTO), c=> c is ExpenseRevenueCategoryDTO);
            SaveCommand = new TemplateCommand( c=> SaveCategory(c as ExpenseRevenueCategoryDTO),
                c =>  CanSaveCategory(c as ExpenseRevenueCategoryDTO));
        }

        private void LoadCategories()
        {
            try
            {
                _dbList = _services.ExpenseRevenueCategoryService.GetAll();
                FilterCategories(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilterCategories(bool value)
        {
            if(_dbList.Count > 0)
            {
                Categories = new ObservableCollection<ExpenseRevenueCategoryDTO>(_dbList.Where(c => c.IsExpense == value).ToList());
            }
            
        }

        public ICommand SaveCommand { get; set; }
        public ICommand AddCommand { get; set; }
        public ICommand DeleteCommand { get; set; }

        private void AddCategory()
        {
            Categories.Add(new ExpenseRevenueCategoryDTO()
            {
                IsExpense = ShowExpenses
            }
            );
        }

        private void SaveCategory(ExpenseRevenueCategoryDTO category)
        {
            try
            {
                ExpenseRevenueCategoryDTO result;
                if(category.Id == null)
                {
                    result = _services.ExpenseRevenueCategoryService.AddCategory(category);
                    
                }
                else
                {
                    result = _services.ExpenseRevenueCategoryService.UpdateCategory(category);
                }
                _dbList.Remove(category);
                _dbList.Add(result);
                FilterCategories(ShowExpenses);
            }catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "" + ex.InnerException?.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public bool CanSaveCategory(ExpenseRevenueCategoryDTO category)
        {
            return !category.HasErrors;
        }

        private void DeleteCategory(ExpenseRevenueCategoryDTO category)
        {
            try
            {
                if(category.Id != null)
                {
                    _services.ExpenseRevenueCategoryService.DeleteCategory((int)category.Id);
                }
                _dbList.Remove(category);
                Categories.Remove(category);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
