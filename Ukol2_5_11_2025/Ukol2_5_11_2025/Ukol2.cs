//Ukol 2
string [] spoluzaci = {"Marek", "Petr", "Dominik", "Vojtech", "Radek"};
string userInput = Console.ReadLine();
bool nalezeno = false; 

for (int i = 0; i < spoluzaci.Length; i++)
{
    if (userInput == spoluzaci[i])
    {
        Console.WriteLine($"Ano, {spoluzaci[i]} je v seznamu na {i}. miste.");
        nalezeno = true;
        break;
    }
}

if (!nalezeno)
{
    Console.WriteLine($"Ne, {userInput} v seznamu neni.");
}