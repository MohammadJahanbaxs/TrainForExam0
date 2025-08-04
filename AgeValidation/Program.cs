Console.WriteLine("Welcome to  the Gun shop");

bool parseValidate;
int age;

Console.Write("Whats your name bro: ");
string? userName = Console.ReadLine();

WriteAge();
Console.Clear();

if (parseValidate)
{
    AgeValidate(age);
}
else
{
    do
    {
        Console.WriteLine("Enter just number for age!");
        WriteAge();
        Console.Clear();
    } while (!parseValidate);

    AgeValidate(age);
}

void WriteAge()
{
    Console.Write($"How old are you {userName}? ");
    string? userAge = Console.ReadLine();
    parseValidate = int.TryParse(userAge, out age);
    //TryAction(() =>Convert.ToInt32(userAge),"error");
}

void AgeValidate(int ages)
{
    if (ages >= 18)
    {
        Console.WriteLine($"Welcome to our Gun shop {userName}, What do you need, buddy?");
    }
    else
    {
        Console.WriteLine("Oh! You are under the legal age.");
    }
}

/*void TryAction(Action, action, string errorMessage)
{
    try
    {
        action.Invoke();
    }catch
    {
        Console.WriteLine(errorMessage);
    }
}*/