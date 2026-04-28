using SectionAQuestion2.Helpers;

var name = "";

Console.WriteLine("===== CTU SIMPLE ATM SYSTEM =====\n");
while (true)
{
    Console.WriteLine("HI, WHAT IS YOUR NAME? ");
    name = Console.ReadLine()?.Trim();

    if (!string.IsNullOrEmpty(name) && name.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
    {
        name = name.ToUpper();
        break;
    }
    else
    {
        Console.WriteLine("Invalid name. Please enter a valid name.");
    }
}
Console.WriteLine($"\nWELCOME {name}!");

double balance;

while (true)
{
    Console.Write("Enter account balance: ");
    if (double.TryParse(Console.ReadLine(), out balance) && balance >= 0)
    {
        break;
    }
    else
    {
        Console.WriteLine("Invalid input. Please enter a valid non-negative number for the balance.");
    }
}

double withdrawalAmount;

while (true)
{
    Console.Write("Enter withdrawal amount: ");
    if (double.TryParse(Console.ReadLine(), out withdrawalAmount) && withdrawalAmount >= 0)
    {
        break;
    }
    else
    {
        Console.WriteLine("Invalid input. Please enter a valid non-negative number for the withdrawal amount.");
    }
}

var generalHelper = new General();
balance = generalHelper.WithdrawFromAccount(balance, withdrawalAmount);
Console.WriteLine($"Updated balance: {balance}");
Console.WriteLine($"Transaction Time: {DateTime.Now}"); ;

