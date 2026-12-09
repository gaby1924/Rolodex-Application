/*
Name: Gabriela Malaka
Date: 12/02/2026
Assignment: SDC320 LAB PROJECT - WEEK 4
Description: Abstract base class for all Rolodex CRUD operations inside the Operations folder.
Provides shared protected access to the contact collection and input/search helpers.
*/
// ABSTRACTION: Marked 'abstract' because a generic operation cannot run on its own;
// every concrete operation (Add, Remove, Update, Display) must implement Execute().
public abstract class ContactOperation
{
    // ACCESS SPECIFIER (protected): Allows derived operation classes (AddContact, RemoveContact,
    // UpdateContact, DisplayContacts) to read/modify the list while hiding it from outside callers.
    protected readonly List<Contact> Contacts;
    protected readonly DatabaseManager DbManager;

    // ACCESS SPECIFIER (protected): Ensures that only derived classes can access this constructor.
    protected ContactOperation(DatabaseManager dbManager)
    {
        Contacts = new List<Contact>();
        DbManager = dbManager;
    }

    // ABSTRACTION: Forces all derived classes to implement their specific operation logic.
    public abstract void Execute();

    // ACCESS SPECIFIER (protected): Shared helper methods available only to derived operations,
    // eliminating duplicated search and prompt logic across separate files.
    protected Contact? FindContactByName()
    {
        string first = PromptRequired("Enter First Name: ");
        string last = PromptRequired("Enter Last Name: ");

        return Contacts.FirstOrDefault(c =>
            c.FirstName.Equals(first, StringComparison.OrdinalIgnoreCase) &&
            c.LastName.Equals(last, StringComparison.OrdinalIgnoreCase));
    }
    protected string PromptRequired(string label)
    {
        while (true)
        {
            Console.Write(label);
            string? input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }
            Console.WriteLine("This field cannot be empty. Please try again.");
        }
    }

    protected int PromptInt(string label)
    {
        while (true)
        {
            string input = PromptRequired(label);
            if (int.TryParse(input, out int value))
            {
                return value;
            }
            Console.WriteLine("Invalid number. Please enter a whole number.");
        }
    }
}