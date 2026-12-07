/*
Name: Gabriela Malaka
Date: 12/05/2026
Assignment: SDC320L 4.2 Project: Database Interactions
Description: Derived operation class responsible for locating a contact by ID
in the SQLite database and deleting it along with its linked address record.
*/

public class RemoveContact : ContactOperation
{
    // ACCESS SPECIFIER (private): Controls whether confirmation is prompted before deletion
    private readonly bool _requireConfirmation;

    // CONSTRUCTORS: Overloaded constructors supporting default confirmation or immediate delete
    public RemoveContact(DatabaseManager dbManager) : this(dbManager, true)
    {
    }

    public RemoveContact(DatabaseManager dbManager, bool requireConfirmation) : base(dbManager)
    {
        _requireConfirmation = requireConfirmation;
    }

    // ABSTRACTION IMPLEMENTATION: Validates Contact ID input, verifies the record exists,
    // confirms deletion, and removes the record from SQLite via DbManager.
    public override void Execute()
    {
        Console.WriteLine("\n--- REMOVE CONTACT FROM DATABASE ---");

        // Show available contacts first so the user can see valid Contact IDs
        List<Contact> allContacts = DbManager.GetAllContacts();
        if (allContacts.Count == 0)
        {
            Console.WriteLine("No contacts in the database to remove.");
            return;
        }

        foreach (Contact contact in allContacts)
        {
            Console.WriteLine($"  ID #{contact.ContactId}: {contact.FirstName} {contact.LastName} ({contact.GetContactCategory()})");
        }

        int id = PromptInt("\nEnter Contact ID to remove: ");
        Contact? target = DbManager.GetContactById(id);

        if (target == null)
        {
            Console.WriteLine($"Contact ID #{id} was not found.");
            return;
        }

        if (_requireConfirmation && !ConfirmDeletion(target))
        {
            Console.WriteLine("Deletion cancelled.");
            return;
        }

        if (DbManager.DeleteContact(id))
        {
            Console.WriteLine($"Successfully removed {target.FirstName} {target.LastName} (ID #{id}) from the database.");
        }
        else
        {
            Console.WriteLine("Unable to remove contact from the database.");
        }
    }

    // ACCESS SPECIFIER (private): Encapsulates deletion confirmation prompt inside RemoveContact
    private bool ConfirmDeletion(Contact target)
    {
        Console.Write($"Are you sure you want to delete {target.FirstName} {target.LastName}? (y/n): ");
        return Console.ReadLine()?.Trim().Equals("y", StringComparison.OrdinalIgnoreCase) ?? false;
    }
}