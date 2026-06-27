using System;
using System.Collections.Generic;

namespace tansk_4
{
    internal class Member
    {
        public string Name { get; set; }
        public string MemberId { get; set; }
        public DateTime JoinDate { get; set; }

        public List<LibraryItem> BorrowedItems { get; set; } = new List<LibraryItem>();

        public void BorrowItem(LibraryItem item)
        {
            if (item.CheckOut())
            {
                BorrowedItems.Add(item);
                Console.WriteLine($"{Name} borrowed {item.Title}");
            }
            else
            {
                Console.WriteLine("Item already checked out.");
            }
        }

        public void ReturnItem(LibraryItem item)
        {
            item.ReturnItem();
            BorrowedItems.Remove(item);
            Console.WriteLine($"{Name} returned {item.Title}");
        }
    }
}