const decimal SavingsRate = 0.20m;

Console.Write("Enter monthly income: ");
bool isIncomeValid = decimal.TryParse(Console.ReadLine(), out decimal income);

Console.Write("Enter monthly rent: ");
bool isRentValid = decimal.TryParse(Console.ReadLine(), out decimal rent);

// Stop the program if either input could not be parsed as a valid decimal
if (!isIncomeValid || !isRentValid)
{
    Console.WriteLine("Invalid input. Please enter valid numeric amounts.");
    return;
}

decimal leftover = income - rent;
decimal savings = leftover * SavingsRate;

Console.WriteLine("\n--- Budget Summary ---");
Console.WriteLine($"Monthly Income: {income:C}");
Console.WriteLine($"Monthly Rent: {rent:C}");
Console.WriteLine($"Leftover After Rent: {leftover:C}");
Console.WriteLine($"Savings (20%): {savings:C}");

Console.Write("\nEnter Temperature in celsius: ");
if(!double.TryParse(Console.ReadLine(), out double celsius))
{
    Console.WriteLine("Invalid input.");
    return;
} 

double fahrenheit = celsius * 9.0 / 5.0 + 32;

Console.WriteLine($"{celsius}°C is {fahrenheit:F1}°F");