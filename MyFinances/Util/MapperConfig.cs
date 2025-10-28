using AutoMapper;
using MyFinances.Data;
using MyFinances.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.Util
{
    public class MapperConfig : Profile
    {

        //public static Mapper InitializeMapper()
        //{
        //    var config = new MapperConfiguration(cfg =>
        //    {
        //        cfg.CreateMap<AccountBalance, AccountBalanceDTO>()
        //            .ForMember(d => d.AccountName, f => f.MapFrom(s => s.Account.Name))
        //            .ForMember(d => d.IsForeignCurrency, f => f.MapFrom(s => s.Account.IsForeignCurrency))
        //            .ForMember(d => d.HasMarketChange, f => f.MapFrom(s => s.Account.HasMarketChange))
        //            .ReverseMap();
        //        cfg.CreateMap<Reconciliation, ReconciliationDTO>().ReverseMap();
        //        cfg.CreateMap<Account, AccountDTO>().ReverseMap();
        //        cfg.CreateMap<ExpenseRevenueCategory, ExpenseRevenueCategoryDTO>().ReverseMap();
        //        cfg.CreateMap<Budget, BudgetDTO>().ReverseMap();
        //        cfg.CreateMap<BudgetExpense, BudgetExpenseDTO>()
        //            .ForMember(d => d.ExpenseCategoryName, f => f.MapFrom(s => s.ExpenseCategory.Name))
        //            .ForMember(d => d.IsExpense, f => f.MapFrom(s => s.ExpenseCategory.IsExpense))
        //            .ReverseMap();
        //        cfg.CreateMap<Transaction, TransactionDTO>()
        //            .ForMember(d => d.CategoryName, f => f.MapFrom(s => s.Category.Name))
        //            .ReverseMap();
        //    });

        //    return new Mapper(config);
       //}

        public MapperConfig()
        {
            CreateMap<AccountBalance, AccountBalanceDTO>()
                    .ForMember(d => d.AccountName, f => f.MapFrom(s => s.Account.Name))
                    .ForMember(d => d.IsForeignCurrency, f => f.MapFrom(s => s.Account.IsForeignCurrency))
                    .ForMember(d => d.HasMarketChange, f => f.MapFrom(s => s.Account.HasMarketChange))
                    .ReverseMap().ForMember(d => d.Account, f => f.Ignore());
            CreateMap<Reconciliation, ReconciliationDTO>().ReverseMap();
            CreateMap<Account, AccountDTO>().ReverseMap();
            CreateMap<ExpenseRevenueCategory, ExpenseRevenueCategoryDTO>().ReverseMap();
            CreateMap<Budget, BudgetDTO>().ReverseMap();
            CreateMap<BudgetExpense, BudgetExpenseDTO>()
                .ForMember(d => d.ExpenseCategoryName, f => f.MapFrom(s => s.ExpenseCategory.Name))
                .ForMember(d => d.IsExpense, f => f.MapFrom(s => s.ExpenseCategory.IsExpense))
                .ReverseMap().ForMember(d => d.ExpenseCategory, f=>f.Ignore());
            CreateMap<Transaction, TransactionDTO>()
                .ForMember(d => d.CategoryName, f => f.MapFrom(s => s.Category.Name))
                .ForMember(d => d.IsExpense, f => f.MapFrom(s=> s.Category.IsExpense))
                .ReverseMap()
                .ForMember(d => d.Category, f =>f.Ignore());
        }

        /**
         * public class AppServices: IAppServices
    {
        private Mapper _mapper = MapperConfig.InitializeMapper();
        private UnitOfWork _unitOfWork = new UnitOfWork();

        public ICategoriesService CategoriesService => new CategoriesService(_unitOfWork, _mapper);

        public IIngredientsService IngredientsService => new IngredientsService(_unitOfWork, _mapper);

        public IRecipiesService RecipiesService => new RecipiesService(_mapper, _unitOfWork);
    }

         public class MapperConfig
    {
        public static Mapper InitializeMapper() 
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Recipe, RecipeInsertDTO>().ReverseMap();
                cfg.CreateMap<Recipe, RecipeUpdateDTO>().ReverseMap();
                cfg.CreateMap<Recipe, RecipeReadOnlyDTO>().ForMember(d => d.CategoryName, f => f.MapFrom(s => s.Category.CategoryName)).ReverseMap();
                cfg.CreateMap<IngredientsRecipe, IngredientsRecInsertDTO>().ReverseMap();
                cfg.CreateMap<IngredientsRecipe, IngredientsRecUpdateDTO>().ReverseMap();
                cfg.CreateMap<IngredientsRecipe, IngredientsRecReadOnlyDTO>().ForMember(d => d.IngredientName, f => f.MapFrom(s => s.Ingredient.IngredientName))
                    .ReverseMap();
                cfg.CreateMap<Category, CategoryDTO>().ReverseMap();
                cfg.CreateMap<Ingredient, IngredientDTO>().ReverseMap();
            });
            return new Mapper(config);
        }
    }
         */
    }
}
