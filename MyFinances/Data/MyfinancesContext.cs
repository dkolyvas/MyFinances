using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MyFinances.Data;

public partial class MyfinancesContext : DbContext
{
    public MyfinancesContext()
    {
    }

    public MyfinancesContext(DbContextOptions<MyfinancesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<AccountBalance> AccountBalances { get; set; }

    public virtual DbSet<Budget> Budgets { get; set; }

    public virtual DbSet<BudgetExpense> BudgetExpenses { get; set; }

    public virtual DbSet<ExpenseRevenueCategory> ExpenseRevenueCategories { get; set; }

    public virtual DbSet<Reconciliation> Reconciliations { get; set; }

    public virtual DbSet<Transaction> Transactions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\sqlexpress;Database=myfinances;User=dkolyvas;Password=53295251;MultipleActiveResultSets=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Greek_100_CI_AI");

        modelBuilder.Entity<Account>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ClosingDay).HasColumnName("CLOSING_DAY");
            entity.Property(e => e.HasMarketChange).HasColumnName("HAS_MARKET_CHANGE");
            entity.Property(e => e.IsForeignCurrency).HasColumnName("IS_FOREIGN_CURRENCY");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("NAME");
            entity.Property(e => e.OpeningDay).HasColumnName("OPENING_DAY");
        });

        modelBuilder.Entity<AccountBalance>(entity =>
        {
            entity.ToTable("Account_Balances");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.AccountId).HasColumnName("ACCOUNT_ID");
            entity.Property(e => e.Balance)
                .HasColumnType("numeric(7, 2)")
                .HasColumnName("BALANCE");
            entity.Property(e => e.Deposits)
                .HasColumnType("numeric(7, 2)")
                .HasColumnName("DEPOSITS");
            entity.Property(e => e.ExchangeRate)
                .HasColumnType("numeric(6, 3)")
                .HasColumnName("EXCHANGE_RATE");
            entity.Property(e => e.ReconciliationId).HasColumnName("RECONCILIATION_ID");
            entity.Property(e => e.Withdrawals)
                .HasColumnType("numeric(7, 2)")
                .HasColumnName("WITHDRAWALS");

            entity.HasOne(d => d.Account).WithMany(p => p.AccountBalances)
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Account_Balances_Accounts");

            entity.HasOne(d => d.Reconciliation).WithMany(p => p.AccountBalances)
                .HasForeignKey(d => d.ReconciliationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Account_Balances_Reconciliations");
        });

        modelBuilder.Entity<Budget>(entity =>
        {
            entity.ToTable("Budget");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.EndDate).HasColumnName("END_DATE");
            entity.Property(e => e.StartDate).HasColumnName("START_DATE");
        });

        modelBuilder.Entity<BudgetExpense>(entity =>
        {
            entity.ToTable("Budget_Expenses");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BudgetId).HasColumnName("BUDGET_ID");
            entity.Property(e => e.EstimatedValue)
                .HasColumnType("numeric(7, 2)")
                .HasColumnName("ESTIMATED_VALUE");
            entity.Property(e => e.ExpenseCategoryId).HasColumnName("EXPENSE_CATEGORY_ID");

            entity.HasOne(d => d.Budget).WithMany(p => p.BudgetExpenses)
                .HasForeignKey(d => d.BudgetId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Budget_Expenses_Budget");

            entity.HasOne(d => d.ExpenseCategory).WithMany(p => p.BudgetExpenses)
                .HasForeignKey(d => d.ExpenseCategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Budget_Expenses_Expense_Revenue_Categories");
        });

        modelBuilder.Entity<ExpenseRevenueCategory>(entity =>
        {
            entity.ToTable("Expense_Revenue_Categories");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IsExpense)
                .HasDefaultValue(true)
                .HasColumnName("IS_EXPENSE");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("NAME");
        });

        modelBuilder.Entity<Reconciliation>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Date).HasColumnName("DATE");
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Amount)
                .HasColumnType("numeric(7, 2)")
                .HasColumnName("AMOUNT");
            entity.Property(e => e.CategoryId).HasColumnName("CATEGORY_ID");
            entity.Property(e => e.Comments)
                .HasMaxLength(100)
                .HasColumnName("COMMENTS");
            entity.Property(e => e.Date).HasColumnName("DATE");
            entity.Property(e => e.Description)
                .HasMaxLength(50)
                .HasColumnName("DESCRIPTION");

            entity.HasOne(d => d.Category).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Transactions_Expense_Revenue_Categories");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
