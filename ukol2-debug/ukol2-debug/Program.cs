// Úkol 1 - Funkce s návratovou hodnotou
/*
int Bigger(int a, int b)
{
    if (a > b)
    {
        return a;
    }
    else
    {
        return b;
    }
}
int result = Bigger(11, 10);
Console.WriteLine(result);
*/

// Úkol 2 - Sudé nebo liché
/*
bool IsEven(int number)
{
    if (number % 2 == 0)
    {
        return true;
    }
    else
    {
        return false;
    }
}

Console.WriteLine("Zadej číslo: ");
int n = int.Parse(Console.ReadLine());
if (IsEven(n))
{
    Console.WriteLine("Sudé");
}
else
{
    Console.WriteLine("Liché");
}
*/


//Úkol 3 - Odpočítávání
/*
 
void Countdown(int n)
{
    for (int i = n; i >= 1; i--)
    {
        Console.WriteLine(i);
    }
}

Console.WriteLine("Zadej číslo: ");
int n = int.Parse(Console.ReadLine());
Countdown(n);

*/

// Úkol 4 - Součet čísel
/*
int SumFromOne(int n)
{
    int res = 0;
    for (int i = 1; i <= n; i++)
    {
        res += i;
    }
    return res;
}

Console.WriteLine("Zadej číslo: ");
int num = int.Parse(Console.ReadLine());
int result = SumFromOne(num);
Console.WriteLine(result);
*/

// Ukol 5

int choice;
while (true)
{
    Console.WriteLine("1 - Pozdrav");
    Console.WriteLine("2 - Soucet dvou cisel");
    Console.WriteLine("3 - Konec");
    Console.Write("Volba: ");
    
    choice = int.Parse(Console.ReadLine());
        
    if (choice == 1)
    {
        Greeting();
    }
    else if (choice == 2)
    {
        sum();
    }
    else if (choice == 3)
    {
        Console.WriteLine("Konec programu");
        break;
    }
    else 
    {
        Console.WriteLine("Neplatna volba, zkuste to znovu.");
    }
        
    Console.WriteLine();
}

void Greeting()
{
    Console.WriteLine("Ahoj!");
}

void sum()
{
    Console.WriteLine("Prvni cislo: ");
    int a = int.Parse(Console.ReadLine());
    
    Console.WriteLine("Druhe cislo: ");
    int b = int.Parse(Console.ReadLine());
    
    Console.WriteLine("Soucet: " + (a + b));
}