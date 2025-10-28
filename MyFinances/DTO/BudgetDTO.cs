using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.DTO
{
    public class BudgetDTO :ValidatableDTO, INotifyPropertyChanged
    {
        public BudgetDTO()
        {
            ValidateProperty(StartDate, nameof(StartDate));
            ValidateProperty(EndDate, nameof(EndDate));
        }
        private int? _id;
        public int? Id 
        { 
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Id)));
                }
            }
        }

        private DateOnly? _startDate;

        [Required(ErrorMessage ="Πρέπει να ορίσετε ημερομηνία έναρξης")]
        public DateOnly? StartDate 
        { 
            get => _startDate;
            set
            {
                if (_startDate != value)
                {
                    _startDate = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(StartDate)));
                    ValidateProperty(value, nameof(StartDate));
                }
            } 
        }

        private DateOnly? _endDate;

        [Required(ErrorMessage = "Πρέπει να ορίσετε ημερομηνία έναρξης")]
        public DateOnly? EndDate 
        { 
            get => _endDate;
            set
            {
                if( _endDate != value)
                {
                    _endDate = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(EndDate)));
                    ValidateProperty(value, nameof(EndDate));
                }
            }
        }

        
        public string Description
        {
            get {
                
                if (Id == -1) return "Εισαγωγή Νέου";
                if (StartDate == null || EndDate == null) return "";
                else return $"{StartDate?.ToString(CultureInfo.CurrentCulture)} - {EndDate?.ToString(CultureInfo.CurrentCulture)}";
            } 
            
             
            
        }

        private BudgetExpenseDTO _total = new();
        public BudgetExpenseDTO Total 
        {  
            get => _total;
            set
            {
                if(value is not null)
                {
                    _total = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Total)));
                }
            }
        }
        public bool IsValid 
        {
            get => !HasErrors && !Expenses.Any(e => e.HasErrors);
            }

        public ObservableCollection<BudgetExpenseDTO> Expenses { get; set; } = new ObservableCollection<BudgetExpenseDTO>();

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
