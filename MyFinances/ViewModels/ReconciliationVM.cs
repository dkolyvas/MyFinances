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
    public class ReconciliationVM : INotifyPropertyChanged
    {
        private IAppServices _services;

        public ICommand UpdateAccountsCommand { get; set; }
        public ICommand SaveCommand { get; set; }
        public ICommand DeleteCommand { get; set; }

        public ReconciliationVM(IAppServices services)
        {
            _services = services;
            UpdateAccountsCommand = new TemplateCommand(_ => UpdateAccountDetails());
            SaveCommand = new TemplateCommand(_=> SaveRecocniliation(),_ => CanSaveReconciliation());
            DeleteCommand = new TemplateCommand(_ => DeleteReconciliation(), _ => SelectedId >= 0);

            LoadReconciliations();
        }

        private ObservableCollection<ReconciliationDTO> _reconciliationList = new();

        public ObservableCollection<ReconciliationDTO> ReconciliationList
        {
            get { return _reconciliationList; }
            set
            {
                if (value != null && value.Count > 0)
                {
                    _reconciliationList = value;
                    OnPropertyChanged(nameof(ReconciliationList));
                }
            }
        }
        private ReconciliationDTO _selectedReconciliation;

        public ReconciliationDTO SelectedReconciliation
        {
            get => _selectedReconciliation;
            set
            {
                if(value is not null)
                {
                    _selectedReconciliation = value;
                    OnPropertyChanged(nameof(SelectedReconciliation));
                }
            }
        }

        private int _selectedId;
        public int SelectedId
        {
            get => _selectedId;
            set
            {
                
                    _selectedId = value;
                    OnPropertyChanged(nameof(SelectedId));
                    if(value == -1)
                    {
                        SelectedReconciliation = new()
                        {
                            Date = DateOnly.FromDateTime(DateTime.Today),
                            Balances = new()
                        };
                    }
                    else
                    {
                        try
                        {
                            SelectedReconciliation = _services.ReconciliationService.GetReconciliationById(_selectedId);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                        
                
            }
        }

        private void UpdateAccountDetails()
        {
            if (SelectedReconciliation.Date is null) return;
            try
            {
                if (SelectedId == -1)
                {
                    SelectedReconciliation = _services.ReconciliationService.LoadTemplateReconciliation((DateOnly)SelectedReconciliation.Date);
                }
                else
                {
                    SelectedReconciliation = _services.ReconciliationService.StartUpdateBalances(SelectedReconciliation);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteReconciliation()
        {
            if (SelectedId == -1) return;
            try
            {
                _services.ReconciliationService.DeleteReconciliation(SelectedId);
                var item = ReconciliationList.Where(r => r.Id == SelectedId).FirstOrDefault();
                ReconciliationList.Remove(item);
                SelectedId = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveRecocniliation()
        {
            try
            {
                int id = SelectedId;
                ReconciliationDTO result;
                if(SelectedId == -1)
                {
                    id = _services.ReconciliationService.AddReconciliation(SelectedReconciliation);
                   // ReconciliationList.Add(result);
                    //id = (int)result.Id;
                    
                }
                else
                {
                    _services.ReconciliationService.UpdateReconcilation(SelectedReconciliation);
                    id = (int)SelectedReconciliation.Id;
                    
                }
                LoadReconciliations();
                SelectedId = id;
                ReconciliationList.OrderBy(r => r.Date);
                // SelectedReconciliation = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public bool CanSaveReconciliation()
        {
            if (SelectedReconciliation is null) return false;
            return !SelectedReconciliation.HasErrors;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void LoadReconciliations()
        {
            try
            {
                var dbReconciliations = _services.ReconciliationService.GetAll();
                dbReconciliations.OrderBy(r => r.Date);
                dbReconciliations.Add(
                new ReconciliationDTO
                {
                    Id = -1,
                    Date = new DateOnly(9999, 12, 31),
                });
                ReconciliationList = new(dbReconciliations);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}
