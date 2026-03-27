using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MeuTodo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace MeuTodo.Data
{
    public class AppDbContext : DbContext
    {
        
        
        public DbSet<Todo> Todos {get;set;}
                    string connectionString = "";
        override protected void OnConfiguring(

            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(connectionString,ServerVersion.AutoDetect(connectionString));
        }
    }
}