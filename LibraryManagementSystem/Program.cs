// See https://aka.ms/new-console-template for more information

using LibraryManagementSystem;

var library = new Library();
library.LoadData();

while (true)
{
    Console.WriteLine("Library Management System");
    Console.WriteLine("1. Add Book");
    Console.WriteLine("2. Add Magazine");
    Console.WriteLine("3. Register Member");
    Console.WriteLine("4. View All Items");
    Console.WriteLine("5. View All Members");
    Console.WriteLine("6. Search Item");
    Console.WriteLine("7. Save & Exit");
    Console.Write("Enter your choice: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Title: ");
            var bTitle = Console.ReadLine() ?? string.Empty;

            Console.Write("Author: ");
            var bAuthor = Console.ReadLine() ?? string.Empty;

            var bYear = ReadInt("Year: ");

            Console.Write("Genre: ");
            var bGenre = Console.ReadLine() ?? string.Empty;

            library.AddItem(bTitle, bAuthor, bYear, bGenre);
            break;

        case "2":
            Console.Write("Title: ");
            var mTitle = Console.ReadLine() ?? string.Empty;

            Console.Write("Author: ");
            var mAuthor = Console.ReadLine() ?? string.Empty;

            var mYear = ReadInt("Year: ");
            var mIssue = ReadInt("Issue Number: ");

            library.AddItem(new Magazine(mIssue, 0, mTitle, mYear, mAuthor));

            break;

        case "3":
            Console.Write("Name: ");
            var name = Console.ReadLine() ?? string.Empty;

            Console.Write("Email: ");
            var email = Console.ReadLine() ?? string.Empty;

            var member = library.RegisterMember(name, email);
            Console.WriteLine($"Member registered. Id: {member.MemberId}");
            break;

        case "4":
            library.ViewAllItems();
            break;

        case "5":
            library.ViewAllMembers();
            break;

        case "6":
            Console.Write("Enter title or author: ");
            var q = Console.ReadLine() ?? string.Empty;
            var results = library.Search(q).ToList();

            if (results.Count == 0)
                Console.WriteLine("No matching items found.");
            else
                results.ForEach(i => i.DisplayInfo());
            break;

        case "7":
            library.Save();
            Console.WriteLine("Data saved. Goodbye!");
            return;

        default:
            Console.WriteLine("Invalid choice. Try again.");
            break;
    }

    Console.WriteLine();
}

 static int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value))
            return value;
        Console.WriteLine("Please enter a valid number.");
    }
}