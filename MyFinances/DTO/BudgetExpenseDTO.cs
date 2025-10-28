using MyFinances.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace MyFinances.DTO
{
    public class BudgetExpenseDTO:ValidatableDTO, INotifyPropertyChanged
    {
        public BudgetExpenseDTO()
        {
            ValidateProperty(EstimatedValue, nameof(EstimatedValue));
        }
        
        private int? _id;
        public int? Id 
        { 
            get => _id;
            set
            {
                Setter(ref _id, nameof(Id), value);
            }
        }

        private int _budgetId;
        public int BudgetId 
        { 
            get => _budgetId;
            set
            {
                Setter(ref _budgetId, nameof(BudgetId), value);
            }
        }

        private int _expenseCategoryId;
        public int ExpenseCategoryId 
        { 
            get => _expenseCategoryId;
            set
            {
                Setter(ref _expenseCategoryId, nameof(ExpenseCategoryId), value);
            }
        }

        public string? ExpenseCategoryName { get; set; }

        private bool _isExpense = false;
        public bool IsExpense 
        { 
            get=> _isExpense;
            set
            {
                Setter(ref _isExpense, nameof(IsExpense), value);
            } 
        }

        private decimal? _estimatedValue;

        [Required(ErrorMessage ="Πρέπει να ορίσετε ένα ποσό")]
        [Range(0,9999999,ErrorMessage ="Δεν μπορείτε να ορίσετε αρνητικές τιμές για το ποσό")]
        public decimal? EstimatedValue 
        { 
            get => _estimatedValue; 
            set
            {
                Setter(ref _estimatedValue, nameof(EstimatedValue), value);
                ValidateProperty(value,nameof(EstimatedValue));
            }
        }

        private decimal? _actualValue = 0;
        public decimal? ActualValue
        {
            get => _actualValue;
            set
            {
                Setter(ref _actualValue, nameof(ActualValue), value);
            }
        }

    //    public bool IsUpdated { get; set; }= false;
    //    public bool IsAdded { get; set; } = false;
     //   public bool IsDeleted { get; set; } = false;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected bool Setter<T>(ref T field, string propertyName, T value )
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;

           // if (!IsAdded) IsUpdated = true;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            return true;
        }
    }
}
