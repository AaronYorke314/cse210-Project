using System;

// class lists
// {
//     List<string> prompts = new List<string>();
// }


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello Develop02 World!");
        Console.Write(@"
    Please Choose:
    1. Write
    2. Display
    3. Save
    4. Load
    5. Quit
    Your Choice: "
        );
        string response = Console.ReadLine();
        int choice;
        while (! int.TryParse(response , out choice))
        {
            Console.Write("Invalid Choice. Your Choice: ");
            response = Console.ReadLine();
        }
        Console.WriteLine($"Your Choice: {choice}");
        List<Journal> myEntries = new List<Journal>();
        if (choice == 1) 
        {
            Journal doc1 = new Journal();
            doc1._date = "5/9/2022";
            doc1._prompt = "What is your favorite color?";
            Console.WriteLine("What is Your Favorite Color? ");
            Console.Write("Response: ");
            doc1._response = Console.ReadLine();
            myEntries.Add(doc1);
        }
        foreach (Journal j in myEntries)
        {
            j.DisplayEntries();
        }
    }
}