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
    public class NewTransactionsVM : INotifyPropertyChanged
    {
        private ObservableCollection<TransactionDTO> _transactions = new();
        public ObservableCollection<TransactionDTO> Transactions
        {
            get => _transactions;
            set
            {
                if(value != null)
                {
                    _transactions = value;
                    OnPropertyChanged(nameof(Transactions));
                }
            }
        }

        private ObservableCollection<ExpenseRevenueCategoryDTO> _expenseCategories = new();

        public ObservableCollection<ExpenseRevenueCategoryDTO> ExpenseCategories
        {
            get => _expenseCategories;
            set
            {
                if(value != null)
                {
                    _expenseCategories = value;
                    OnPropertyChanged(nameof(ExpenseCategories));
                }
            }
        }

        private ObservableCollection<ExpenseRevenueCategoryDTO> _revenueCategories = new();

        public ObservableCollection<ExpenseRevenueCategoryDTO> RevenueCategories
        {
            get => _revenueCategories;
            set
            {
                if( value != null)
                {
                    _revenueCategories = value;
                    OnPropertyChanged(nameof(RevenueCategories));
                }
            }
        }

        private IAppServices _services;

        public NewTransactionsVM(IAppServices services)
        {
            _services = services;
            Transactions = new ObservableCollection<TransactionDTO>()
            {
                new TransactionDTO
                {
                    Date = DateOnly.FromDateTime(DateTime.Now),
                    IsExpense = true
                }
            };
            AddCommand = new TemplateCommand(_ => AddTransaction());
            SaveCommand = new TemplateCommand(w=> SaveTransaction(w as Window), _=>CanSaveTransaction());
            DeleteCommand = new TemplateCommand(t=> DeleteTransaction(t as TransactionDTO), t=> t is TransactionDTO);
            try
            {
                var categories = _services.ExpenseRevenueCategoryService.GetAll();
                ExpenseCategories = new ObservableCollection<ExpenseRevenueCategoryDTO>(categories.Where(c => c.IsExpense).ToList());
                RevenueCategories = new ObservableCollection<ExpenseRevenueCategoryDTO>(categories.Where(c => !c.IsExpense).ToList());
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
          
            
        }

        public ICommand AddCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand SaveCommand { get; set; }

        private void AddTransaction()
        {
            Transactions.Add(new TransactionDTO
            {
                Date = DateOnly.FromDateTime(DateTime.Now),
                IsExpense = true
            });
        }

        private void DeleteTransaction(TransactionDTO transaction)
        {
            Transactions.Remove(transaction);
        }

        private void SaveTransaction(Window currentWindow)
        {
            try
            {
                var result = _services.TransactionService.AddTransactions(Transactions);
                Transactions = result;
                currentWindow.Close();
            }
            catch(Exception ex){
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanSaveTransaction()
        {
            return !Transactions.Any(t => t.HasErrors);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
