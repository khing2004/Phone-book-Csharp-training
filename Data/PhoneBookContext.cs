using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PhoneBook.Models;

namespace PhoneBook.Data
{
    public class PhoneBookContext : DbContext
    {
        public DbSet<Contact> Contacts { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite(
                "Data Source=phonebook.db"
            );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Contact>().HasData(
                new Contact {Id = 1, Name = "Alice Santos", Email = "alice@example.com", PhoneNumber = "+63 912 345 6789"},
                new Contact {Id = 2, Name = "Ben Cruz", Email = "ben@example.com", PhoneNumber = "+63 912 345 6789"},
                new Contact {Id = 3, Name = "Alice Cruz", Email = "alice@example.com", PhoneNumber = "+63 912 345 6789"}
            );
        }
    }
}