using ClassEFConsoleApp1.Models;
//add data
// using (AplicationContext db = new AplicationContext())
// {
//     Users tom = new Users{Name = "Tom", Age = 25};
//     Users bob = new Users{Name = "Bob", Age = 20};
//     
//     db.Users.AddRange(tom, bob);
//     db.SaveChanges();
//     db.Database.CanConnect();
//     Console.WriteLine($"Object added successfully");
// }
// //get data
// using (AplicationContext db = new AplicationContext())
// {
//     var users = db.Users.ToList();
//     Console.WriteLine($"List objects: ");
//     foreach (var user in users)
//     {
//         Console.WriteLine($"{user.Id}. {user.Name} - {user.Age}");
//     }
// }
// //edit data
// using (AplicationContext db = new AplicationContext())
// {
//     // Users? users = db.Users.FirstOrDefault(x => x.Name == "Tom");
//     Users? user = db.Users.FirstOrDefault();
//     if (user != null)
//     {
//         user.Name = "Kate";
//         user.Age = 25;
//         db.Users.Update(user);
//         db.SaveChanges();
//     }
//     Console.WriteLine($"\nObject after update");
//     var users = db.Users.ToList();
//     foreach (var u in users)
//         Console.WriteLine($"{u.Id}. {u.Name} - {u.Age}");
// }
//
// //delete user
// using (AplicationContext db = new AplicationContext())
// {
//     // Users? users = db.Users.FirstOrDefault(x => x.Name == "Tom");
//     Users? user = db.Users.FirstOrDefault();
//     if (user != null)
//     {
//         db.Users.Remove(user);
//         db.SaveChanges();
//     }
//     var users = db.Users.ToList();
//     Console.WriteLine($"\nList objects: ");
//     foreach (var u in users)
//         Console.WriteLine($"{u.Id}. {u.Name} - {u.Age}");
// }
while (true)
{
    Console.WriteLine("Enter number what you want to do.");
    Console.WriteLine("1. Add a new book");
    Console.WriteLine("2. Show all books");
    Console.WriteLine("3. Search a book by name");
    Console.WriteLine("4. Update a book");
    Console.WriteLine("5. Delete a book");
    Console.WriteLine("6. Exit");
    string input = Console.ReadLine();
    if (input == "1")
    {
        AddBook();
    }
    else if (input == "2")
    {
        ShowAllBooks();
    }
    else if (input == "3")
    {
        SearchBookByName();
    }
    else if (input == "4")
    {
        UpdateBook();
    }
    else if (input == "5")
    {
        DeleteBook();
    }
    else if (input == "6")
    {
        Console.WriteLine("Goodbye");
        break;
    }
    else
    {
        Console.WriteLine("Incorrect input");
    }
}

void AddBook()
{
    Console.WriteLine("Enter name book: ");
    string name = Console.ReadLine();
    Console.WriteLine("Enter author: ");
    string author = Console.ReadLine();
    Console.WriteLine("Enter genre: ");
    string genre = Console.ReadLine();
    Console.WriteLine("Enter year: ");
    if (!int.TryParse(Console.ReadLine(), out int year))
    {
        Console.WriteLine("Incorrect input");
    }
    try
    {
        Books book = new Books(name, author, genre, year);

        using (ApContext db = new ApContext())
        {
            db.Books.Add(book);
            db.SaveChanges();
            db.Database.CanConnect();
            Console.WriteLine("Book added");
        }
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
    }
}

void ShowAllBooks()
{
    try
    {
        using (ApContext db = new ApContext())
        {
            var books = db.Books.ToList();
            Console.WriteLine("List books: ");
            foreach (var item in books)
                Console.WriteLine($"{item.Id}.  {item.Name} - {item.Author}, {item.Genre}, {item.Year}");
        }
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
    }
}
void SearchBookByName()
{
    Console.WriteLine("Enter book name to search: ");
    string searchName = Console.ReadLine();
    try
    {
        using (ApContext db = new ApContext())
        {
            var results = db.Books
                .Where(b => b.Name.Contains(searchName))
                .ToList();

            if (results.Any())
            {
                Console.WriteLine("Search results:");
                foreach (var book in results)
                    Console.WriteLine($"{book.Id}. {book.Name} - {book.Author}, {book.Genre}, {book.Year}");
            }
            else
            {
                Console.WriteLine("No books found with that name.");
            }
        }
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
    }
}

void UpdateBook()
{
    Console.WriteLine("Enter book name: ");
    string nameBook = Console.ReadLine();
    try
    {
        using (ApContext db = new ApContext())
        {
            Books? book = db.Books.FirstOrDefault(x => x.Name.ToLower() == nameBook.ToLower());
            if (book != null)
            {
                Console.WriteLine("New book information: ");
                Console.WriteLine("Name - ");
                string name = Console.ReadLine();
                Console.WriteLine("Author - ");
                string author = Console.ReadLine();
                Console.WriteLine("Genre - ");
                string genre = Console.ReadLine();
                Console.WriteLine("Year - ");
                if (!int.TryParse(Console.ReadLine(), out int year))
                {
                    Console.WriteLine("Invalid year format.");
                    return;
                }
                book.Name = name;
                book.Author = author;
                book.Genre = genre;
                book.Year = year;
                db.SaveChanges();
                Console.WriteLine("Book updated");
            }
            else
            {
                Console.WriteLine("Book not found.");
            }
        }
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
    }
}

void DeleteBook()
{
    Console.WriteLine("Enter book name: ");
    string nameBook = Console.ReadLine();
    try
    {
        using (ApContext db = new ApContext())
        {
            var book = db.Books.FirstOrDefault(x => x.Name.ToLower() == nameBook.ToLower());
            if (book != null)
            {
                db.Books.Remove(book);
                db.SaveChanges();
                Console.WriteLine("Book deleted");
            }
            else
            {
                Console.WriteLine("Book not found");
            }

        }
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
    }
}
