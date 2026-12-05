/*
Name: Gabriela Malaka
Date: 12/05/2026
Assignment: SDC320L 4.2 Project: Database Interactions
Description: Derived class for personal contacts persisted in SQLite.
Demonstrates inheritance, constructor overloading/chaining, and abstract overrides.
*/

public class PersonalContact : Contact
{
    public string Relationship { get; set; }
    public string Birthday { get; set; }

    public PersonalContact() : base()
    {
        Relationship = "Friend";
        Birthday = "N/A";
    }

    public PersonalContact(string firstName, string lastName, string phoneNumber, string relationship)
        : base(firstName, lastName, phoneNumber)
    {
        Relationship = relationship;
        Birthday = "N/A";
    }

    public PersonalContact(string firstName, string lastName, string email, string phoneNumber,
        Address contactAddress, string relationship, string birthday)
        : this(0, firstName, lastName, email, phoneNumber, contactAddress, relationship, birthday)
    {
    }

    public PersonalContact(int contactId, string firstName, string lastName, string email, string phoneNumber,
        Address contactAddress, string relationship, string birthday)
        : base(contactId, firstName, lastName, email, phoneNumber, contactAddress)
    {
        Relationship = relationship;
        Birthday = birthday;
    }

    public override string GetContactCategory() => "PERSONAL";

    protected override string GetSpecificDetails()
    {
        return $"Relation: {Relationship}\nBirthday: {Birthday}";
    }

    public override void UpdateSpecificDetails()
    {
        Console.Write($"New Relationship (current: {Relationship}): ");
        string? relation = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(relation)) Relationship = relation.Trim();

        Console.Write($"New Birthday MM/DD/YYYY (current: {Birthday}): ");
        string? bday = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(bday)) Birthday = bday.Trim();
    }
}