using MyFinances.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Printing;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace MyFinances.DTO
{
    public class AccountBalanceDTO :ValidatableDTO, INotifyPropertyChanged
    {

        public AccountBalanceDTO()
        {
            ValidateProperty(Balance, nameof(Balance));
        }
       
        
        private int? _id;
        public int? Id 
        { 
            get =>_id;
            set
            {
                Setter( ref _id, nameof(Id), value);
            } 
        }

        private int? _reconciliationId;

        
        public int? ReconciliationId 
        { 
            get => _reconciliationId;
            set
            {
                Setter(ref _reconciliationId, nameof(ReconciliationId), value);
            }
        }

        private int? _accountId;

        
        public int? AccountId 
        { 
            get =>_accountId;
            set
            {
                Setter(ref _accountId, nameof(AccountId), value);
            }
        }

        private decimal? _balance;

        [Required(ErrorMessage ="Πρέπει να ορίσετε το υπόλοιπο")]
        public decimal? Balance 
        { 
            get => _balance;
            set
            {
                Setter(ref _balance, nameof(Balance), value);
                ValidateProperty(value, nameof(Balance));
            }
        }

        private decimal? _exchangeRate = 1;
        public decimal? ExchangeRate
        {
            get => _exchangeRate;
            set
            {
                Setter(ref _exchangeRate, nameof(ExchangeRate), value);
            }
        }

        private decimal? _withdrawals = 0;

        public decimal? Withdrawals 
        {
            get => _withdrawals;
            set
            {
                Setter(ref _withdrawals, nameof(Withdrawals), value);
            }
        }

        private decimal? _deposits = 0;

        public decimal? Deposits 
        {
            get => _deposits;
            set
            {
                Setter(ref _deposits, nameof(Deposits), value);
            } 
        }

        public string AccountName { get; set; }

      

        public bool IsForeignCurrency { get; set; } = false;

        public bool HasMarketChange { get; set; } = false;

        

        protected bool Setter<T>(ref T field, string propertyName, T value)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;

            
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            return true;
        } 

        public event PropertyChangedEventHandler? PropertyChanged;
        
    }
}
