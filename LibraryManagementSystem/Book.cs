using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    internal class Book : LibraryItem
    {
        public string Genre { get; set; }


        public Book() { }
        public Book(string genre, string title, int year, int id, string author) : base(id, title, year, author)
        {
            Genre = genre;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Book] Id: {Id}, Title: {Title}, Author: {Author}, Year: {Year}, Genre: {Genre}");
        }
    }
}
