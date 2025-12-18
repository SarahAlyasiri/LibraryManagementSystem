using System; //behövs för Console commandon
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Xml.Serialization; // behövs för List<Book>


//detta är huvudprogrammet som startar applikationen
//här testar jag också SQL-anslutningen genom att anropa Database.TestConnection().
class Program
{
    // flagga som säger om inloggad användare är admin eller inte
    static bool isAdmin = false;

    static void Main(String[] args)
    {
        Console.WriteLine("Välkommen till Biblioteketssystemet!"); //enkel start text

        Database db = new Database(); //skapar ett databaskopplings objekt
        db.TestConnection(); //testar anslutningen till SQL server

        Console.WriteLine("Tryck valfri tangent för att fortsätta...");
        Console.ReadLine(); //väntar på knapptryck innan huvud meny visas

        //kör huvudmenyn
        ShowMainMenu();
    }

    //huvud meny
    static void ShowMainMenu()
    {
        while (true) //kör meny tills användare väljer att avsluta
        {
            Console.Clear(); //rensar skärmen så menyn visas tydlig

            Console.WriteLine("===== HUVUD MENY =====");
            Console.WriteLine("1.Logga in");
            Console.WriteLine("2.Registera ny användare"); //ny meny val
            Console.WriteLine("3.Avsluta programmet");
            Console.WriteLine("======================");
            Console.Write("Välj ett alternativ!");

            string choice = Console.ReadLine(); //läser användarensval

            if (choice == "1")
            {
                Login(); //går till inlogning funktion
            }
            else if (choice == "2")
            {
                RegisterUser(); //ny metod för registering
            }
            else if (choice == "3")
                {
                    Console.WriteLine("Programmet avslutas...");
                    break; //avsluter while loopen och stänger programmet
            }
            else
            {
                Console.WriteLine("Ogiltig val. Försök igen!");
                Console.ReadKey(); //väntar knapp tryck för att innan menyn visas igen
            }
        }
    }

    //inloggning kopplad till SQL
    static void Login()
    {
        Console.Clear();
        Console.WriteLine("=== Inloggning ===");

        Console.Write("Användar namn: ");
        string username = Console.ReadLine();

        Console.Write("Lösenord: ");
        string password = Console.ReadLine();

        Database db = new Database();

        bool isValid = db.ValidateLogin(username, password);

        if (isValid)
        {
            Console.WriteLine("Inloggning lyckades!");

            //kolla om användaren är admin
            if (username == "admin")
                isAdmin = true;
            else
                isAdmin = false;

            Console.ReadKey(); //väntar innan nästa meny

            //kör menyn efter inloggning
            LoggedInMenu();
        }
        else
        {
            Console.WriteLine("Fel användarnamn eller lösenord!");
            Console.ReadKey();
        }
    }

    // meny efter inloggning
    static void LoggedInMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("==== INLOGGAD MENY ====");
            Console.WriteLine("1. Visa alla böcker");
            Console.WriteLine("2. Låna bok");
            Console.WriteLine("3. Lämna tillbaka bok");
            Console.WriteLine("4. Logga ut");
            Console.WriteLine("5.Lägg till bok (endast admin)");
            Console.WriteLine("6. Ta bort bok (endast admin)");
            Console.WriteLine("7. Uppdatera bok (endast admin)");
            Console.WriteLine("8. Sök bok");
            Console.WriteLine("9.Sortera böcker");
            Console.WriteLine("========================");
            Console.Write("Välj ett alternativ: ");

            string choice = Console.ReadLine();

            //Alternativ1 visa alla böcker
            if (choice == "1")
            {
                ShowAllBooks(); //kör en metod som visar böcker
            }

            //låna bok kod
            else if (choice == "2")
            {
                Console.Clear();
                Console.WriteLine("=== Låna bok ===");

                // ber användaren skriva in bok-ID
                Console.Write("Ange bok-ID att låna: ");
                string input = Console.ReadLine();

                // försöker göra om text till ett heltal (int)
                if (int.TryParse(input, out int bookId))
                {
                    Database db = new Database();

                    //här använder vi userId = 1 som test (senare kan vi koppla riktig användare)

                    bool success = db.LoanBook(1, bookId);

                    if (success)
                    {
                        Console.WriteLine("Boken lånades ut!");
                    }
                    else
                    {
                        Console.WriteLine("Kunde inte låna boken. Antingen finns den inte eller så är den redan utlånad.");
                    }
                }
                else
                {
                    Console.WriteLine("Ogiltigt ID, du måste skriva ett heltal.");
                }

                Console.WriteLine("Tryck Enter för att fortsätta...");
                Console.ReadLine();
            }

