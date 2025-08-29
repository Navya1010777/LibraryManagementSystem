using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    internal class LibraryItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }

        public string Author { get; set; }

        public LibraryItem() { }

        public LibraryItem(int id, string title, int year, string author)
        {
            Id = id;
            Title = title;
            Year = year;
            Author = author;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"[{Id}] {Title} by {Author} ({Year})");
        }



        




    }
}
