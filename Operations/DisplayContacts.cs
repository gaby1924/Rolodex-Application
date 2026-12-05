/*
Name: Gabriela Malaka
Date: 12/02/2026
Assignment: SDC320 LAB PROJECT - WEEK 4
Description: This file contains the code for displaying all contacts alphabetically,
by last name initial, or by group. The contacts are organized into three
groups: Business, Family, and Friends.
*/
public class DisplayContacts : ContactOperation
{
    private readonly DatabaseManager _dbManager;

    public DisplayContacts(DatabaseManager dbManager, string? categoryFilter = null) : base(dbManager)
    {
        _dbManager = dbManager;
        _categoryFilter = categoryFilter;
    }

    // ACCESS SPECIFIER (private): Optional category filter encapsulated inside the class.
    private readonly string? _categoryFilter;
    // ABSTRACTION IMPLEMENTATION: Iterates over abstract Contact references and calls
    // polymorphic DisplayContact() and GetContactCategory() methods at runtime.
    public override void Execute()
    {
        Console.WriteLine("\n--- DISPLAYING CONTACTS ---");
        List<Contact> results = GetFilteredContacts().OrderBy(c => c.LastName).ToList();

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
    //ACCESS SPECIFIERS (private): Filtering logic is internal to DisplayContacts.
    private List<Contact> GetFilteredContacts()
    {
        if (string.IsNullOrWhiteSpace(_categoryFilter))
        {
            return _dbManager.GetAllContacts();
        }

        return _dbManager.GetAllContacts()
            .Where(contact => CategoryMatches(contact, _categoryFilter))
            .ToList();
    }

    private static bool CategoryMatches(Contact contact, string categoryFilter)
    {
        Type contactType = contact.GetType();

        // Use the derived contact category API through reflection, since category is not
        // declared on the base Contact type.
        var categoryMethod = contactType.GetMethod("GetContactCategory");
        if (categoryMethod != null)
        {
            string? category = categoryMethod.Invoke(contact, null)?.ToString();
            if (category != null && category.Equals(categoryFilter, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        foreach (string memberName in new[] { "ContactCategory", "Category", "Group" })
        {
            var property = contactType.GetProperty(memberName);
            if (property != null)
            {
                string? category = property.GetValue(contact)?.ToString();
                if (category != null && category.Equals(categoryFilter, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            var field = contactType.GetField(memberName);
            if (field != null)
            {
                string? category = field.GetValue(contact)?.ToString();
                if (category != null && category.Equals(categoryFilter, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }

        return false;
    }
}