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
    public class TransactionDTO : ValidatableDTO, INotifyPropertyChanged
    {
        public TransactionDTO()
        {
            ValidateProperty(CategoryId, nameof(CategoryId));
            ValidateProperty(Amount, nameof(Amount));
            ValidateProperty(Description, nameof(Description));
        }

        
        private long? _id;
        public long? Id 
        { 
            get => _id;
            set
            {
                Setter(ref _id, nameof(Id), value);
            } 
        }

        private int? _categoryId;

        [Required(ErrorMessage ="Πρέπει να ορίσετε μια κατηγορία")]
        public int? CategoryId
        {
            get => _categoryId;
            set
            {
                Setter(ref _categoryId, nameof(CategoryId), value);
                ValidateProperty(value, nameof(CategoryId));
            }
        
        }

        private bool _isExpense;
        public bool IsExpense
        {
            get => _isExpense;
            set =>Setter(ref _isExpense, nameof(IsExpense), value);
        }
        
        public string? CategoryName { get; set; }

        private DateOnly _date;
        public DateOnly Date { get =>_date; set => Setter(ref _date, nameof(Date), value); }

        private string _description = "";

        [Required(ErrorMessage = "Πρέπει να δώσετε μια περιγραφή")]
        [MinLength(1, ErrorMessage = "Πρέπει να δώσετε μια περιγραφή")]
        [MaxLength(50, ErrorMessage = "Η περιγραφή δεν μπορεί να υπερβαίνει τους 50 χαρακτήρες")]
        public string? Description
        {
            get => _description;
            set
            {
                Setter(ref _description, nameof(Description), value);
                ValidateProperty(value, nameof(Description));
            }
        }

        private decimal? _amount;

        [Required(ErrorMessage ="Πρέπει να ορίσετε το ποσό")]
        [Range(0,9999999, ErrorMessage ="Δεν μπορείτε να εισάγετε αρνητικές τιμές στο ποσό")]
        public decimal? Amount 
        { 
            get => _amount; 
            set
            {
                Setter(ref _amount, nameof(Amount), value);
                ValidateProperty(value, nameof(Amount));
            } 
        }

        private string? _comments;
        public string? Comments { get=> _comments; set => Setter(ref _comments, nameof(Comments), value); }
        public bool isEdit { get; set; }=false;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected bool Setter<T>(ref T field, string propertyName, T value)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            return true;
        }
    }
}
