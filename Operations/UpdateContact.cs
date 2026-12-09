/*
Name: Gabriela Malaka
Date: 12/02/2026
Assignment: SDC320 LAB PROJECT - WEEK 5
Description: This file contains the code for updating an existing contact
in the Rolodex/Contact Management application. The user can modify a contact's
details such as first name, last name, phone number, email address, and 
which group the contact belongs to: Business, Family, or Friends.
*/
public class UpdateContact : ContactOperation
{
    // CONSTRUCTOR: Chains contact list up to abstract ContactOperation base class.
    private readonly DatabaseManager dbManager;

    public UpdateContact(DatabaseManager dbManager) : base(dbManager)
    {
        this.dbManager = dbManager;
    }

    // ABSTRACTION IMPLEMENTATION: Uses protected FindContactByName() from base class
    // and calls abstract UpdateSpecificDetails() on the matched Contact object.
    public override void Execute()
    {
        Console.WriteLine("\n--- UPDATE CONTACT ---");
        Contact? target = FindContactByNameInDatabase();

        if (target == null)
        {
            Console.WriteLine("Contact not found.");
            return;
        }

        Console.WriteLine("Press Enter on any prompt to keep the current value.");
        target.PhoneNumber = PromptOptionalUpdate("Phone Number", target.PhoneNumber);
        target.Email = PromptOptionalUpdate("Email", target.Email);
        target.UpdateSpecificDetails();

        if (dbManager.UpdateContact(target))
        {
            Console.WriteLine("Phone number and email updated successfully.");
        }
        else
        {
            Console.WriteLine("Unable to update the contact.");
        }
    }

    private Contact? FindContactByNameInDatabase()
    {
        string first = PromptRequired("Enter First Name: ");
        string last = PromptRequired("Enter Last Name: ");

        return dbManager.GetAllContacts().FirstOrDefault(contact =>
            contact.FirstName.Equals(first, StringComparison.OrdinalIgnoreCase) &&
            contact.LastName.Equals(last, StringComparison.OrdinalIgnoreCase));
    }

    // ACCESS SPECIFIER (private): Internal helper used only by UpdateContact.
    private string PromptOptionalUpdate(string fieldName, string currentValue)
    {
        Console.Write($"New {fieldName} (current: {currentValue}): ");
        string? input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? currentValue : input.Trim();
    }
}