//Maksym Kotlin!!!
int setPlayerA = 0;
int setPlayerB = 0;
int gamePlayerA = 0;
int gamePlayerB = 0;
int? bodPlayerA = 0;
int? bodPlayerB = 0;
string bodCounter;
string AveragmentA = " ";
string AveragmentB = " ";

Console.WriteLine("Zadejte pocet gamu:");
int pocetGamu = int.Parse(Console.ReadLine());

while (true)
{
    Console.WriteLine($"SETY: {setPlayerA} - {setPlayerB}");
    Console.WriteLine($"GAMY: {gamePlayerA} - {gamePlayerB}");
    Console.WriteLine($"BODY: {bodPlayerA}{AveragmentA}-{AveragmentB}{bodPlayerB}");
    bodCounter = Console.ReadLine();
    if (bodCounter == "a" && bodPlayerA < 30)
    {
        bodPlayerA += 15;
    } else if (bodCounter == "a" && bodPlayerA == 30)
    {
        bodPlayerA += 10;
    } else if (bodCounter == "a" && bodPlayerA == 40 && bodPlayerB == 40)
    {
        bodPlayerA = null;
        AveragmentA = "A ";
    } else if (bodCounter == "b" && bodPlayerA == null && bodPlayerB == 40)
    {
        bodPlayerA = 40;
        AveragmentA = " ";
    } else if (bodCounter == "a" && bodPlayerA == 40 && AveragmentA == " ")
    {
        gamePlayerA += 1;
        bodPlayerA = 0;
        bodPlayerB = 0;
        AveragmentA = " ";
        AveragmentB = " ";
    } else if (bodCounter == "a" && bodPlayerA == null && AveragmentA == "A " && bodPlayerB == 40)
    {
        gamePlayerA += 1;
        bodPlayerA = 0;
        bodPlayerB = 0;
        AveragmentA = " ";
        AveragmentB = " ";
    } else if (bodCounter == "b" && bodPlayerB < 30)
    {
        bodPlayerB += 15;
    } else if (bodCounter == "b" && bodPlayerB == 30)
    {
        bodPlayerB += 10;
    } else if (bodCounter == "b" && bodPlayerB == 40 && bodPlayerA == 40)
    {
        bodPlayerB = null;
        AveragmentB = "A ";
    } else if (bodCounter == "a" && bodPlayerB == null && bodPlayerA == 40)
    {
        bodPlayerB = 40;
        AveragmentB = " ";
    } else if (bodCounter == "b" && bodPlayerB == 40 && AveragmentA == " ")
    {
        gamePlayerB += 1;
        bodPlayerA = 0;
        bodPlayerB = 0;
        AveragmentA = " ";
        AveragmentB = " ";
    } else if (bodCounter == "b" && bodPlayerB == null && AveragmentB == "A " && bodPlayerA == 40)
    {
        gamePlayerB += 1;
        bodPlayerA = 0;
        bodPlayerB = 0;
        AveragmentA = " ";
        AveragmentB = " ";
    }
    else
    {
        Console.WriteLine("Chyba! Zadejte spravne pismeno (a nebo b)!");
        Console.WriteLine("Enter pro pokracovani...");
        Console.ReadLine();
    }


    if (gamePlayerA >= pocetGamu && gamePlayerA - gamePlayerB >= 2)
    {
        setPlayerA += 1;
        gamePlayerA = 0;
        gamePlayerB = 0;
    }
    
    if (gamePlayerB >= pocetGamu && gamePlayerB - gamePlayerA >= 2)
    {
        setPlayerB += 1;
        gamePlayerA = 0;
        gamePlayerB = 0;
    }

    if (setPlayerA == 2)
    {
        Console.Clear();
        Console.WriteLine($"SETY: {setPlayerA} - {setPlayerB}");
        Console.WriteLine($"GAMY: {gamePlayerA} - {gamePlayerB}");
        Console.WriteLine("Player A vyhral!!!");
        break;
    }
    
    if (setPlayerB == 2)
    {
        Console.Clear();
        Console.WriteLine($"SETY: {setPlayerA} - {setPlayerB}");
        Console.WriteLine($"GAMY: {gamePlayerA} - {gamePlayerB}");
        Console.WriteLine("Player B vyhral!!!");
        break;
    }
    Console.Clear();
}