double weight, height, result;

Console.WriteLine("Zadejte vahu v kg");
weight = double.Parse(Console.ReadLine());

Console.WriteLine("Zadejte vysku v cm");
height = double.Parse(Console.ReadLine());

height /= 100;

result = weight / (height * height);

if (result <= 18.5)
{
    Console.WriteLine($"BMI: {result} (Podvaha)");
} else if (result <= 25)
{
    Console.WriteLine($"BMI: {result} (Idealni vaha!)");
} else if (result <= 30)
{
    Console.WriteLine($"BMI: {result} (Nadvaha!)");
} else if (result <= 35)
{
    Console.WriteLine($"BMI: {result} (obezita prvního stupně !)");
} else if (result <= 40)
{
    Console.WriteLine($"BMI: {result} (obezita druhého stupně !)");
}
else
{
    Console.WriteLine($"BMI: {result} (obezita třetího stupně (též morbidní obezita))");
}
