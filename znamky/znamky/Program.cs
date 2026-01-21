Console.WriteLine("Zadejte znamku:");
int grade = int.Parse(Console.ReadLine());

switch (grade)
{
    case 1:
        Console.WriteLine("Vyborne");
        break;
    case 2:
        Console.WriteLine("Chvalitebne");
        break;
    case 3:
        Console.WriteLine("Dobre");
        break;
    case 4:
        Console.WriteLine("Dostateene");
        break;
    case 5:
        Console.WriteLine("Nedostatecne");
        break;
    default:
        Console.WriteLine("Neplatna znamka");
        break;
}