            //Alternativ2 lämna tillbaka boken
            else if (choice == "3")
            {
                Console.Clear();
                Console.WriteLine("=== Lämna tillbaka bok ===");

                // ber användaren skriva in bok-ID som ska lämnas tillbaka
                Console.Write("Ange bok-ID att lämna tillbaka: ");
                string input = Console.ReadLine();

                // försöker omvandla texten till ett heltal
                if (int.TryParse(input, out int bookId))
                {
                    Database db = new Database();  // skapar databasobjekt

                    // anropar metoden som försöker lämna tillbaka boken
                    bool success = db.ReturnBook(bookId);

                    if (success)
                    {
                        Console.WriteLine("Boken har lämnats tillbaka!");
                    }
                    else
                    {
                        Console.WriteLine("Kunde inte lämna tillbaka boken.");
                        Console.WriteLine("Kontrollera bok-ID eller om boken inte är utlånad.");
                    }
                }
                else
                {
                    Console.WriteLine("Ogiltigt ID, du måste skriva ett heltal.");
                }

                Console.WriteLine("Tryck Enter för att fortsätta...");
                Console.ReadLine();
            }
            //Alternativ5 lägg till bok (endast admin)
            else if (choice == "5")
            {
                //kolla först om användaren är admin
                if (!isAdmin)
                {
                    Console.WriteLine("Endast admin får lägga till böcker.");
                    Console.WriteLine("Tryck Enter för att fortsätta...");
                    Console.ReadLine();
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("=== Lägg till ny bok ===");

                    //fråga efter bok inf
                    Console.Write("Titel: ");
                    string title = Console.ReadLine();

                    Console.Write("Författare: ");
                    string author = Console.ReadLine();

                    Console.Write("ISBN: ");
                    string isbn = Console.ReadLine();

                    //skapa databasprojekt och försök lägga till boken
                    Database db = new Database();
                    bool success = db.AddBook(title, author, isbn);

                    if (success)
                    {
                        Console.WriteLine("Boken har lagts till i biblioteket!");
                    }
                    else
                    {
                        Console.WriteLine("Kunde inte lägga till boken.");
                    }

                    Console.WriteLine("Tryck Enter för att fortsätta...");
                    Console.ReadLine();
                }
            }
            // Alternativ 6 ta bort bok endas admin
            else if (choice == "6")
            {
                // först kolla om användare är admin
                if (!isAdmin)
                {
                    Console.WriteLine("Du har inte behörighet att ta bort böcker. Endast admin får göra detta.");
                    Console.WriteLine("Tryck Enter för att fortsätta...");
                    Console.ReadLine();
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("=== Ta bort bok ===");

                    // ber användaren skriva in bok ID
                    Console.Write("Ange bok-ID att ta bort: ");
                    string input = Console.ReadLine();

                    // försök konvertera till int
                    if (int.TryParse(input, out int bookId))
                    {
                        Database db = new Database();

                        bool success = db.DeleteBook(bookId);

                        if (success)
                        {
                            Console.WriteLine("Boken har tagits bort från biblioteket!");
                        }
                        else
                        {
                            Console.WriteLine("Kunde inte ta bort boken. Kontrollera ID.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ogiltigt ID, du måste skriva ett heltal.");
                    }

                    Console.WriteLine("Tryck Enter för att fortsätta...");
                    Console.ReadLine();
                }
            }

            // Alternativ7 uppdatera bok endast admin
            else if (choice == "7")
            {
                // först kolla om användare är admin
                if (!isAdmin)
                {
                    Console.WriteLine("Endast admin får uppdatera böcker.");
                    Console.WriteLine("Tryck Enter för att fortsätta...");
                    Console.ReadLine();
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("=== Uppdatera bok ===");

                    // steg1 användare skriver bok ID
                    Console.Write("Ange bok-ID att uppdatera: ");
                    string idInput = Console.ReadLine();

                    if (!int.TryParse(idInput, out int bookId))
                    {
                        Console.WriteLine("Ogiltigt ID.");
                        Console.ReadLine();
                        return;
                    }
                    
                    // steg2 välj vad som ska uppdateras
                    Console.WriteLine("Vad vill du ändra?");
                    Console.WriteLine("1. Titel");
                    Console.WriteLine("2. Författare");
                    Console.WriteLine("3. ISBN");
                    Console.Write("Välj va du vill ändra: ");
                    string val = Console.ReadLine();

                    Console.Write("Skriv det nya värdet: ");
                    string newValue = Console.ReadLine();

                    Database db = new Database();
                    bool success = db.UpdateBook(bookId, val, newValue);

                    if (success)
                        Console.WriteLine("Boken har uppdaterats!");
                    else
                        Console.WriteLine("Kunde inte uppdatera boken. Kontrollera ID.");

                    Console.WriteLine("Tryck Enter för att fortsätta...");
                    Console.ReadLine();
                }
            }
            //8.Sök bok
            else if (choice == "8")
            {
                SearchBooks();
            }

            //9.Sortera böcker
            else if (choice == "9")
            {
                SortBooks();
            }

            //4.logga ut
            else if (choice == "4")
            {
                Console.WriteLine("Du är nu utloggad!");
                Console.ReadLine();
                break; //återgår till huvud menyn
            }
            else
            {
                Console.WriteLine("Ogiltigt val, försök igen.");
                Console.ReadLine();
            }
        }
    }

    //här är den ny metoden ShowAllBooks()
    static void ShowAllBooks()
    {
        Console.Clear();
        Console.WriteLine("=== Alla böcker i biblioteket ===\n");

        Database db = new Database();         // skapar databasobjekt
        List<Book> books = db.GetAllBooks();  // hämtar alla böcker från SQL

        if (books.Count == 0)
        {
            Console.WriteLine("Inga böcker hittades i databasen.");
        }
        else
        {
            // skriver ut varje bok
            foreach (var b in books)
            {
                Console.WriteLine($"ID: {b.Id}");
                Console.WriteLine($"Titel: {b.Title}");
                Console.WriteLine($"Författare: {b.Author}");
                Console.WriteLine($"ISBN: {b.ISBN}");
                Console.WriteLine($"Tillgänglig: {(b.Available ? "Ja" : "Nej")}");
                Console.WriteLine("----------------------------");
            }
        }

        Console.WriteLine("\nTryck Enter för att återgå...");
        Console.ReadLine();
    }
    // metod för att söka efter böcker
    static void SearchBooks()
    {
        Console.Clear();
        Console.WriteLine("=== Sök bok ===");

        // ber användaren skriva sökord titel, författare eller ISBN
        Console.Write("Skriv titel / författare / ISBN: ");
        string keyword = Console.ReadLine();

        Database db = new Database();

        // hämtar böcker som matchar sökord
        List<Book> results = db.SearchBooks(keyword);

        Console.WriteLine("\n=== Resultat ===");

        if (results.Count == 0)
        {
            Console.WriteLine("Inga böcker hittades!");
        }
        else
        {
            foreach (var b in results)
            {
                Console.WriteLine($"ID: {b.Id}");
                Console.WriteLine($"Titel: {b.Title}");
                Console.WriteLine($"Författare: {b.Author}");
                Console.WriteLine($"ISBN: {b.ISBN}");
                Console.WriteLine($"Tillgänglig: {(b.Available ? "Ja" : "Nej")}");
                Console.WriteLine("----------------------------");
            }
        }

        Console.WriteLine("Tryck Enter för att fortsätta...");
        Console.ReadLine();
    }
    // metod som sortera böcker
    static void SortBooks()
    {
        Console.Clear();
        Console.WriteLine("=== Sortera böcker ===");
        Console.WriteLine("1. Sortera efter titel (A → Ö)");
        Console.WriteLine("2. Sortera efter författare (A → Ö)");
        Console.WriteLine("3. Sortera efter ID (lägsta först)");
        Console.Write("Välj alternativ: ");

        string choice = Console.ReadLine();

        Database db = new Database();
        List<Book> books = db.GetAllBooks();  // hämtar alla böcker

        if (books.Count == 0)
        {
            Console.WriteLine("Det finns inga böcker att sortera.");
            Console.ReadLine();
            return;
        }

        // sortering på val
        if (choice == "1")
        {
            books.Sort((a, b) => a.Title.CompareTo(b.Title));  // sortera titel
            Console.WriteLine("\nSorterade efter titel:");
        }
        else if (choice == "2")
        {
            books.Sort((a, b) => a.Author.CompareTo(b.Author)); // sortera författare
            Console.WriteLine("\nSorterade efter författare:");
        }
        else if (choice == "3")
        {
            books.Sort((a, b) => a.Id.CompareTo(b.Id)); // sortera ID
            Console.WriteLine("\nSorterade efter ID:");
        }
        else
        {
            Console.WriteLine("Ogiltigt val!");
            Console.ReadLine();
            return;
        }

        // visa böckena
        Console.WriteLine("----------------------------");
        foreach (var b in books)
        {
            Console.WriteLine($"ID: {b.Id}");
            Console.WriteLine($"Titel: {b.Title}");
            Console.WriteLine($"Författare: {b.Author}");
            Console.WriteLine($"ISBN: {b.ISBN}");
            Console.WriteLine($"Tillgänglig: {(b.Available ? "Ja" : "Nej")}");
            Console.WriteLine("----------------------------");
        }

        Console.WriteLine("Tryck Enter för att fortsätta...");
        Console.ReadLine();
    }
    // metod för att registrera ny användare
    static void RegisterUser()
    {
        Console.Clear();
        Console.WriteLine("=== Registrera ny användare ===");

        Console.Write("Användarnamn: ");
        string username = Console.ReadLine();

        Console.Write("Lösenord: ");
        string password = Console.ReadLine();

        Console.Write("Fullständigt namn: ");
        string fullName = Console.ReadLine();

        string role = "User"; // standard roll

        Database db = new Database();

        // försök spara användare i databasen
        bool success = db.InsertUser(username, password, fullName, role);

        if (success)
        {
            Console.WriteLine("Användare registrerad! Du kan nu logga in.");
        }
        else
        {
            Console.WriteLine("Kunde inte registrera användare.");
            Console.WriteLine("Användarnamnet kan vara upptaget.");
        }

        Console.WriteLine("Tryck Enter för att fortsätta...");
        Console.ReadLine();
    }
}



