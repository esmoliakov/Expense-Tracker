using Microsoft.EntityFrameworkCore;
using MVCApp.Models;

namespace MVCApp.Data;

public class FinanceAppContext : DbContext
{
    public FinanceAppContext(DbContextOptions<FinanceAppContext> options) : base(options) { }
    public DbSet<Expense> Expenses { get; set; }
}