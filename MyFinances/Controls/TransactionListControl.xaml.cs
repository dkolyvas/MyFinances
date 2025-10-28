using MyFinances.DTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MyFinances.Controls
{
    /// <summary>
    /// Interaction logic for TransactionListControl.xaml
    /// </summary>
    public partial class TransactionListControl : UserControl
    {
        public TransactionListControl()
        {
            InitializeComponent();
            ShowExpensesOptions = new ObservableCollection<NameToBooleanDTO>(){
                new NameToBooleanDTO(){ Name= "Έξοδο", Value= true},
                new NameToBooleanDTO() {Name = "Έσοδο", Value = false}
                };
        }

        public static readonly DependencyProperty TransactionsProperty = 
            DependencyProperty.Register(nameof(Transactions),typeof(ObservableCollection<TransactionDTO>),
                typeof(TransactionListControl), new FrameworkPropertyMetadata(new ObservableCollection<TransactionDTO>(), 
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public ObservableCollection<TransactionDTO> Transactions 
        { 
            get =>(ObservableCollection<TransactionDTO>)GetValue(TransactionsProperty); 
            set => SetValue(TransactionsProperty, value);
        }
        public ICommand? SaveCommand 
        { 
            get =>(ICommand)GetValue(SaveCommandProperty) ; 
            set => SetValue(SaveCommandProperty, value);
        }

        public static readonly DependencyProperty SaveCommandProperty =
            DependencyProperty.Register(nameof(SaveCommand), typeof(ICommand),typeof(TransactionListControl),
                new FrameworkPropertyMetadata(null));

        

        public static readonly DependencyProperty DeleteCommandProperty =
            DependencyProperty.Register(nameof(DeleteCommand),typeof(ICommand), typeof(TransactionListControl),
                new FrameworkPropertyMetadata(null));

        public ICommand? DeleteCommand
        {
            get => (ICommand?)GetValue(DeleteCommandProperty);
            set => SetValue(DeleteCommandProperty, value);
        }


        public static readonly DependencyProperty ShowButtonProperty =
            DependencyProperty.Register(nameof(ShowButton), typeof(Visibility), typeof(TransactionListControl),
                new FrameworkPropertyMetadata(Visibility.Collapsed));

        public Visibility ShowButton
        {
            get =>(Visibility)GetValue(ShowButtonProperty);
            set => SetValue(ShowButtonProperty, value);
        }

        public static readonly DependencyProperty ExpenseCategoriesProperty =
            DependencyProperty.Register(nameof(ExpenseCategories),typeof(ObservableCollection<ExpenseRevenueCategoryDTO>),typeof(TransactionListControl),
                new FrameworkPropertyMetadata(new ObservableCollection<ExpenseRevenueCategoryDTO>()));

        public ObservableCollection<ExpenseRevenueCategoryDTO> ExpenseCategories
        {
            get => (ObservableCollection<ExpenseRevenueCategoryDTO>)GetValue(ExpenseCategoriesProperty);
            set => SetValue (ExpenseCategoriesProperty, value);
        }

        public static readonly DependencyProperty RevenueCategoriesProperty =
            DependencyProperty.Register(nameof(RevenueCategories), typeof(ObservableCollection<ExpenseRevenueCategoryDTO>), typeof(TransactionListControl),
                new FrameworkPropertyMetadata(new ObservableCollection<ExpenseRevenueCategoryDTO>()));
        public ObservableCollection<ExpenseRevenueCategoryDTO> RevenueCategories 
        {
            get => (ObservableCollection<ExpenseRevenueCategoryDTO>)GetValue(RevenueCategoriesProperty);
            set => SetValue(RevenueCategoriesProperty, value);
        }

        public ObservableCollection<NameToBooleanDTO> ShowExpensesOptions { get; set; }
            
       
    }
}
