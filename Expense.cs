namespace ExpenseTracker
{
    public class Expense
    {
        public decimal Amount { get; set; }
        public string Category { get; set; } = "";
        public DateOnly Date { get; set; }
    }

}