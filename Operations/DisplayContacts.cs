/*
Name: Gabriela Malaka
Date: 12/05/2026
Assignment: SDC320L 4.2 Project: Database Interactions
Description: Displays contacts stored in the SQLite database alphabetically,
filtered by last name initial, filtered by group (Business, Family, or Friends),
or individually by Contact ID.
*/

public class DisplayContacts : ContactOperation
{
    // ACCESS SPECIFIER (private): Optional pre-set category filter encapsulated inside DisplayContacts
    private readonly string? _categoryFilter;
    private readonly DatabaseManager _dbManager;

    // CONSTRUCTORS: Overloaded constructors allowing default interactive display or pre-filtered display
    public DisplayContacts(DatabaseManager dbManager) : this(dbManager, null)
    {
    }

    public DisplayContacts(DatabaseManager dbManager, string? categoryFilter) : base(dbManager)
    {
        _dbManager = dbManager;
        _categoryFilter = categoryFilter;
    }

    // ABSTRACTION IMPLEMENTATION: Queries SQLite via inherited protected DbManager
    // and invokes polymorphic DisplayContact() and GetContactCategory() methods at runtime.
    public override void Execute()
    {
        Console.WriteLine("\n--- DISPLAY CONTACTS ---");

        // If a category filter was passed into the constructor, apply it directly
        if (!string.IsNullOrWhiteSpace(_categoryFilter))
        {
            PrintContacts(FilterByGroup(_dbManager.GetAllContacts(), _categoryFilter));
            return;
        }

        Console.WriteLine("1. All contacts (alphabetically by last name)");
        Console.WriteLine("2. Filter by last name initial");
        Console.WriteLine("3. Filter by group (Business, Family, or Friends)");
        Console.WriteLine("4. View single contact by ID");
        string choice = PromptRequired("Select display option (1-4): ");

        switch (choice)
        {
            case "1":
                PrintContacts(_dbManager.GetAllContacts());
                break;

            case "2":
                string initial = PromptRequired("Enter starting letter of last name: ");
                PrintContacts(_dbManager.GetAllContacts(initial));
                break;

            case "3":
                DisplayByGroup();
                break;

            case "4":
                DisplayById();
                break;

            default:
                Console.WriteLine("Invalid display option selected.");
                break;
        }
    }

    // ACCESS SPECIFIER (private): Encapsulates group selection (Business, Family, Friends)
    private void DisplayByGroup()
    {
        Console.WriteLine("\nSelect Group:");
        Console.WriteLine("1. Business");
        Console.WriteLine("2. Family");
        Console.WriteLine("3. Friends");
        string groupChoice = PromptRequired("Enter group choice (1-3): ");

        string? selectedGroup = groupChoice switch
        {
            "1" => "Business",
            "2" => "Family",
            "3" => "Friend",
            _ => null
        };

        if (selectedGroup == null)
        {
            Console.WriteLine("Invalid group selection.");
            return;
        }

        List<Contact> filtered = FilterByGroup(_dbManager.GetAllContacts(), selectedGroup);
        PrintContacts(filtered);
    }

    // ACCESS SPECIFIER (private): Encapsulates single-contact lookup by database ID
    private void DisplayById()
    {
        string idInput = PromptRequired("Enter Contact ID: ");
        if (!int.TryParse(idInput, out int id))
        {
            Console.WriteLine("Invalid Contact ID.");
            return;
        }
        Contact? contact = _dbManager.GetContactById(id);

        if (contact == null)
        {
            Console.WriteLine($"No contact found with ID #{id}.");
            return;
        }

        Console.WriteLine("---------------------------------------");
        contact.DisplayContact();
        Console.WriteLine("---------------------------------------");
    }

    // ACCESS SPECIFIER (private): Filters contacts into Business, Family, or Friends groups
    // using polymorphic GetContactCategory() and PersonalContact.Relationship without reflection.
    private static List<Contact> FilterByGroup(List<Contact> contacts, string group)
    {
        if (group.StartsWith("Business", StringComparison.OrdinalIgnoreCase))
        {
            return contacts
                .Where(c => c.GetContactCategory().StartsWith("BUSINESS", StringComparison.OrdinalIgnoreCase))
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .ToList();
        }

        // Matches "Family" or "Friend" / "Friends" against PersonalContact.Relationship
        string normalizedRelation = group.TrimEnd('s', 'S');
        return contacts
            .OfType<PersonalContact>()
            .Where(p => p.Relationship.Equals(normalizedRelation, StringComparison.OrdinalIgnoreCase))
            .Cast<Contact>()
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .ToList();
    }

    // ACCESS SPECIFIER (private): Shared output formatter for displaying a list of Contact objects
    private static void PrintContacts(List<Contact> results)
    {
        if (results.Count == 0)
        {
            Console.WriteLine("No matching contacts found.");
            return;
        }

        foreach (Contact contact in results)
        {
            Console.WriteLine("---------------------------------------");
            contact.DisplayContact();
        }
        Console.WriteLine("---------------------------------------");
    }
}