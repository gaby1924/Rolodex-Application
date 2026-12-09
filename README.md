# Rolodex & Contact Management Application

## Project Overview
The **Rolodex & Contact Management Application** is a modular, console-based Object-Oriented Programming (OOP) system built in **C# (.NET 10.0)**. Designed around clean architectural separation, the application enables users to manage personal and professional contacts with persistent **SQLite** storage while demonstrating core OOP principles: **encapsulation**, **inheritance**, **composition**, and **polymorphism**.

---

## Core Architecture & OOP Principles
* **Inheritance:** A base `Contact` class defines shared attributes and behaviors, extended by specialized derived classes (`BusinessContact` and `PersonalContact`) to handle context-specific fields.
* **Composition:** A standalone `Address` class is embedded within `Contact` (*"has-a"* relationship), centralizing physical location data and validation without duplicating code.
* **Encapsulation & Modularity:** Business logic, data models, and user interface concerns are separated into distinct namespaces and directories (`Models`, `Operations`, and `Menu`), keeping each class focused on a single responsibility.
* **Persistent Storage:** Integrates a local SQLite database (`rolodex.db`) to ensure contact records persist across sessions.

---

## Key Features
* **Interactive Console Menu:** Streamlined CLI navigation (`Menu.cs`) for managing contact workflows.
* **Full CRUD Operations:**
  * **Add Contacts:** Create new personal or business records with structured address details.
  * **Display Contacts:** View and filter stored contacts (alphabetically, by last initial, or by contact group).
  * **Update Contacts:** Modify existing contact fields and location information.
  * **Remove Contacts:** Safely delete records from the Rolodex.

---

## Project Structure
```text
Rolodex-Application/
├── Models/                 # Core OOP data models
│   ├── Address.cs          # Composition class for physical addresses
│   ├── Contact.cs          # Base contact class
│   ├── BusinessContact.cs  # Derived class for professional contacts
│   └── PersonalContact.cs  # Derived class for personal contacts
├── Operations/             # Modular CRUD service classes
│   ├── AddContact.cs       # Handles contact creation
│   ├── DisplayContacts.cs  # Handles sorting, filtering, and console output
│   ├── RemoveContact.cs    # Handles contact deletion
│   └── UpdateContact.cs    # Handles record modifications
├── Menu.cs                 # Console UI and menu routing
├── Program.cs              # Application entry point
├── SDC320Lab.csproj        # .NET 10.0 project configuration
└── rolodex.db              # SQLite database file
