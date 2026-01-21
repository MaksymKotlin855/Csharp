int i = 1;

while (i < 2)
{
    Console.WriteLine("1 - vyber");
    Console.WriteLine("2 - vklad");
    Console.WriteLine("3 - jina operace");
    
    int userInput = int.Parse(Console.ReadLine());

    if (userInput == 1)
    {
        Console.WriteLine("Kolik chcete vybrat?");
        int uservyber = int.Parse(Console.ReadLine());
    } else if (userInput == 2)
    {
        Console.WriteLine("Kolik chcete vlozit?");
        int uservklad = int.Parse(Console.ReadLine());
    } else if (userInput == 1)
    {
        Console.WriteLine("Chcete zmenit pin?");
        Console.WriteLine("1 - ano");
        Console.WriteLine("2 - ne");
        int userpin = int.Parse(Console.ReadLine());

        if (userpin == 1)
        {
            int usernewpin = int.Parse(Console.ReadLine());
        }
        int uservyber = int.Parse(Console.ReadLine());
    }
}