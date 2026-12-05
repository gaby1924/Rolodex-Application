/*
Name: Gabriela Malaka
Date: 12/05/2026
Assignment: SDC320L 4.2 Project: Database Interactions
Description: Derived class for business contacts persisted in SQLite.
Demonstrates inheritance, constructor overloading/chaining, and abstract overrides.
*/

public class BusinessContact : Contact
{
    public string CompanyName { get; set; }
    public string JobTitle { get; set; }

    public BusinessContact() : base()
    {
        CompanyName = "Independent";
        JobTitle = "N/A";
    }

    public BusinessContact(string firstName, string lastName, string phoneNumber, string companyName)
        : base(firstName, lastName, phoneNumber)
    {
        CompanyName = companyName;
        JobTitle = "Staff";
    }

    public BusinessContact(string firstName, string lastName, string email, string phoneNumber,
        Address contactAddress, string companyName, string jobTitle)
        : this(0, firstName, lastName, email, phoneNumber, contactAddress, companyName, jobTitle)
    {
    }

    public BusinessContact(int contactId, string firstName, string lastName, string email, string phoneNumber,
        Address contactAddress, string companyName, string jobTitle)
        : base(contactId, firstName, lastName, email, phoneNumber, contactAddress)
    {
        CompanyName = companyName;
        JobTitle = jobTitle;
    }

    public override string GetContactCategory() => "BUSINESS";

    protected override string GetSpecificDetails()
    {
        return $"Company: {CompanyName}\nTitle:   {JobTitle}";
    }

    public override void UpdateSpecificDetails()
    {
        Console.Write($"New Company Name (current: {CompanyName}): ");
        string? company = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(company)) CompanyName = company.Trim();

        Console.Write($"New Job Title (current: {JobTitle}): ");
        string? title = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(title)) JobTitle = title.Trim();
    }
}