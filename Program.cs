using System;
using System.Collections.Generic;

// Task 1: Create LibraryItem class and ItemType enum
public enum ItemType { Novels, Magazine, TextBook }

public abstract class LibraryItem
{
    public ItemType Type { get; }
    public int Id { get; }
    public string Title { get; }

    protected LibraryItem(int id, string title, ItemType type)
    {
        Id = id;
        Title = title;
        Type = type;
    }

    public abstract string GetDetails();
}

// Task 2: Create Novel class
public class Novel : LibraryItem
{
    public string Author { get; }

    public Novel(int id, string title, string author) : base(id, title, ItemType.Novels)
    {
        Author = author;
    }

    public override string GetDetails()
    {
        return $"Novel: {Title} by {Author}";
    }
}

// Task 3: Create Magazine class
public class Magazine : LibraryItem
{
    public int IssueNumber { get; }

    public Magazine(int id, string title, int issueNumber) : base(id, title, ItemType.Magazine)
    {
        IssueNumber = issueNumber;
    }

    public override string GetDetails()
    {
        return $"Magazine: {Title} (Issue {IssueNumber})";
    }
}

// Task 4: Create TextBook class
public class TextBook : LibraryItem
{
    public string Publisher { get; }

    public TextBook(int id, string title, string publisher) : base(id, title, ItemType.TextBook)
    {
        Publisher = publisher;
    }

    public override string GetDetails()
    {
        return $"TextBook: {Title} published by {Publisher}";
    }
}

// Task 5: Create Member class
public class Member
{
    public string Name { get; }
    private List<LibraryItem> borrowedItems;

    public Member(string name)
    {
        Name = name;
        borrowedItems = new List<LibraryItem>();
    }

    public void BorrowItem(LibraryItem item)
    {
        if (borrowedItems.Count >= 3)
        {
            Console.WriteLine("You cannot borrow more than 3 items.");
            return;
        }

        borrowedItems.Add(item);
        Console.WriteLine($"{item.Title} has been added to {Name}'s borrowed items.");
    }

    public void ReturnItem(LibraryItem item)
    {
        if (borrowedItems.Contains(item))
        {
            borrowedItems.Remove(item);
            Console.WriteLine($"{item.Title} has been successfully returned.");
        }
        else
        {
            Console.WriteLine("This item was not in the list of borrowed items.");
        }
    }

    public List<LibraryItem> GetBorrowedItems() => borrowedItems;
}

// Task 6: Create LibraryManager class
public class LibraryManager
{
    private List<LibraryItem> catalog;
    private List<Member> members;

    public LibraryManager()
    {
        catalog = new List<LibraryItem>();
        members = new List<Member>();
    }

    public void AddItem(LibraryItem item) => catalog.Add(item);
    public void RegisterMember(Member member) => members.Add(member);

    public void ShowCatalog()
    {
        Console.WriteLine("\nLibrary Catalog:");
        foreach (var item in catalog)
        {
            Console.WriteLine(item.GetDetails());
        }
    }

    public LibraryItem? FindItemById(int id) => catalog.Find(i => i.Id == id);
    public Member? FindMemberByName(string name) => members.Find(m => m.Name == name);
}

// Task 7: Main Program
class Program
{
    static void Main(string[] args)
    {
        LibraryManager library = new LibraryManager();

        // Add items to catalog
        library.AddItem(new Novel(1, "The Great Gatsby", "F. Scott Fitzgerald"));
        library.AddItem(new Magazine(2, "National Geographic", 256));
        library.AddItem(new TextBook(3, "Introduction to Algorithms", "MIT Press"));
        library.AddItem(new Novel(4, "1984", "George Orwell"));

        // Create members
        Member alice = new Member("Alice");
        Member bob = new Member("Bob");

        // Register members
        library.RegisterMember(alice);
        library.RegisterMember(bob);

        // Show catalog
        library.ShowCatalog();

        // Alice borrows items
        Console.WriteLine("\n--- Alice borrowing items ---");
        LibraryItem? item = library.FindItemById(1);
        if (item != null) alice.BorrowItem(item);

        item = library.FindItemById(2);
        if (item != null) alice.BorrowItem(item);

        item = library.FindItemById(3);
        if (item != null) alice.BorrowItem(item);

        // Try to borrow fourth item
        item = library.FindItemById(4);
        if (item != null) alice.BorrowItem(item);

        // Show borrowed items
        Console.WriteLine($"\nAlice's borrowed items: {alice.GetBorrowedItems().Count}");

        // Return an item
        Console.WriteLine("\n--- Returning an item ---");
        item = library.FindItemById(1);
        if (item != null) alice.ReturnItem(item);

        Console.WriteLine("\nFinal state:");
        library.ShowCatalog();
    }
}
