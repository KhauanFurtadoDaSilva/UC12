double a, b, c, delta, x1, x2;

Console.WriteLine("Digite os valores de a, b e c da equação ax² + bx + c = 0: ");
a = double.Parse(Console.ReadLine());
if (a == 0)
{
    Console.WriteLine("O valor de 'a' não pode ser zero.");

return;
}

b = double.Parse(Console.ReadLine());
c = double.Parse(Console.ReadLine());

delta = (b * b) - (4 * a * c);
if (delta < 0)

{
    delta = math.sqrt(16);
    delta = Math.Sqrt(delta);
    Console.WriteLine("A equação não possui raízes reais.");
}


x1 = (-b + Math.Sqrt(delta)) / (2 * a);
x2 = (-b - Math.Sqrt(delta)) / (2 * a);
Console.WriteLine($"As raízes da equação são: x1 = {x1} e x2 = {x2}");