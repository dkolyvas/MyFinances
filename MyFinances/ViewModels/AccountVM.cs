using MyFinances.DTO;
using MyFinances.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MyFinances.ViewModels
{
    public class AccountVM : INotifyPropertyChanged
    {
        
        private DateOnly? _referenceDate;
        public DateOnly? ReferenceDate
        {
            get => _referenceDate;
            set
            {
                if (_referenceDate != value)
                {
                    _referenceDate = value;
                    OnPropertyChanged(nameof(ReferenceDate));
                }
            }
        }

        private ObservableCollection<AccountDTO> _accounts  = new ObservableCollection<AccountDTO>();
        public ObservableCollection<AccountDTO> Accounts 
        { 
            get =>_accounts;
            set
            {
                _accounts = value;
                OnPropertyChanged(nameof(Accounts));
            }
        } 
        private IAppServices _services;
        

        public ICommand GetCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand SaveCommand { get; set; }
        public ICommand AddCommand { get; set; }

        public AccountVM(IAppServices services)
        {
            _services = services;
            GetCommand = new TemplateCommand(_ =>GetAccounts());
            DeleteCommand = new TemplateCommand(a => DeleteAccount(a as AccountDTO), a => a is AccountDTO);
            SaveCommand = new TemplateCommand(a=> SaveAccount(a as AccountDTO), a=> CanSaveAccount(a as AccountDTO));
            AddCommand = new TemplateCommand(_=> AddAccount());
            
        }

        private void GetAccounts()
        {
            try
            {
                Accounts = _services.AccountService.GetAccounts(_referenceDate);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            

        }

        private void DeleteAccount(AccountDTO account)
        {
            try
            {
                if (account == null) return;
                if (account.Id != null)
                {
                    _services.AccountService.DeleteAccount((int)account.Id);
                }
                Accounts.Remove(account);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveAccount(AccountDTO account)
        {
            try
            {
                AccountDTO? result;
                if(account == null) return;
                if (account.HasErrors)
                {
                    MessageBox.Show("Συμπληρώστε ορθά όλα τα πεδία","Error", MessageBoxButton.OK,MessageBoxImage.Error);
                    return;
                }
                if(account.Id == null)
                {
                    result = _services.AccountService.AddAccount(account);
                }
                else
                {
                    result = _services.AccountService.UpdateAccount(account);
                }
                Accounts.Remove(account);
                Accounts.Add(result);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CanSaveAccount(AccountDTO account)
        {
            return !account.HasErrors;
        }

        private void AddAccount()
        {
            Accounts.Add(new AccountDTO());
        }


        public event PropertyChangedEventHandler? PropertyChanged;

        

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
