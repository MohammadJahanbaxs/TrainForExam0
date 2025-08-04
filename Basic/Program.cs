/*string? num1 = null;
string? num2 = null;

int numberOne;
int numberTwo;

while (true)
{
    Console.Write("Enter number one: ");
    num1 = Console.ReadLine();

    if (Validation(num1, out numberOne))
        break;
    else
        Console.WriteLine($"{num1} is not valid! Please enter a valid number.");
}

while (true)
{
    Console.Write("Enter number two: ");
    num2 = Console.ReadLine();

    if (Validation(num2, out numberTwo))
        break;
    else
        Console.WriteLine($"{num2} is not valid! Please enter a valid number.");
}

Console.WriteLine($"Sum is: {Sum(numberOne, numberTwo)}");

bool Validation(string? value, out int number)
{
    return int.TryParse(value, out number);
}

int Sum(int number1, int number2)
{
    return number1 + number2;
}*/

double num1 = ReadDouble("Enter number one: ");
double num2 = ReadDouble("Enter number two: ");

Sum(num1, num2);

double ReadDouble(string message)
{
    while (true)
    {
        Console.Write(message);
        if (double.TryParse(Console.ReadLine(), out double result))
            return result;
        else
            Console.WriteLine("Invalid number. Try again.");
    }
}

void Sum(double a, double b)
{
    Console.WriteLine($"Sum is: {a + b}");
}



