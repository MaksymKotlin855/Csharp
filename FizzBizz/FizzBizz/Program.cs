Console.Write("Zadej cislo: ");
string vstup = Console.ReadLine();

if (int.TryParse(vstup, out int cislo))
{
    if (cislo % 3 == 0 && cislo % 5 == 0)
    {
        Console.WriteLine("FizzBuzz");
    }
    else if (cislo % 3 == 0)
    {
        Console.WriteLine("Fizz");
    }
    else if (cislo % 5 == 0)
    {
        Console.WriteLine("Buzz");
    }
    else
    {
        Console.WriteLine(cislo);
    }
}
else
{
    Console.WriteLine("Neplatny vstup – zadej cele cislo.");
}
