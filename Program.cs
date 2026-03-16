using PhoneBook;
using PhoneBook.Models;
using PhoneBook.Services;

var svc = new ContactService();

while(true)
{
    Console.WriteLine("==== Phone Book ====");
    Console.WriteLine("1. View all contacts");
    Console.WriteLine("2. Add contact");
    Console.WriteLine("3. Update contact");
    Console.WriteLine("4. Delete contact");
    Console.WriteLine("0. Exit");
    Console.Write("Choice: ");

    var choice = Console.ReadLine();
    switch (choice)
    {
        case "1": ShowAll(svc); break;
        case "2": AddContact(svc); break;
        case "3": UpdateContact(svc); break;
        case "4": DeleteContact(svc); break;
        case "0": return;
        default: Console.WriteLine("Invalid choice"); break;


    }
}

static void ShowAll(ContactService svc)
{
    try
    {    
        var contacts = svc.GetAll();
        if (!contacts.Any())
        {
            Console.WriteLine("No contacts founds.");
            return;
        }
        foreach (var c in contacts)
        {
            Console.WriteLine($"{c.Id} | {c.Name} | {c.Email} | {c.PhoneNumber}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Unexpected Error: {ex.Message}");
    }
}

static void AddContact(ContactService svc)
{
    Console.Write("Name: ");
    var name = Console.ReadLine() ?? "";

    Console.Write("Email (format: user@domain.com): ");
    var email = Console.ReadLine() ?? "";
    if (!ValidationHelper.IsValidEmail(email))
    {
        Console.WriteLine("Invalid email format.");
        return;
    }

    Console.Write("Phone (format: +63 9XX XXX XXXX or 09XXXXXXXXX): ");
    var phone = Console.ReadLine() ?? "";
    if (!ValidationHelper.IsValidPhone(phone))
    {
        Console.WriteLine("Invalid phone format.");
        return;
    }

    svc.Add(new Contact { Name = name, Email = email, PhoneNumber = phone });
    Console.WriteLine("Contact added.");
}

static void UpdateContact(ContactService svc)
{
    ShowAll(svc);
    Console.Write("Enter ID to update: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    Console.Write("New name: ");
    var name = Console.ReadLine() ?? "";

    Console.Write("New email (format: user@domain.com): ");
    var email = Console.ReadLine() ?? "";
    if (!ValidationHelper.IsValidEmail(email))
    {
        Console.WriteLine("Invalid email format.");
        return;
    }

    Console.Write("New phone (format: +63 9XX XXX XXXX or 09XXXXXXXXX): ");
    var phone = Console.ReadLine() ?? "";
    if (!ValidationHelper.IsValidPhone(phone))
    {
        Console.WriteLine("Invalid phone format.");
        return;
    }

    svc.update(new Contact { Id = id, Name = name, Email = email, PhoneNumber = phone });
    Console.WriteLine("Contact updated.");
}

static void DeleteContact(ContactService svc)
{
    ShowAll(svc);
    Console.Write("Enter ID to delete: ");
    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    svc.Delete(id);
    Console.WriteLine("Contact deleted.");
}