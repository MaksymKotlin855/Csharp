Console.WriteLine("Zadejte heslo uzivatele:");
string userPass = Console.ReadLine();
string correctPass = "marek";

if (userPass == correctPass)
{
    Console.WriteLine("Přístup povolen!");
}
else
{
    Console.WriteLine("Přístup zamítnut!");
}