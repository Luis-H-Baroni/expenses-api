using ExpensesApi.Modules.Transactions.Models;
using Microsoft.EntityFrameworkCore;

namespace ExpensesApi.Infrastructure; // dont need brackets

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) // what is base
    {// using primary constructor is being suggested by the IDE
        //why this constructor
    }

    public DbSet<Transaction> Transactions => //regular function(){} didnt work
    
        Set<Transaction>(); //what Im setting?
    
}