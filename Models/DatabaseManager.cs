/*
Name: Gabriela Malaka
Date: 12/05/2026
Assignment: SDC320L 4.2 Project: Database Interactions
Description: Manages SQLite database initialization, table creation, and full CRUD
(Create, Read, Update, Delete) queries for Contacts and Addresses using System.Data.SQLite
without pre-seeding placeholder records.
*/

using SqliteConnection = System.Data.SQLite.SQLiteConnection;
using SqliteCommand = System.Data.SQLite.SQLiteCommand;
using SqliteDataReader = System.Data.SQLite.SQLiteDataReader;

public class DatabaseManager
{
    // ACCESS SPECIFIER (private): Connection string is encapsulated inside DatabaseManager
    private readonly string _connectionString;

    // CONSTRUCTORS: Overloaded constructors supporting default database file in AppContext.BaseDirectory or a custom path
    public DatabaseManager() : this($"Data Source={Path.Combine(AppContext.BaseDirectory, "rolodex.db")}")
    {
    }

    public DatabaseManager(string connectionString)
    {
        _connectionString = connectionString;
        InitializeDatabase();
    }

    // ACCESS SPECIFIER (private): Creates empty normalized Addresses and Contacts tables if missing
    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        string createAddressesSql = @"
            CREATE TABLE IF NOT EXISTS Addresses (
                AddressId INTEGER PRIMARY KEY AUTOINCREMENT,
                Street TEXT NOT NULL,
                City TEXT NOT NULL,
                State TEXT NOT NULL,
                ZipCode TEXT NOT NULL
            );";

        string createContactsSql = @"
            CREATE TABLE IF NOT EXISTS Contacts (
                ContactId INTEGER PRIMARY KEY AUTOINCREMENT,
                ContactType TEXT NOT NULL,
                FirstName TEXT NOT NULL,
                LastName TEXT NOT NULL,
                Email TEXT NOT NULL,
                PhoneNumber TEXT NOT NULL,
                CompanyName TEXT,
                JobTitle TEXT,
                Relationship TEXT,
                Birthday TEXT,
                AddressId INTEGER NOT NULL,
                FOREIGN KEY (AddressId) REFERENCES Addresses(AddressId) ON DELETE CASCADE
            );";

        using (var cmd1 = new SqliteCommand(createAddressesSql, connection))
            cmd1.ExecuteNonQuery();

