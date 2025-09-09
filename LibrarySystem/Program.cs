using System;


namespace LibrarySystem
{
    class Program
    {
        static void Main()
        {
            LibraryManager library = new();
            library.AddItem(new Novel(1, "Pride and Prejudice", "Jane Austen"));
            library.AddItem(new Magazine(2, "The Great Gatsby", 2025));
            library.AddItem(new TextBook(3, "1984", "George Orwell"));

            Member alice = new("alice");
            Member bob   = new("bob");
            library.RegisterMember(alice);
            library.RegisterMember(bob);

            library.ShowCatalog();

            for (int id = 1; id <= 3; id++)
            {
                var item = library.FindItemById(id);
                if (item != null) Console.WriteLine(alice.BorrowItem(item));
            }

            var newNovel = new Novel(4, "1984", "George Orwell");
            library.AddItem(newNovel);
            Console.WriteLine(alice.BorrowItem(newNovel));

            Console.WriteLine("\nAlice currently borrowed:");
            foreach (var i in alice.GetBorrowedItems())
                Console.WriteLine(i.GetDetails());
        }
    }
}
