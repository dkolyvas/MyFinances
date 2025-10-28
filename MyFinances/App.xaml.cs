using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using MyFinances.Data;
using MyFinances.Repositories;
using MyFinances.Services;
using MyFinances.Util;
using MyFinances.ViewModels;
using MyFinances.Views;
using System.Configuration;
using System.Data;
using System.Windows;

namespace MyFinances
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }



        protected override void OnStartup(StartupEventArgs e)
        {
            var services = new ServiceCollection();

            services.AddDbContext<MyfinancesContext>();
            services.AddSingleton<IUnitOfWork, UnitOfWork>();
            
            services.AddSingleton<IAppServices, AppServices>();

            services.AddTransient<AccountView>();
            services.AddTransient<AccountVM>();
            
            services.AddTransient<CategoryView>();
            services.AddTransient<CategoryVM>();

            services.AddTransient<NewTransactionsView>();
            services.AddTransient<NewTransactionsVM>();

            services.AddTransient<TransactionVM>();
            services.AddTransient<TransactionView>();

            services.AddTransient<ReconciliationVM>();
            services.AddTransient<ReconciliationView>();

            services.AddTransient<BudgetVM>();
            services.AddTransient<BudgetView>();

            services.AddAutoMapper(typeof(MapperConfig).Assembly);
            
            

            ServiceProvider = services.BuildServiceProvider();
            //var mapper = ServiceProvider.GetRequiredService<IMapper>();
            //mapper.ConfigurationProvider.AssertConfigurationIsValid();
            //var accvm = ServiceProvider.GetRequiredService<AccountVM>();

/*
             var accountsWindow = ServiceProvider.GetRequiredService<AccountView>();
             accountsWindow.Show();*/

            // var categoriesWindow = ServiceProvider.GetRequiredService<CategoryView>();
            // categoriesWindow.Show();
/*
            var newTransactionsWindow = ServiceProvider.GetRequiredService<NewTransactionsView>();
            newTransactionsWindow.Show();*/
            

            var transactionWindow = ServiceProvider.GetRequiredService<TransactionView>();
            transactionWindow.Show();


        }
    }

}
