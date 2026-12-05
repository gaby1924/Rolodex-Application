/*
Name: Gabriela Malaka
Date: 12/02/2026
Assignment: SDC320 LAB PROJECT - WEEK 4
Description: This file contains the code for adding a new contact
to the Rolodex/Contact Management application. The user can add contacts
to one of the three groups: Business, Family, or Friends. Contact details 
include:
- First name
- Last name
- Phone number
- Email address
- Group (Business, Family, or Friends)
*/
public class AddContact : ContactOperation
{
    // ACCESS SPECIFIER (private): Controls whether quick-entry mode is used by default.
    private readonly bool _quickAddOnly;

    // CONSTRUCTORS: Overloaded constructors chained via ': this(...)' and ': base(...)'.
    public AddContact(DatabaseManager dbManager) : this(dbManager, false)
    {
    }

    public AddContact(DatabaseManager dbManager, bool quickAddOnly) : base(dbManager)
    {
        _quickAddOnly = quickAddOnly;
    }

    // ABSTRACTION IMPLEMENTATION: Implements Execute() required by ContactOperation.
    public override void Execute()
    {
        Console.WriteLine("\n--- ADD NEW CONTACT ---");
        Console.WriteLine("1. Business Contact");
        Console.WriteLine("2. Personal Contact");
        string typeChoice = PromptRequired("Select contact type (1-2): ");

        string firstName = PromptRequired("First Name: ");
        string lastName = PromptRequired("Last Name: ");
        string phone = PromptRequired("Phone Number: ");

        bool includeFullDetails = !_quickAddOnly && PromptYesNo("Include email and physical address? (y/n): ");

        if (typeChoice == "1")
        {
            CreateBusinessContact(firstName, lastName, phone, includeFullDetails);
        }
        else if (typeChoice == "2")
        {
            CreatePersonalContact(firstName, lastName, phone, includeFullDetails);
        }
        else
        {
            Console.WriteLine("Invalid contact type selected. Operation cancelled.");
        }
    }

    // ACCESS SPECIFIER (private): Internal helper methods encapsulated within AddContact
    // so external classes cannot trigger partial contact creation steps.
    private void CreateBusinessContact(string firstName, string lastName, string phone, bool fullDetails)
    {
        string company = PromptRequired("Company Name: ");
        if (fullDetails)
        {
            string email = PromptRequired("Email: ");
            string title = PromptRequired("Job Title: ");
            Address address = PromptAddress();
            Contacts.Add(new BusinessContact(firstName, lastName, email, phone, address, company, title));
        }
        else
        {
            Contacts.Add(new BusinessContact(firstName, lastName, "", phone, new Address("", "", "", ""), company, ""));
        }
        Console.WriteLine("Business contact added successfully!");
    }

    private void CreatePersonalContact(string firstName, string lastName, string phone, bool fullDetails)
    {
        string relationship = PromptRequired("Relationship (Family/Friend): ");
        if (fullDetails)
        {
            string email = PromptRequired("Email: ");
            string birthday = PromptRequired("Birthday (MM/DD/YYYY): ");
            Address address = PromptAddress();
            Contacts.Add(new PersonalContact(firstName, lastName, email, phone, address, relationship, birthday));
        }
        else
        {
            // Calls overloaded minimal PersonalContact constructor
            Contacts.Add(new PersonalContact(firstName, lastName, "", phone, new Address("", "", "", ""), relationship, ""));
        }
        Console.WriteLine("Personal contact added successfully!");
    }

    private Address PromptAddress()
    {
        string street = PromptRequired("Street: ");
        string city = PromptRequired("City: ");
        string state = PromptRequired("State: ");
        string zip = PromptRequired("Zip Code: ");
        return new Address(street, city, state, zip);
    }

    private bool PromptYesNo(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim().Equals("y", StringComparison.OrdinalIgnoreCase) ?? false;
    }
}