using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.DependencyInjection;
using MyFinances.DTO;
using MyFinances.Services;
using MyFinances.Views;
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
    public class TransactionVM : INotifyPropertyChanged
    {
        private IServiceProvider _serviceProvider;
        private IAppServices _services;
        public ICommand SearchCommand { get; set; }
       public ICommand ToggleCategoryDetailsCommand { get; set; }
     //   public ICommand GetAggregateCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand UpdateCommand { get; set; }

        public ICommand ShowNewTransactionsCommand { get; set; }
        public ICommand ShowReconciliationsCommand { get; set; }
        public ICommand ShowBudgetsCommand { get; set; }
        public ICommand ShowAccountsCommand {  get; set; }
        public ICommand ShowCategoriesCommand { get; set; }

        private ObservableCollection<AggregateSum> _expenseAggregates = new();
        public ObservableCollection<AggregateSum> ExpenseAggregates
        {
            get { return _expenseAggregates; }
            set
            {
                if(value is not null)
                {
                    _expenseAggregates = value;
                    OnPropertyChanged(nameof(ExpenseAggregates));
                }
            }
        }

        private ObservableCollection<AggregateSum> _revenueAggregates = new();
        public ObservableCollection<AggregateSum> RevenueAggregates
        {
            get { return _revenueAggregates; }
            set
            {
                if (value is not null)
                {
                    _revenueAggregates = value;
                    OnPropertyChanged(nameof(RevenueAggregates));
                }
            }
        }

        private ObservableCollection<TransactionDTO> _transactions = new();

        public ObservableCollection<TransactionDTO> Transactions
        {
            get { return _transactions; }
            set
            {
                if( value is not null)
                {
                    _transactions = value;
                    OnPropertyChanged(nameof(Transactions));
                }
            }
        }

        private DateOnly _startDate = DateOnly.FromDateTime(DateTime.Now.AddMonths(-1));

        public DateOnly StartDate
        {
            get { return _startDate; }
            set
            {
                if( _startDate != value )
                {
                    _startDate = value;
                    OnPropertyChanged(nameof(StartDate));
                }
            }
        }

        private DateOnly _endDate = DateOnly.FromDateTime(DateTime.Now);

        public DateOnly EndDate
        {
            get { return _endDate; }
            set
            {
                if(_endDate != value)
                {
                    _endDate = value;
                    OnPropertyChanged(nameof(EndDate));
                }
            }
        }

        public TransactionVM(IAppServices services, IServiceProvider serviceProvider)
        {
            _services = services;
            _serviceProvider = serviceProvider;
            SearchCommand = new TemplateCommand(_=> Search());
            ToggleCategoryDetailsCommand = new TemplateCommand(a => ToggleCategoryDeltails(a as AggregateSum), 
                a => a is  AggregateSum aggregate && aggregate.CategoryId >=0 );
        //    GetAggregateCommand = new TemplateCommand(_ => SearchAggregations());
            DeleteCommand = new TemplateCommand(t => DeleteTransaction(t as TransactionDTO), t => t is TransactionDTO);
            UpdateCommand = new TemplateCommand(t => UpdateTransaction(t as TransactionDTO), t => CanUpdateTransaction(t as TransactionDTO));
            ShowAccountsCommand = new TemplateCommand(_ => ShowAccounts());
            ShowBudgetsCommand = new TemplateCommand(_ => ShowBudgets());
            ShowCategoriesCommand = new TemplateCommand(_ => ShowCategories());
            ShowNewTransactionsCommand = new TemplateCommand(_ => ShowNewTransaction());
            ShowReconciliationsCommand = new TemplateCommand(_=>  ShowReconciliations());
            try
            {
                var categories = _services.ExpenseRevenueCategoryService.GetAll();
                ExpenseCategories = new ObservableCollection<ExpenseRevenueCategoryDTO>(categories.Where(c => c.IsExpense).ToList());
                RevenueCategories = new ObservableCollection<ExpenseRevenueCategoryDTO>(categories.Where(c => !c.IsExpense).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private ObservableCollection<NameToBooleanDTO> _showOptions = new()
        {
            new NameToBooleanDTO{ Name = "Ανά κατηγορία", Value = true },
            new NameToBooleanDTO{ Name = "Αναλυτικά", Value = false }
        };

        public ObservableCollection<NameToBooleanDTO> ShowOptions
        {
            get => _showOptions;
            set
            {
                if(value?.Count() > 0)
                {
                    _showOptions = value;
                    OnPropertyChanged(nameof(ShowOptions));
                }
            }
        }

        private bool _searchAggregate = true;

        public bool SearchAggregate
        {
            get { return _searchAggregate; }
            set
            {
                if( _searchAggregate != value )
                {
                    _searchAggregate = value;
                    OnPropertyChanged(nameof(SearchAggregate));
                }
            }
        }

        private bool _hasAggregateResults = false;
        public bool HasAggregateResults
        {
            get => _hasAggregateResults;
            set
            {
                if( _hasAggregateResults != value )
                {
                    _hasAggregateResults = value;
                    OnPropertyChanged(nameof(HasAggregateResults));
                }
            }
        }

        private bool _hasDetailedResults = false;
        public bool HasDetailedResults 
        { 
           get => _hasDetailedResults;
            set
            {
                if( _hasDetailedResults != value )
                {
                    _hasDetailedResults = value;
                    OnPropertyChanged(nameof(HasDetailedResults));
                }
            }
        }
        private ObservableCollection<ExpenseRevenueCategoryDTO> _expenseCategories = new();

        public ObservableCollection<ExpenseRevenueCategoryDTO> ExpenseCategories
        {
            get => _expenseCategories;
            set
            {
                if (value != null)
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
                if (value != null)
                {
                    _revenueCategories = value;
                    OnPropertyChanged(nameof(RevenueCategories));
                }
            }
        }



        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void GetForCategory(AggregateSum aggregateSum)
        {
            if (aggregateSum.CategoryId < 0) return;
            try
            {
                if(aggregateSum.Transactions.Count == 0)
                {
                    var result = _services.TransactionService.GetTransactions(StartDate, EndDate, aggregateSum.CategoryId);
                    aggregateSum.Transactions = result;
                }
                aggregateSum.ShowDetails = true;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ToggleCategoryDeltails(AggregateSum aggregateSum)
        {
            if (!aggregateSum.ShowDetails)
            {
                GetForCategory(aggregateSum);
            }
            else
            {
                aggregateSum.ShowDetails = false;
            }
        }

        private void Search()
        {
            if (SearchAggregate) SearchAggregations();
            else SearchAll();
        }

        private void SearchAggregations()
        {
            HasDetailedResults = false;
            try
            {
                var aggregates = _services.TransactionService.GetAggregateTransactions(StartDate, EndDate);
                ExpenseAggregates = new ObservableCollection<AggregateSum>(aggregates.Where(a => a.IsExpense).ToList());
                RevenueAggregates = new ObservableCollection<AggregateSum>(aggregates.Where(a => !a.IsExpense).ToList());
                HasAggregateResults = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,"Error",MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchAll()
        {
            HasAggregateResults = false;
            try
            {
                Transactions = _services.TransactionService.GetTransactions(StartDate, EndDate);
                HasDetailedResults = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteTransaction(TransactionDTO transaction)
        {
            try
            {
                if (transaction.Id is not null)
                {
                    _services.TransactionService.DeleteTransaction((long)transaction.Id);
                }
                if (SearchAggregate)
                {
                    ExpenseAggregates.Where(a => a.CategoryId == transaction.CategoryId).First()?.Transactions?.Remove(transaction);
                }
                else
                {
                    Transactions.Remove(transaction);
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateTransaction(TransactionDTO transaction)
        {
            try
            {
                if(transaction.Id is not null)
                {
                    _services.TransactionService.UpdateTransaction(transaction);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanUpdateTransaction(TransactionDTO transaction)
        {
            return !transaction.HasErrors;
        }

        private void ShowNewTransaction()
        {
            var window =   _serviceProvider.GetRequiredService<NewTransactionsView>();
            window.Show();
        }

        private void ShowReconciliations()
        {
            var window = _serviceProvider.GetRequiredService<ReconciliationView>();
            window.Show();
        }

        private void ShowBudgets()
        {
            var window = _serviceProvider.GetRequiredService<BudgetView>();
            window.Show();
        }

        private void ShowAccounts()
        {
            var window = _serviceProvider.GetRequiredService<AccountView>();
            window.Show();
        }

        private void ShowCategories()
        {
            var window = _serviceProvider.GetRequiredService<CategoryView>();
            window.Show();
        }
    }
}
