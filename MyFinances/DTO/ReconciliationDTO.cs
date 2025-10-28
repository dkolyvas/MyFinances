using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MyFinances.DTO
{
    public class ReconciliationDTO:ValidatableDTO, INotifyPropertyChanged
    {
        public ReconciliationDTO()
        {
            ValidateProperty(Date, nameof(Date));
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

        private DateOnly? _date;

        [Required(ErrorMessage ="Πρέπει να ορίσετε μια ημερομηνία")]
        public DateOnly? Date 
        { 
            get => _date;
            set
            {
                if (_date != value)
                {
                    _date = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Date)));
                    ValidateProperty(value, nameof(Date));
                }
            } 
        }

        public string DateString
        {
            get
            {
                if (Id == -1) return "Εισαγωγή Νέας";
                else return Date !=null?Date?.ToString(CultureInfo.CurrentCulture):"";
            }
        }

        public bool IsValid
        {
            get => !HasErrors && !Balances.Any(a => a.HasErrors);
        }

        public ObservableCollection<AccountBalanceDTO> Balances { get; set; } = new ObservableCollection<AccountBalanceDTO>();

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
