//ukol 1

const int velikostPole = 10;
int[] cisla = new int[velikostPole];
int[] opacneCisla = new int[velikostPole];

for (int i = 0; i < velikostPole; i++)
{
    Console.WriteLine("Zadejte cislo" + (i + 1));
    cisla[i] = int.Parse(Console.ReadLine());
}

Console.WriteLine();
Console.WriteLine();

foreach (var f in cisla)
{
    Console.WriteLine(f);
}

int a = 9;
for (int i = 0; i < velikostPole; i++)
{
    opacneCisla[a] = cisla[i];
    a--;
}

Console.WriteLine();
Console.WriteLine();

foreach (var q in opacneCisla)
{
    Console.WriteLine(q);
}
