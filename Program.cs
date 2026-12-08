namespace ExpenseTracker;

class Program
{
    static void Main()
    {
        List<Expense> expenses = new List<Expense>();

        while (true)
        {
            ConsoleMenu.ShowMenu();
            Console.Write("Twoj wybor: ");
            string choice = Console.ReadLine() ?? "";
            


            switch (choice)
            {
                case "1":
                    {
                        Expense expense = new Expense();
                        expense.Amount = 10.50m;
                        expense.Category = "Groceries";
                        expense.Date = new DateOnly(2026, 12, 01);
                        expenses.Add(expense);
                        Console.WriteLine($"Amount: {expense.Amount}$\nCategory: {expense.Category}\nDate: {expense.Date}");
                        Console.WriteLine($"Number of Expenses: {expenses.Count}");
                        break;
                    }
                    

                case "2":
                    {
                        if (expenses.Count == 0)
                        {
                            Console.WriteLine("No Expenses.");
                        }
                        else
                        {
                            int nr = 1;

                            foreach (Expense expense in expenses)
                            {
                                Console.WriteLine($"{nr}. Amount: {expense.Amount}$\nCategory: {expense.Category}\nDate: {expense.Date}");
                                nr++;
                            }
                        }
                        break;
                    }
                    

                case "3":
                    Console.WriteLine("delete");
                    break;

                case "4":
                    Console.WriteLine("Search by category");
                    break;

                case "5":
                    Console.WriteLine("report");
                    break;

                case "6":
                    Console.WriteLine("Exit");
                    return;

                default:
                    Console.WriteLine("Invalid choice! Try again.");
                    break;

            }

            Console.WriteLine("Press Enter, to continue...");
            Console.ReadLine();
        }

    }
}

