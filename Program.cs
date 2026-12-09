/*
Name: Gabriela Malaka
Date: 12/02/2026
Assignment: SDC320 LAB PROJECT - WEEK 5
Description: this is the main program file for the Rolodex/Contact
Management application. This file contains the main program logic
for adding, updating, removing, and displaying contacts.*/
//DISPLAY MENU AND GET USER CHOICE
Menu menu = new Menu();

//Initialize an empty collection of abstract Contact objects
//User-entered BusinessContacts and PersonalContacts are stored here
DatabaseManager dbManager = new DatabaseManager();

bool running = true;
while (running)
{
    menu.DisplayMenu();
    int choice = menu.GetUserChoice();
    //ABSTRACTION & POLYMORPHISM IN ACITON: Each menu selection instantiates a concrete subclass
    // of ContactOperation and runs its overridden Execute() method.
    ContactOperation? operation = choice switch
    {
        1 => new AddContact(dbManager),
        2 => new RemoveContact(dbManager),
        3 => new UpdateContact(dbManager),
        4 => new DisplayContacts(dbManager),
        _ => null
    };
    if (choice == 5)
    {
        Console.WriteLine("\nExiting the Rolodex application. Goodbye!");
        running = false;
    }
    else if (operation != null)
    {
        operation.Execute();
    }
    else
    {
        Console.WriteLine("Invalid choice. Please select a valid option from the menu.");
    }
}