while (true)
{
    Console.WriteLine("Math menu");
    Console.WriteLine("Vypocitat Faktorial - 1");
    Console.WriteLine("Vypocitat mocninu - 2");
    Console.WriteLine("Ukoncit program - 3");
    int volbamenu = int.Parse(Console.ReadLine());

    if (volbamenu == 1)
    {
        int resultF = 1;
        Console.WriteLine("Zadejte cislo faktorialu!");
        int inputFactorial = int.Parse(Console.ReadLine());
        for (int f = 1; f <= inputFactorial; f++)
        {
            resultF *= f;
        }

        Console.WriteLine($"Faktorial pro cislo {inputFactorial} je {resultF}");
        Console.WriteLine();
        Console.WriteLine();
    }
    else if (volbamenu == 2)
    {
        Console.WriteLine("Zadejte zaklad mocniny!");
        int inputMocnina = int.Parse(Console.ReadLine());
        Console.WriteLine("Zadejte exponent!");
        int inputExponent = int.Parse(Console.ReadLine());
        int mocninaResult = inputMocnina;
        for (int m = 1; m < inputExponent; m++)
        {
            mocninaResult *= inputMocnina;
        }

        Console.WriteLine($"Vysledek je: {mocninaResult}");
        Console.WriteLine();
        Console.WriteLine();
    }
    else if (volbamenu == 3)
    {
        break;
    }
    else
    {
        Console.WriteLine("Chyba! Zadejte cislo od 1-3 ");
    }
}