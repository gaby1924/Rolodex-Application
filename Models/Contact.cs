/*
Name: Gabriela Malaka
Date: 12/02/2026
Assignment: SDC320 LAB PROJECT - WEEK 5
Description: Base Contact class containing shared attributes for all 
contact types. Demonstrates composition via the Address property.
*/
//BASE CLASS FOR ALL CONTACT TYPES
public abstract class Contact : IDisplayable
{
    public int ContactId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public string Email { get; set; }
    public string PhoneNumber { get; set; }

    //DEMONSTRATING COMPOSITION: Contact HAS AN Address
    public Address ContactAddress { get; set; }

    //CONSTRUCTOR FOR INITIALIZING CONTACT OBJECTS
    // ACCESS SPECIFIER (protected): Base constructors accessible only to derived contact classes
    protected Contact() : this(0, "Unknown", "Contact", "N/A", "000-000-0000", new Address(0, "Unknown Street", "Unknown City", "Unknown State", "00000"))
    {
    }

    protected Contact(string firstName, string lastName, string phoneNumber)
        : this(0, firstName, lastName, "N/A", phoneNumber, new Address(0, "Unknown Street", "Unknown City", "Unknown State", "00000"))
    {
    }

    protected Contact(string firstName, string lastName, string email, string phoneNumber, Address contactAddress)
        : this(0, firstName, lastName, email, phoneNumber, contactAddress ?? new Address(0, "Unknown Street", "Unknown City", "Unknown State", "00000"))
    {
    }

    protected Contact(int contactId, string firstName, string lastName, string email, string phoneNumber, Address contactAddress)
    {
        ContactId = contactId;
        FirstName = firstName;
        LastName = lastName;
        Email = ValidateEmail(email);
        PhoneNumber = phoneNumber;
        ContactAddress = contactAddress ?? new Address(0, "Unknown Street", "Unknown City", "Unknown State", "00000");
    }

    // ABSTRACTION: Subclasses must define their category, detail formatting, and update prompts
    public abstract string GetContactCategory();
    protected abstract string GetSpecificDetails();
    public abstract void UpdateSpecificDetails();

    // ACCESS SPECIFIER (private): Internal validation encapsulated within Contact
    private string ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
        {
            return "No valid email provided";
        }
        return email.Trim();
    }

    public virtual void DisplayContact()
    {
        Console.WriteLine($"ID: #{ContactId} | [{GetContactCategory()}] {FirstName} {LastName}");
        Console.WriteLine($"Email:   {Email}");
        Console.WriteLine($"Phone:   {PhoneNumber}");
        Console.WriteLine($"Address: {ContactAddress}");
        Console.WriteLine(GetSpecificDetails());
    }
}