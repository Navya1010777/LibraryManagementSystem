using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    internal class Member
    {
        public int MemberId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public Member() { }

        public Member(int memberId, string name, string email)
        {
            Name = name;
            Email = email;
            MemberId = memberId;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"[Member] Id: {MemberId}, Name: {Name}, Email: {Email}");
        }
    }
}
