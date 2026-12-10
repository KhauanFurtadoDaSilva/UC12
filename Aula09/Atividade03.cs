double a, b;
string op;
 
Console.Write("Primeiro número: ");
a = double.Parse(Console.ReadLine());
Console.Write("Segundo número: ");
b = double.Parse(Console.ReadLine());
Console.Write("Operação (+, -, *, /): ");
op = Console.ReadLine();
 
switch (op)
{
    case "+":
        Console.WriteLine($"Resultado: {a + b}");
        break;
    case "-":
        Console.WriteLine($"Resultado: {a - b}");
        break;
    case "*":
        Console.WriteLine($"Resultado: {a * b}");
        break;
    case "/":
        if (b != 0)
            Console.WriteLine($"Resultado: {a / b}");
        else
            Console.WriteLine("Não existe divisão por zero.");
        break;
    default:
        Console.WriteLine("Operação inválida.");
        break;
}