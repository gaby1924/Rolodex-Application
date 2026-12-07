/*
Name: Gabriela Malaka
Date: 12/05/2026
Assignment: SDC320L 4.2 Project: Database Interactions
Description: Derived operation class responsible for collecting contact details
and saving new BusinessContact or PersonalContact records to the SQLite database.
*/

public class AddContact : ContactOperation
{
    private readonly DatabaseManager dbManager;

    public AddContact(DatabaseManager dbManager) : base(dbManager)
    {
        this.dbManager = dbManager;
    }

    public override void Execute()
    {
        Console.WriteLine("\n--- ADD NEW CONTACT TO DATABASE ---");
        Console.WriteLine("1. Business Contact");
        Console.WriteLine("2. Personal Contact");
        string typeChoice = PromptRequired("Select contact type (1-2): ");

        string firstName = PromptRequired("First Name: ");
        string lastName = PromptRequired("Last Name: ");
        string email = PromptRequired("Email: ");
        string phone = PromptRequired("Phone Number: ");

        Console.WriteLine("Enter Physical Address:");
        Address address = new Address(
            PromptRequired("  Street: "),
            PromptRequired("  City: "),
            PromptRequired("  State: "),
            PromptRequired("  Zip Code: ")
        );

        if (typeChoice == "1")
        {
            string company = PromptRequired("Company Name: ");
            string title = PromptRequired("Job Title: ");
            Contact newBiz = new BusinessContact(firstName, lastName, email, phone, address, company, title);
            dbManager.AddContact(newBiz);
            Console.WriteLine("Business contact saved successfully.");
        }
        else if (typeChoice == "2")
        {
            string relation = PromptRequired("Relationship (Family or Friend): ");
            string birthday = PromptRequired("Birthday (MM/DD/YYYY): ");
            Contact newPersonal = new PersonalContact(firstName, lastName, email, phone, address, relation, birthday);
            dbManager.AddContact(newPersonal);
            Console.WriteLine("Personal contact saved successfully.");
        }
        else
        {
            Console.WriteLine("Invalid contact type selected. Operation cancelled.");
        }
    }
}