using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace MyFinances.DTO
{
    public class AccountDTO : ValidatableDTO, INotifyPropertyChanged
    {
        public AccountDTO()
        {
            ValidateProperty(Name, nameof(Name));
            ValidateProperty(OpeningDay, nameof(OpeningDay));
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

        private string? _name;

        [Required(ErrorMessage = "Πρέπει να ορίσετε ένα όνομα")]
        [MinLength(1, ErrorMessage = "Πρέπει να ορίσετε ένα όνομα")]
        [MaxLength(50, ErrorMessage = "Το όνομα δεν μπορεί να υπερβαίνει τους 50 χαρακτήρες")]
        public string? Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
                    ValidateProperty(value, nameof(Name));
                }
            }
        }

        private bool _isForeignCurrency = false;

        public bool IsForeignCurrency
        {
            get => _isForeignCurrency;
            set
            {
                if (_isForeignCurrency != value)
                {
                    _isForeignCurrency = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsForeignCurrency)));
                }
            }
        }

        private bool _hasMarketChange = false;
        public bool HasMarketChange
        {
            get => _hasMarketChange;
            set
            {
                if (_hasMarketChange != value)
                {
                    _hasMarketChange = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HasMarketChange)));
                }
            }
        }

        private DateOnly? _openingDay;

        [Required(ErrorMessage = "Πρέπει να ορίσετε την ημερομηνία ανοίγματος")]
        public DateOnly? OpeningDay
        {
            get => _openingDay;
            set
            {
                if (_openingDay != value)
                {
                    _openingDay = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(OpeningDay)));
                    ValidateProperty(value, nameof(OpeningDay));
                }
            }
        }

        private DateOnly? _closingDay;
        public DateOnly? ClosingDay
        {
            get => _closingDay;
            set
            {
                if (_closingDay != value)
                {
                    _closingDay = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ClosingDay)));
                }
            }
        }





        /*private bool _isUpdated = false;
        public bool IsUpdated
        {
            get => _isUpdated;
            set
            {
                if (_isUpdated != value)
                {
                    _isUpdated = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsUpdated)));
                }
            }
        }*/



        public event PropertyChangedEventHandler? PropertyChanged;





        /* public void BeginEdit()
         {
             return;
         }

         public void CancelEdit()
         {
             return;
         }

         public void EndEdit()
         {
             if(!IsUpdated) IsUpdated = true;
         }*/
    }

}

