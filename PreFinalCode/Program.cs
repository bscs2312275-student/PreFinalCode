
using System;
using System.Collections.Generic;
using System.Linq;

namespace OnlineBookstore
{
    // Represents a book in the store
    class Book
    {
        public int Id;
        public string Title;
        public string Author;
        public string Genre;
        public double Price;
        public double Rating;
    }

    // Represents a user account
    class User
    {
        public string Username;
        public string Password;
    }

    // Represents an item inside the shopping cart
    class CartItem
    {
        public Book Book;
        public int Quantity;
    }

    class Program
    {
        // Method to check login credentials
        static bool Login(List<User> users, string username, string password)
        {
            foreach (User user in users)
            {
                if (user.Username == username && user.Password == password)
                {
                    return true;
                }
            }
            return false;
        }

        // Displays all books
        static void DisplayBooks(List<Book> books)
        {
            Console.WriteLine("\nAvailable Books:");
            foreach (Book book in books)
            {
                Console.WriteLine($"{book.Id}. {book.Title} | {book.Author} | {book.Genre} | ${book.Price} | Rating: {book.Rating}");
            }
        }

        // Adds a book to the cart
        static void AddToCart(List<CartItem> cart, Book book)
        {
            CartItem item = cart.FirstOrDefault(c => c.Book.Id == book.Id);

            if (item != null)
            {
                item.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    Book = book,
                    Quantity = 1
                });
            }
        }

        // Displays cart items and total price
        static void ViewCart(List<CartItem> cart)
        {
            double total = 0;
            Console.WriteLine("\nShopping Cart:");

            if (cart.Count == 0)
            {
                Console.WriteLine("Your cart is empty.");
                return;
            }

            foreach (CartItem item in cart)
            {
                Console.WriteLine($"{item.Book.Title} x {item.Quantity}");
                total += item.Book.Price * item.Quantity;
            }

            Console.WriteLine($"Total Amount: ${total}");
        }

        // Main method (program starts here)
        static void Main(string[] args)
        {
            // Sample users
            List<User> users = new List<User>
            {
                new User { Username = "admin", Password = "1234" }
            };

            // Sample books
            List<Book> books = new List<Book>
            {
                new Book { Id = 1, Title = "C# Basics", Author = "John Doe", Genre = "Programming", Price = 25, Rating = 4.5 },
                new Book { Id = 2, Title = "ASP.NET Core", Author = "Jane Smith", Genre = "Programming", Price = 30, Rating = 4.6 },
                new Book { Id = 3, Title = "Web Design", Author = "Mark Lee", Genre = "Design", Price = 20, Rating = 4.2 }
            };

            // Shopping cart
            List<CartItem> cart = new List<CartItem>();

            // Login section
            Console.Write("Enter Username: ");
            string username = Console.ReadLine();

            Console.Write("Enter Password: ");
            string password = Console.ReadLine();

            if (!Login(users, username, password))
            {
                Console.WriteLine("Invalid login. Program will exit.");
                return;
            }

            Console.WriteLine("\nLogin successful! Welcome to the Online Bookstore.");

            bool exit = false;

            // Menu loop
            while (!exit)
            {
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. View Books");
                Console.WriteLine("2. Add Book to Cart");
                Console.WriteLine("3. View Cart");
                Console.WriteLine("4. Checkout and Exit");
                Console.Write("Enter your choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        DisplayBooks(books);
                        break;

                    case 2:
                        DisplayBooks(books);
                        Console.Write("Enter Book ID to add to cart: ");
                        int id = Convert.ToInt32(Console.ReadLine());

                        Book selectedBook = books.FirstOrDefault(b => b.Id == id);
                        if (selectedBook != null)
                        {
                            AddToCart(cart, selectedBook);
                            Console.WriteLine("Book added to cart.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid Book ID.");
                        }
                        break;

                    case 3:
                        ViewCart(cart);
                        break;

                    case 4:
                        ViewCart(cart);
                        Console.WriteLine("Checkout successful. Thank you for shopping!");
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }
    }
}
