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
    public class BudgetVM : INotifyPropertyChanged
    {
        private IAppServices _appServices;
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }

        public ICommand RefreshTotalCommand { get; }

        private int _selectedId = -1;

        public int SelectedId
        {
            get => _selectedId;
            set
            {
                if(value != null)
                {
                    _selectedId = value;
                    OnPropertyChanged(nameof(SelectedId));
                    try
                    {
                        if (value == -1)
                        {
                            SelectedBudget = _appServices.BudgetService.LoadBudgetTemplate(DateOnly.FromDateTime(DateTime.Now), 
                                DateOnly.FromDateTime(DateTime.Now.AddMonths(1)));
                        }
                        else if (value >= 0)
                        {
                            SelectedBudget = _appServices.BudgetService.GetBudgetById(value);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }

                }
            }
        }

        private ObservableCollection<BudgetDTO> _budgets = new();
        public ObservableCollection<BudgetDTO> Budgets
        {
            get => _budgets;
            set
            {
                if(value is not null)
                {
                    _budgets = value;
                    OnPropertyChanged(nameof(Budgets));
                }
            }
        }

        private BudgetDTO _selectedBudget  ;
        public BudgetDTO SelectedBudget
        {
            get => _selectedBudget;
            set
            {
                if(value is not null)
                {
                    _selectedBudget = value;
                    OnPropertyChanged(nameof(SelectedBudget));
                }
            }
        }

        public BudgetVM(IAppServices appServices)
        {
            _appServices = appServices;
            SaveCommand = new TemplateCommand(_ => SaveBudget(), _=>CanSaveBudget());
            DeleteCommand = new TemplateCommand(_ => DeleteBudget(), _=> SelectedId>=0);
            RefreshTotalCommand = new TemplateCommand(_ => RefreshTotalEstimated());
            try
            {
                LoadBudgets();
                SelectedBudget = _appServices.BudgetService.LoadBudgetTemplate(
                DateOnly.FromDateTime(DateTime.Now), DateOnly.FromDateTime(DateTime.Now.AddMonths(1)));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void SaveBudget()
        {
            try
            {
                int newId;
                if (SelectedId == -1)
                {
                    newId = _appServices.BudgetService.AddBudget(SelectedBudget);
                }
                else
                {
                    _appServices.BudgetService.UpdateBudget(SelectedBudget);
                    newId = SelectedId;
                }
                LoadBudgets();
                SelectedId = newId;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public bool CanSaveBudget()
        {
            return SelectedBudget.IsValid;
        }

        private void LoadBudgets()
        {
            Budgets = new(_appServices.BudgetService.GetAll());
            Budgets.Add(new() { Id = -1 });
        }

        private void DeleteBudget()
        {
            try
            {
                _appServices.BudgetService.DeleteBudget(SelectedId);
                LoadBudgets();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshTotalEstimated()
        {
            SelectedBudget.Total.EstimatedValue = SelectedBudget.Expenses.Select(e => e.EstimatedValue).Sum();
        }
    }
}
