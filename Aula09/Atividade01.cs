// Importa o namespace que contem o tipo Complex (numeros complexos)
using System.Numerics;

// Declara as variaveis das constantes da equacao (a, b, c) e do delta
double a, b, c, delta;
// Declara a raiz do delta e as duas raizes da equacao como numeros complexos
Complex raizDelta, x1, x2;

// Pede ao usuario para digitar as constantes a, b e c
Console.WriteLine("Digite as constantes a, b e c, " +
    "separadas pela tecla ENTER: ");

// Le a primeira linha digitada e converte para double, guardando em "a"
a = double.Parse(Console.ReadLine());

// Verifica se "a" e zero (se for, nao e equacao do 2o grau)
if (a == 0)
{
    // Mostra mensagem de erro explicando que a deve ser diferente de 0
    Console.WriteLine("Uma equacao quadratica " +
        "necessita que o valor de a " +
        "seja diferente de 0");
    // Encerra o programa sem continuar os calculos
    return;
}

// Le a segunda linha digitada e converte para double, guardando em "b"
b = double.Parse(Console.ReadLine());
// Le a terceira linha digitada e converte para double, guardando em "c"
c = double.Parse(Console.ReadLine());

// Calcula o discriminante (delta) pela formula b^2 - 4ac
delta = (b * b) - 4 * a * c;

// Uma conta so, para qualquer delta
// Calcula a raiz quadrada de delta usando Complex.Sqrt (funciona mesmo se delta for negativo)
raizDelta = Complex.Sqrt(delta);
// Calcula a primeira raiz pela formula de Bhaskara: (-b + raizDelta) / 2a
x1 = (-b + raizDelta) / (2 * a);
// Calcula a segunda raiz pela formula de Bhaskara: (-b - raizDelta) / 2a
x2 = (-b - raizDelta) / (2 * a);

// Se delta for maior ou igual a zero, as raizes sao reais
if (delta >= 0)
{
    // Mostra as raizes usando apenas a parte real (x1.Real e x2.Real)
    Console.WriteLine($"As raizes para {a}, {b} e {c} " +
        $"sao {x1.Real} e {x2.Real}.");
}
// Caso contrario (delta negativo), as raizes sao complexas
else
{
    // Avisa que as raizes sao complexas
    Console.WriteLine("Voce tem duas raizes complexas");

    // Cabecalho mostrando os coeficientes usados
    Console.WriteLine($"As raizes para {a}, {b} e {c} sao:");
    // Mostra a primeira raiz no formato "parte real + parte imaginaria i"
    Console.WriteLine($"x1 = {x1.Real} + {x1.Imaginary}i");
    // Mostra a segunda raiz; usa -x2.Imaginary para exibir o sinal correto (o conjugado)
    Console.WriteLine($"x2 = {x2.Real} - {-x2.Imaginary}i");
}