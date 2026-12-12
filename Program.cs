using System.ComponentModel.DataAnnotations;
using System.Globalization;
namespace ExpenseTracker;

class Program
{
    static void Main()
    {
        List<Expense> expenses = new List<Expense>();

        while (true)
        {
            ConsoleMenu.ShowMenu();
            Console.Write("Your choice: ");
            string choice = Console.ReadLine() ?? "";
            


            switch (choice)
            {
                case "1":
                    {
                        Expense expense = new Expense();
                        Console.WriteLine("===== Add Expense =====");

                        while (true)
                        {
                            Console.Write("Enter amount (PLN): ");
                            string amountInput = Console.ReadLine() ?? "";

                            if (ExpenseValidator.TryValidateAmount(amountInput, out decimal amount))
                            {
                                expense.Amount = amount;
                                break;
                            }                           
                            Console.WriteLine("Invalid amount. Please enter a positive number.");
                            
                        }

                        while (true)
                        {
                            Console.Write("Enter category: ");
                            string categoryInput = Console.ReadLine() ?? "";

                            if (ExpenseValidator.TryValidCategory(categoryInput))
                            {
                                expense.Category = categoryInput.Trim();
                                break;
                            }
                            Console.WriteLine("Invalid category. Please enter a category.");
                        }

                        Console.Write("Enter date (dd-MM-yyyy): ");
                        string dateInput = Console.ReadLine() ?? "";
                        expense.Date = DateOnly.ParseExact(
                            dateInput,
                            "dd-MM-yyyy",
                            CultureInfo.InvariantCulture
                        );

                        expenses.Add(expense);
                        break;
                    }
                    

                case "2":
                    if (expenses.Count == 0)
                    {
                        Console.WriteLine("No Expenses.");
                    }
                    else
                    {
                        int number = 1;

                        foreach(Expense item in expenses)
                        {
                            Console.WriteLine($"{number}. Amount: {item.Amount}zł\nCategory: {item.Category}\nDate: {item.Date}");
                            number++;
                        }
                    }
                    
                    break;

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

