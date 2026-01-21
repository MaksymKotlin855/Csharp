Console.WriteLine("Enter age: ");
int age = int.Parse(Console.ReedLine());

if (age < 18)
{
        Console.WriteLine("Jsi nezleteli");
    } else if (age > 65)
    {
        if (age > 150)
        {
            Console.WriteLine("Jste mrtvola");
        }
        else
        {
            Console.WriteLine("Jste senior");
        }
        
}
else
{
    Console.WriteLine("jste dospeli");
}
