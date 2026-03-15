using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PhoneBook.Data;
using PhoneBook.Models;

namespace PhoneBook.Services
{
    public class ContactService
    {
        // Read all
        public List<Contact> GetAll()
        {
            using var ctx = new PhoneBookContext();
            return ctx.Contacts.ToList();
        }

        // Add
        public void Add(Contact contact)
        {
            try
            {
                using var ctx = new PhoneBookContext();
                ctx.Contacts.Add(contact);
                ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"Database Error: {ex.InnerException?.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }

        // Update
        public void update(Contact updated)
        {   
            try
            {
                using var ctx = new PhoneBookContext();
                ctx.Contacts.Update(updated);
                ctx.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"Database Error: {ex.InnerException?.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
            }
        }

        public void Delete(int id)
        {
            try
            {
                using var ctx = new PhoneBookContext();
                var c = ctx.Contacts.Find(id);
                if (c != null)
                {
                    ctx.Contacts.Remove(c);
                    ctx.SaveChanges();
                }
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"Db Error: {ex.InnerException?.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
            }
        }
    }
}