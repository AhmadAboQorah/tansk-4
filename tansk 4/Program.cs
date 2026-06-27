using System;

namespace tansk_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();

            while (true)
            {
                Console.WriteLine("LIBRARY MENU");
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. View All Items");
                Console.WriteLine("3. Register Member");
                Console.WriteLine("4. Check Out Item");
                Console.WriteLine("5. Return Item");
                Console.WriteLine("0. Exit");

                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                if (choice == "0") break;

                switch (choice)
                {
                    case "1":
                        Book b = new Book("B1");
                        Console.Write("Title: ");
                        b.Title = Console.ReadLine();

                        Console.Write("Author: ");
                        b.Author = Console.ReadLine();

                        Console.Write("Genre: ");
                        b.Genre = Console.ReadLine();

                        Console.Write("Pages: ");
                        b.PageCount = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Year: ");
                        b.YearPublished = Convert.ToInt32(Console.ReadLine());

                        library.AddItem(b);
                        break;

                    case "2":
                        library.ShowAllItems();
                        break;

                    case "3":
                        Member m = new Member();

                        Console.Write("Name: ");
                        m.Name = Console.ReadLine();

                        Console.Write("Member ID: ");
                        m.MemberId = Console.ReadLine();

                        m.JoinDate = DateTime.Now;

                        library.RegisterMember(m);
                        break;

                    case "4":
                        Console.Write("Item ID: ");
                        string itemId = Console.ReadLine();

                        Console.Write("Member ID: ");
                        string memId = Console.ReadLine();

                        library.CheckOutItem(itemId, memId);
                        break;

                    case "5":
                        Console.Write("Item ID: ");
                        string rItem = Console.ReadLine();

                        Console.Write("Member ID: ");
                        string rMem = Console.ReadLine();

                        library.ReturnItem(rItem, rMem);
                        break;
                }
            }
        }
    }
}