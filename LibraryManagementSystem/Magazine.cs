using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    internal class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
        public Magazine() { }

        public Magazine(int issueNumber, int id, string title, int year, string author) : base(id, title, year, author)
        {
            IssueNumber = issueNumber;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Magazine] Id: {Id}, Title: {Title}, Author: {Author}, Year: {Year}, Issue#: {IssueNumber}");
        }
    }
}
