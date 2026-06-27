using System;
using System.Collections.Generic;
using System.Linq;

namespace tansk_4
{
    internal class Library
    {
        private List<LibraryItem> _items = new List<LibraryItem>();
        private List<Member> _members = new List<Member>();

        public void AddItem(LibraryItem item)
        {
            _items.Add(item);
        }

        public LibraryItem FindById(string id)
        {
            return _items.Find(x => x.Id == id);
        }

        public List<LibraryItem> SearchByTitle(string keyword)
        {
            return _items
                .FindAll(x => x.Title.ToLower().Contains(keyword.ToLower()));
        }

        public List<LibraryItem> GetAllAvailable()
        {
            return _items.FindAll(x => !x.IsCheckedOut);
        }

        public List<LibraryItem> GetAllCheckedOut()
        {
            return _items.FindAll(x => x.IsCheckedOut);
        }

        public void RegisterMember(Member m)
        {
            _members.Add(m);
        }

        public Member FindMember(string id)
        {
            return _members.Find(x => x.MemberId == id);
        }

        public void CheckOutItem(string itemId, string memberId)
        {
            var item = FindById(itemId);
            var member = FindMember(memberId);

            if (item == null || member == null)
            {
                Console.WriteLine("Item or member not found");
                return;
            }

            member.BorrowItem(item);
        }

        public void ReturnItem(string itemId, string memberId)
        {
            var item = FindById(itemId);
            var member = FindMember(memberId);

            if (item == null || member == null)
            {
                Console.WriteLine("Item or member not found");
                return;
            }

            member.ReturnItem(item);
        }

        public void ShowAllItems()
        {
            foreach (var item in _items)
                Console.WriteLine(item);
        }
    }
}