class ConsoleMenu
{
    public static void ShowMenu()
    {
        Console.Clear();
        Console.WriteLine("###################");
        Console.WriteLine("   Expense Tracker   ");
        Console.WriteLine("###################");
        Console.WriteLine("1. Add Expense");
        Console.WriteLine("2. View all Expenses");
        Console.WriteLine("3. Delete Expense");
        Console.WriteLine("4. Search by Category");
        Console.WriteLine("5. Weekly / Monthly / Yearly Report");
        Console.WriteLine("6. Exit");
    }
}