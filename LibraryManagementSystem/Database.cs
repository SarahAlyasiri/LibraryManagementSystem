using System;
using System.Data.SqlClient;
using System.Collections.Generic; //behövs för List<Book>


//klass för databasekoppling
public class Database
{
    //connection string för att ansluta till SQL servr
    private string connectionString = "Server=LAPTOP-T137E9EM\\SQLEXPRESS01;Database=LibraryDB;Trusted_Connection=True;";
    
    //Metod för att testa anslutningen
    public void TestConnection()
    {
        using (SqlConnection conn = new SqlConnection(connectionString)) //det är inget fel programmet bara rekommenderar ett nyare biblitek
        {
            conn.Open(); //öppnar anslutningen
            Console.WriteLine("Anslutningen fungerar!");
        }
    }
    //metod för att inloggmimg mot databasen
    public bool ValidateLogin(string username , string password)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            string query = "SELECT COUNT(*) From Users WHERE Username = @u AND PasswordHash = @p";

            using(SqlCommand cmd = new SqlCommand(query , conn))
            {
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                int count = (int)cmd.ExecuteScalar();
                return count > 0; // true=login ok, false=fel användarnamn
            }
        }
    }
    // Metod som hämtar alla böcker från databasen 

    public List<Book> GetAllBooks()
    {
        // Lista där alla böcker ska lagras
        List<Book> books = new List<Book>();

        // SQL-fråga som hämtar alla kolumner från tabellen "Books"
        string sql = "SELECT Id, Title, Author, ISBN, Available FROM Books";

        // Skapar en anslutning till databasen
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open(); // öppnar anslutningen

            // Skapar ett SQL-kommando med vår SELECT-fråga
            SqlCommand cmd = new SqlCommand(sql, conn);

            // Läser raderna som kommer tillbaka från databasen
            SqlDataReader reader = cmd.ExecuteReader();

            // Loopar igenom varje rad (bok) i resultatet
            while (reader.Read())
            {
                // Skapar nytt bok objekt
                Book b = new Book();

                // Hämtar kolumnerna en efter en
                b.Id = reader.GetInt32(0);        // hämtar Id
                b.Title = reader.GetString(1);    // hämtar titel
                b.Author = reader.GetString(2);   // hämtar författare
                b.ISBN = reader.GetString(3);     // hämtar ISBN
                b.Available = reader.GetBoolean(4); // hämtar tillgänglighet

                // Lägger till boken i listan
                books.Add(b);
            }
        }

        // Returnerar listan med alla böcker
        return books;
    }
    public bool LoanBook(int userId, int bookId)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            // steg 1: kontrollera om boken finns och är tillgänglig
            string checkSql = "SELECT Available FROM Books WHERE Id = @id";

            using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
            {
                checkCmd.Parameters.AddWithValue("@id", bookId);

                object result = checkCmd.ExecuteScalar();

                if (result == null)
                    return false; // boken finns inte

                bool available = (bool)result;

                if (!available)
                    return false; // boken är redan utlånad
            }

            // steg 2: lägg till rad i Loans-tabellen
            string insertSql = "INSERT INTO Loans (UserId, BookId, LoanDate) VALUES (@u, @b, @d)";

            using (SqlCommand insertCmd = new SqlCommand(insertSql, conn))
            {
                insertCmd.Parameters.AddWithValue("@u", userId);
                insertCmd.Parameters.AddWithValue("@b", bookId);
                insertCmd.Parameters.AddWithValue("@d", DateTime.Now);

                insertCmd.ExecuteNonQuery();
            }

            // steg 3: uppdatera Available = 0
            string updateSql = "UPDATE Books SET Available = 0 WHERE Id = @id";

            using (SqlCommand updateCmd = new SqlCommand(updateSql, conn))
            {
                updateCmd.Parameters.AddWithValue("@id", bookId);
                updateCmd.ExecuteNonQuery();
            }

            return true;
        }
    }
    //ny metod lämna tillbaka bok
    public bool ReturnBook(int bookId)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            // steg1 kontrollera om boken finns och är utlånad
            string checkSql = "SELECT Available FROM Books WHERE Id = @id";

            using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
            {
                checkCmd.Parameters.AddWithValue("@id", bookId);

                object result = checkCmd.ExecuteScalar();

                if (result == null)
                    return false; // boken finns inte

                bool available = (bool)result;

                if (available)
                    return false; // boken är redan tillbaka
            }

            // steg2 radera lånet (senaste lånet)
            string deleteSql = "DELETE FROM Loans WHERE BookId = @id";

            using (SqlCommand deleteCmd = new SqlCommand(deleteSql, conn))
            {
                deleteCmd.Parameters.AddWithValue("@id", bookId);
                deleteCmd.ExecuteNonQuery();
            }

            // steg3 uppdatera boken till Available = 1
            string updateSql = "UPDATE Books SET Available = 1 WHERE Id = @id";

            using (SqlCommand updateCmd = new SqlCommand(updateSql, conn))
            {
                updateCmd.Parameters.AddWithValue("@id", bookId);
                updateCmd.ExecuteNonQuery();
            }

            return true;
        }
    }
    // ny metod lägga till en bok (används av admin)
    public bool AddBook(string title, string author, string isbn)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            // SQL sats som lägger ny bok
            string sql = "INSERT INTO Books (Title, Author, ISBN, Available) VALUES (@t, @a, @i, 1)";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                // skickar in värdena till SQL-frågan
                cmd.Parameters.AddWithValue("@t", title);
                cmd.Parameters.AddWithValue("@a", author);
                cmd.Parameters.AddWithValue("@i", isbn);

                // ExecuteNonQuery returnerar hur många rader som påverkades
                int rows = cmd.ExecuteNonQuery();

                // om minst en rad lades till true
                return rows > 0;
            }
        }
    }
    // ny metod ta bort en bok endast admin
    public bool DeleteBook(int bookId)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            // steg1 kolla om boken finns
            string checkSql = "SELECT COUNT(*) FROM Books WHERE Id = @id";

            using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
            {
                checkCmd.Parameters.AddWithValue("@id", bookId);

                int count = (int)checkCmd.ExecuteScalar();

                if (count == 0)
                    return false; // boken finns inte
            }
           
            // steg2 ta bort boken från databasen
            string deleteSql = "DELETE FROM Books WHERE Id = @id";

            using (SqlCommand deleteCmd = new SqlCommand(deleteSql, conn))
            {
                deleteCmd.Parameters.AddWithValue("@id", bookId);

                int rows = deleteCmd.ExecuteNonQuery();

                return rows > 0; // true om boken raderats
            }
        }
    }
    // metod för att uppdatera bokinfo
    public bool UpdateBook(int bookId, string fieldChoice, string newValue)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            string column = "";

            // bestäm vilken kolumn som ska uppdateras
            if (fieldChoice == "1")
                column = "Title";
            else if (fieldChoice == "2")
                column = "Author";
            else if (fieldChoice == "3")
                column = "ISBN";
            else
                return false; // fel val

            // SQL för att uppdatera vald kolumn
            string sql = $"UPDATE Books SET {column} = @value WHERE Id = @id";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@value", newValue);
                cmd.Parameters.AddWithValue("@id", bookId);

                int rows = cmd.ExecuteNonQuery();
                return rows > 0; // true om boken ändrades
            }
        }
    }
    // metod som söker böcker i databasen
    public List<Book> SearchBooks(string keyword)
    {
        List<Book> books = new List<Book>();

        string sql = "SELECT Id, Title, Author, ISBN, Available FROM Books " +
             "WHERE Title LIKE @key OR Author LIKE @key OR ISBN LIKE @key"; // här söker jag i databasen efter böcker som matchar det användaren skriver in



        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Book b = new Book();
                b.Id = reader.GetInt32(0);
                b.Title = reader.GetString(1);
                b.Author = reader.GetString(2);
                b.ISBN = reader.GetString(3);
                b.Available = reader.GetBoolean(4);

                books.Add(b);
            }
        }

        return books;
    }
    // metod för att registrera ny användare
    static void RegisterUser()
    {
        Console.Clear();
        Console.WriteLine("=== Registrera ny användare ===");

        // be användaren skriva in info
        Console.Write("Användarnamn: ");
        string username = Console.ReadLine();

        Console.Write("Lösenord: ");
        string password = Console.ReadLine();

        Console.Write("Fullständigt namn: ");
        string fullName = Console.ReadLine();

        // enkel standard-roll = "User"
        string role = "User";

        // skapa databas-objekt
        Database db = new Database();

        // anropa metod som försöker spara användaren i databasen
        bool success = db.InsertUser(username, password, fullName, role);

        if (success)
        {
            Console.WriteLine("Användare registrerad! Du kan nu logga in.");
        }
        else
        {
            Console.WriteLine("Kunde inte registrera användare.");
            Console.WriteLine("Kanske är användarnamnet redan upptaget?");
        }

        Console.WriteLine("Tryck Enter för att återgå till huvudmenyn...");
        Console.ReadLine();
    }
    // metod för att lägga till användare i databasen
    public bool InsertUser(string username, string password, string fullName, string role)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            string sql = "INSERT INTO Users (Username, PasswordHash, FullName, Role) VALUES (@u, @p, @f, @r)";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                cmd.Parameters.AddWithValue("@f", fullName);
                cmd.Parameters.AddWithValue("@r", role);

                try
                {
                    cmd.ExecuteNonQuery();
                    return true;  // lyckades!
                }
                catch
                {
                    return false; // misslyckades tex användarnamn finns redan
                }
            }
        }
    }

}



