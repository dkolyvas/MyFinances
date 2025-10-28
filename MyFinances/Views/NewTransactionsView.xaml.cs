using MyFinances.ViewModels;
using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace MyFinances.Views
{
    /// <summary>
    /// Interaction logic for NewTransactionsView.xaml
    /// </summary>
    public partial class NewTransactionsView : Window
    {
        private readonly IServiceProvider _serviceProvider;
        public NewTransactionsView(IServiceProvider serviceProvider, NewTransactionsVM vm)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            DataContext = vm;
        }
    }
}
