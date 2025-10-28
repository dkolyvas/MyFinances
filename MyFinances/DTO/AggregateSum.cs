using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.DTO
{
    public class AggregateSum : INotifyPropertyChanged
    {
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }

        public bool IsExpense { get; set; } = false;
        public decimal Sum { get; set; }

        private bool _showDetails = false;

        public bool ShowDetails
        {
            get => _showDetails;
            set
            {
                if(_showDetails != value)
                {
                    _showDetails = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowDetails)));
                }
            }
        }

        private ObservableCollection<TransactionDTO> _transactions = new();

        public ObservableCollection<TransactionDTO> Transactions
        {
            get => _transactions;
            set
            {
                if(value is not null)
                {
                    _transactions = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Transactions)));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
