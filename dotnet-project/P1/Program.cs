double num1, num2, result;
string action;

Console.WriteLine("Zadejte prvni cislo!");
if (!double.TryParse(Console.ReadLine(), out num1))
{
    Console.WriteLine("Chyba! Zadana hodnota neni cislo.");
    return;
}

Console.WriteLine("Zadejte operator!");
action = Console.ReadLine();

Console.WriteLine("Zadejte druhe cislo!");
if (!double.TryParse(Console.ReadLine(), out num2))
{
    Console.WriteLine("Chyba! Zadana hodnota neni cislo.");
    return;
}

switch (action)
{
    case "+":
        result = num1 + num2;
        Console.WriteLine($"Vysledek: {result}");
        break;

    case "-":
        result = num1 - num2;
        Console.WriteLine($"Vysledek: {result}");
        break;

    case "*":
        result = num1 * num2;
        Console.WriteLine($"Vysledek: {result}");
        break;

    case "/":
        if (num2 != 0)
        {
            result = num1 / num2;
            Console.WriteLine($"Vysledek: {result}");
        }
        else
        {
            Console.WriteLine("Chyba! Nelze delit nulou.");
        }
        break;

    default:
        Console.WriteLine("Chyba! Neplatny operator.");
        break;
}   