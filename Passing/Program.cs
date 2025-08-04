
string PrintName(Person obj)
{
    Console.Write("Enter your name: ");
    obj.Name = Console.ReadLine();
    Console.Clear();
    return "Hello " + obj.Name;
}

Person person = new Person();

Console.WriteLine(PrintName(person));
public class Person
{
    public string? Name { get; set; }
}