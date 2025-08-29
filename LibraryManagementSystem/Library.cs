using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    internal class Library
    {
        List<LibraryItem> items = new();
        List<Member> members = new();
        int nextItemId = 1;
        int nextMemberId = 1;

        

        public void AddItem(Book book)
        {
            book.Id = nextItemId++;
            items.Add(book);
            book.DisplayInfo();
            Console.WriteLine("\nBook added successfully");
            Console.WriteLine();
        }

        public void AddItem(Magazine magazine)
        {
            magazine.Id = nextItemId++;
            items.Add(magazine);
            magazine.DisplayInfo();
            Console.WriteLine($"Magazine {magazine.Title} added successfully");
            Console.WriteLine();
        }

        public void AddItem(string title, string author, int year, string genre)
        {
            var book = new Book(genre, title, year, nextItemId++, author);
            items.Add(book);
            book.DisplayInfo();
            Console.WriteLine("Book added successfully!!");
            Console.WriteLine();
        }

        public Member RegisterMember(string name, string email)
        {
            var member = new Member(nextMemberId++, name, email);
            members.Add(member);
            return member;
        }

        public IEnumerable<LibraryItem> Search(string query)
        {
            query = query ?? string.Empty;
            return items.Where(i =>
                i.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                i.Author.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        public void ViewAllItems()
        {
            if (items.Count == 0)
            {
                Console.WriteLine("No items in the library.");
                return;
            }
            foreach (var item in items) 
                item.DisplayInfo();
        }

        public void ViewAllMembers()
        {
            if (members.Count == 0)
            {
                Console.WriteLine("No registered members.");
                return;
            }
            foreach (var m in members) m.DisplayInfo();
        }

        public void LoadData()
        {
            if (File.Exists(AppConstants.FilePath))
            {
                foreach (var line in File.ReadAllLines(AppConstants.FilePath))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var parts = line.Split(',');
                    if (parts.Length < 6) continue;

                    var type = parts[0];
                    int id = int.Parse(parts[1]);
                    string title = parts[2];
                    string author = parts[3];
                    int year = int.Parse(parts[4]);

                    if (type == "BOOK")
                    {
                        string genre = parts[5];
                        items.Add(new Book(genre, title, year, id, author));
                    }
                    else if (type == "MAG")
                    {
                        int issue = int.Parse(parts[5]);
                        items.Add(new Magazine(issue, id, title, year, author));
                    }

                    nextItemId = Math.Max(nextItemId, id + 1);
                }
            }

            if (File.Exists(AppConstants.MembersFile))
            {
                foreach (var line in File.ReadAllLines(AppConstants.MembersFile))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    
                    var parts = line.Split('|');
                    if (parts.Length < 4) continue;

                    int id = int.Parse(parts[1]);
                    string name = parts[2];
                    string email = parts[3];

                    members.Add(new Member(id, name, email));
                    nextMemberId = Math.Max(nextMemberId, id + 1);
                }
            }
        }





        public void Save()
        {
            using (StreamWriter writer = new StreamWriter(AppConstants.FilePath, false))
            {
                foreach (LibraryItem item in items)
                {
                    if (item is Book book)
                    {
                        writer.WriteLine($"BOOK, {item.Id}, {item.Title}, {book.Author}, {item.Year}, {book.Genre}");

                    }
                    else if (item is Magazine magazine)
                    {
                        writer.WriteLine($"MAG, {item.Id}, {item.Title}, {magazine.Author}, {item.Year}, {magazine.IssueNumber}");

                    }

                }
                using (var w = new StreamWriter(AppConstants.MembersFile, false))
                {
                    foreach (var mem in members)
                    {
                        w.WriteLine($"MEMBER|{mem.MemberId}|{mem.Name}|{mem.Email}");
                    }
                }
            }
        }
        }
}
