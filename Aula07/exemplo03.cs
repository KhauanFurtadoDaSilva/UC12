double a, b, c, delta, x1, x2;

Console.WriteLine("Digite o valor de a, b e c, separados pela tecla Enter: ");
a=double.Parse(Console.ReadLine());
b=double.Parse(Console.ReadLine());
c=double.Parse(Console.ReadLine());

delta = (b*b)-(4*a*c);

x1=(-b+Math.Sqrt(delta))/2*a;
x2=(-b-Math.Sqrt(delta))/2*a;

Console.WriteLine($"As raizes para {a}, {b} e {c} sao {x1} e {x2}. ");