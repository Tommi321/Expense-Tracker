class ExpenseValidator
{
    public static bool TryValidateAmount(
        string input,
        out decimal amount
        )
    {
        return decimal.TryParse(input, out amount) && amount > 0;
    }

    public static bool TryValidCategory(string? input)
    {
        return !string.IsNullOrWhiteSpace(input);
    }
}