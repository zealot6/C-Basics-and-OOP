using System;
using System.Collections.Generic;
using System.Linq;

namespace LibrarySystem
{
    public class LibraryManager
    {
        private readonly List<LibraryItem> items = new();
        private readonly List<Member> members = new();

        public void AddItem(LibraryItem item) => items.Add(item);

        public void RegisterMember(Member member) => members.Add(member);

        public void ShowCatalog()
        {
            Console.WriteLine("\n=== Library Catalog ===");
            foreach (var item in items)
                Console.WriteLine(item.GetDetails());
        }

        public LibraryItem? FindItemById(int id) => items.Find(i => i.Id == id);

        public Member? FindMemberByName(string name) => members.FirstOrDefault(m => m.Name == name);
    }
}