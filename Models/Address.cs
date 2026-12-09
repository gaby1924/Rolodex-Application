/*
Name: Gabriela Malaka
Date: 12/02/2026
Assignment: SDC320 LAB PROJECT - WEEK 5
Description: This file represents a physical address. Used to demonstrate 
composition within the Contact class hierarchy.
*/
//CLASS REPRESENTING A PHYSICAL ADDRESS
public class Address
{
    public int AddressId { get; set; }
    public string Street { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string ZipCode { get; set; }

    // Overloaded constructors with chaining (: this)
    public Address() : this(0, "N/A", "Unknown", "N/A", "00000")
    {
    }

    public Address(string street, string city, string state, string zipCode)
        : this(0, street, city, state, zipCode)
    {
    }

    public Address(int addressId, string street, string city, string state, string zipCode)
    {
        AddressId = addressId;
        Street = FormatField(street, "N/A");
        City = FormatField(city, "Unknown");
        State = FormatField(state, "N/A");
        ZipCode = FormatField(zipCode, "00000");
    }

    // ACCESS SPECIFIER (private): Internal helper for sanitizing blank fields
    private string FormatField(string value, string fallback)
    {
        return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
    }

    public override string ToString()
    {
        return $"{Street}, {City}, {State} {ZipCode}";
    }
}