        using (var cmd2 = new SqliteCommand(createContactsSql, connection))
            cmd2.ExecuteNonQuery();
    }

    // CREATE: Inserts Address first, retrieves connection.LastInsertRowId, then inserts Contact inside a transaction
    public void AddContact(Contact contact)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var transaction = connection.BeginTransaction();
        try
        {
            string insertAddressSql = @"
                INSERT INTO Addresses (Street, City, State, ZipCode)
                VALUES (@Street, @City, @State, @ZipCode);";

            using (var addrCmd = new SqliteCommand(insertAddressSql, connection, transaction))
            {
                addrCmd.Parameters.AddWithValue("@Street", contact.ContactAddress.Street);
                addrCmd.Parameters.AddWithValue("@City", contact.ContactAddress.City);
                addrCmd.Parameters.AddWithValue("@State", contact.ContactAddress.State);
                addrCmd.Parameters.AddWithValue("@ZipCode", contact.ContactAddress.ZipCode);
                addrCmd.ExecuteNonQuery();
            }

            // System.Data.SQLite exposes LastInsertRowId directly on the open SQLiteConnection
            long addressId = connection.LastInsertRowId;

            string insertContactSql = @"
                INSERT INTO Contacts (ContactType, FirstName, LastName, Email, PhoneNumber, CompanyName, JobTitle, Relationship, Birthday, AddressId)
                VALUES (@ContactType, @FirstName, @LastName, @Email, @PhoneNumber, @CompanyName, @JobTitle, @Relationship, @Birthday, @AddressId);";

            using (var contactCmd = new SqliteCommand(insertContactSql, connection, transaction))
            {
                contactCmd.Parameters.AddWithValue("@ContactType", contact.GetContactCategory());
                contactCmd.Parameters.AddWithValue("@FirstName", contact.FirstName);
                contactCmd.Parameters.AddWithValue("@LastName", contact.LastName);
                contactCmd.Parameters.AddWithValue("@Email", contact.Email);
                contactCmd.Parameters.AddWithValue("@PhoneNumber", contact.PhoneNumber);
                contactCmd.Parameters.AddWithValue("@AddressId", addressId);

                if (contact is BusinessContact biz)
                {
                    contactCmd.Parameters.AddWithValue("@CompanyName", biz.CompanyName);
                    contactCmd.Parameters.AddWithValue("@JobTitle", biz.JobTitle);
                    contactCmd.Parameters.AddWithValue("@Relationship", DBNull.Value);
                    contactCmd.Parameters.AddWithValue("@Birthday", DBNull.Value);
                }
                else if (contact is PersonalContact per)
                {
                    contactCmd.Parameters.AddWithValue("@CompanyName", DBNull.Value);
                    contactCmd.Parameters.AddWithValue("@JobTitle", DBNull.Value);
                    contactCmd.Parameters.AddWithValue("@Relationship", per.Relationship);
                    contactCmd.Parameters.AddWithValue("@Birthday", per.Birthday);
                }
                else
                {
                    throw new InvalidOperationException($"Unsupported contact type: {contact.GetType().Name}");
                }

                contactCmd.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            Console.WriteLine($"Database Error while saving contact: {ex.Message}");
            throw;
        }
    }

    // READ: Retrieves all contacts joined with their Address records (optionally filtered by last name initial)
    public List<Contact> GetAllContacts(string? lastNameInitial = null)
    {
        List<Contact> results = new List<Contact>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = @"
            SELECT c.ContactId, c.ContactType, c.FirstName, c.LastName, c.Email, c.PhoneNumber,
                   c.CompanyName, c.JobTitle, c.Relationship, c.Birthday,
                   a.AddressId, a.Street, a.City, a.State, a.ZipCode
            FROM Contacts c
            INNER JOIN Addresses a ON c.AddressId = a.AddressId";

        if (!string.IsNullOrWhiteSpace(lastNameInitial))
        {
            sql += " WHERE c.LastName LIKE @Initial";
        }
        sql += " ORDER BY c.LastName ASC, c.FirstName ASC;";

        using var cmd = new SqliteCommand(sql, connection);
        if (!string.IsNullOrWhiteSpace(lastNameInitial))
        {
            cmd.Parameters.AddWithValue("@Initial", $"{lastNameInitial.Trim()}%");
        }

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            results.Add(MapReaderToContact(reader));
        }
        return results;
    }

    // READ (Single): Retrieves a specific contact and its linked Address by ContactId
    public Contact? GetContactById(int contactId)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        string sql = @"
            SELECT c.ContactId, c.ContactType, c.FirstName, c.LastName, c.Email, c.PhoneNumber,
                   c.CompanyName, c.JobTitle, c.Relationship, c.Birthday,
                   a.AddressId, a.Street, a.City, a.State, a.ZipCode
            FROM Contacts c
            INNER JOIN Addresses a ON c.AddressId = a.AddressId
            WHERE c.ContactId = @ContactId;";

        using var cmd = new SqliteCommand(sql, connection);
        cmd.Parameters.AddWithValue("@ContactId", contactId);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapReaderToContact(reader) : null;
    }

    // UPDATE: Updates both Contacts and linked Addresses tables in SQLite inside a transaction
    public bool UpdateContact(Contact contact)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var transaction = connection.BeginTransaction();
        try
        {
            string updateAddressSql = @"
                UPDATE Addresses
                SET Street = @Street, City = @City, State = @State, ZipCode = @ZipCode
                WHERE AddressId = @AddressId;";

            using (var addrCmd = new SqliteCommand(updateAddressSql, connection, transaction))
            {
                addrCmd.Parameters.AddWithValue("@Street", contact.ContactAddress.Street);
                addrCmd.Parameters.AddWithValue("@City", contact.ContactAddress.City);
                addrCmd.Parameters.AddWithValue("@State", contact.ContactAddress.State);
                addrCmd.Parameters.AddWithValue("@ZipCode", contact.ContactAddress.ZipCode);
                addrCmd.Parameters.AddWithValue("@AddressId", contact.ContactAddress.AddressId);
                addrCmd.ExecuteNonQuery();
            }

            string updateContactSql = @"
                UPDATE Contacts
                SET FirstName = @FirstName, LastName = @LastName, Email = @Email, PhoneNumber = @PhoneNumber,
                    CompanyName = @CompanyName, JobTitle = @JobTitle, Relationship = @Relationship, Birthday = @Birthday
                WHERE ContactId = @ContactId;";

            int rowsAffected;
            using (var contactCmd = new SqliteCommand(updateContactSql, connection, transaction))
            {
                contactCmd.Parameters.AddWithValue("@FirstName", contact.FirstName);
                contactCmd.Parameters.AddWithValue("@LastName", contact.LastName);
                contactCmd.Parameters.AddWithValue("@Email", contact.Email);
                contactCmd.Parameters.AddWithValue("@PhoneNumber", contact.PhoneNumber);
                contactCmd.Parameters.AddWithValue("@ContactId", contact.ContactId);

                if (contact is BusinessContact biz)
                {
                    contactCmd.Parameters.AddWithValue("@CompanyName", biz.CompanyName);
                    contactCmd.Parameters.AddWithValue("@JobTitle", biz.JobTitle);
                    contactCmd.Parameters.AddWithValue("@Relationship", DBNull.Value);
                    contactCmd.Parameters.AddWithValue("@Birthday", DBNull.Value);
                }
                else if (contact is PersonalContact per)
                {
                    contactCmd.Parameters.AddWithValue("@CompanyName", DBNull.Value);
                    contactCmd.Parameters.AddWithValue("@JobTitle", DBNull.Value);
                    contactCmd.Parameters.AddWithValue("@Relationship", per.Relationship);
                    contactCmd.Parameters.AddWithValue("@Birthday", per.Birthday);
                }

                rowsAffected = contactCmd.ExecuteNonQuery();
            }

            transaction.Commit();
            return rowsAffected > 0;
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            Console.WriteLine($"Database Error while updating contact: {ex.Message}");
            throw;
        }
    }

    // DELETE: Deletes a contact and its associated address record from SQLite
    public bool DeleteContact(int contactId)
    {
        Contact? existing = GetContactById(contactId);
        if (existing == null) return false;

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var transaction = connection.BeginTransaction();
        try
        {
            using (var delContact = new SqliteCommand("DELETE FROM Contacts WHERE ContactId = @Id;", connection, transaction))
            {
                delContact.Parameters.AddWithValue("@Id", contactId);
                delContact.ExecuteNonQuery();
            }

            using (var delAddr = new SqliteCommand("DELETE FROM Addresses WHERE AddressId = @AddrId;", connection, transaction))
            {
                delAddr.Parameters.AddWithValue("@AddrId", existing.ContactAddress.AddressId);
                delAddr.ExecuteNonQuery();
            }

            transaction.Commit();
            return true;
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            Console.WriteLine($"Database Error while deleting contact: {ex.Message}");
            throw;
        }
    }

    // ACCESS SPECIFIER (private): Hydrates concrete BusinessContact or PersonalContact from SQLite row
    private Contact MapReaderToContact(SqliteDataReader reader)
    {
        int contactId = reader.GetInt32(0);
        string type = reader.GetString(1);
        string first = reader.GetString(2);
        string last = reader.GetString(3);
        string email = reader.GetString(4);
        string phone = reader.GetString(5);

        Address address = new Address(
            reader.GetInt32(10),
            reader.GetString(11),
            reader.GetString(12),
            reader.GetString(13),
            reader.GetString(14)
        );

        if (type.StartsWith("BUSINESS", StringComparison.OrdinalIgnoreCase))
        {
            string company = reader.IsDBNull(6) ? "N/A" : reader.GetString(6);
            string title = reader.IsDBNull(7) ? "N/A" : reader.GetString(7);
            return new BusinessContact(contactId, first, last, email, phone, address, company, title);
        }
        else
        {
            string relation = reader.IsDBNull(8) ? "Friend" : reader.GetString(8);
            string bday = reader.IsDBNull(9) ? "N/A" : reader.GetString(9);
            return new PersonalContact(contactId, first, last, email, phone, address, relation, bday);
        }
    }
}