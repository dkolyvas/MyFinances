using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.DTO
{
    public class ExpenseRevenueCategoryDTO :ValidatableDTO, INotifyPropertyChanged
    {
        public ExpenseRevenueCategoryDTO()
        {
            ValidateProperty(Name, nameof(Name));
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

        private string _name = "";

        [Required(ErrorMessage ="Πρέπει να ορίσετε ένα όνομα")]
        [MinLength(1, ErrorMessage = "Πρέπει να ορίσετε ένα όνομα")]
        public string Name 
        { 
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(_name)));
                    ValidateProperty(value, nameof(Name));
                }
            }
        }

        private bool _isExpense = true;
        public bool IsExpense 
        { 
            get => _isExpense;
            set
            {
                if (_isExpense != value)
                {
                    _isExpense = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(_isExpense)));
                }
            }
        }


        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
