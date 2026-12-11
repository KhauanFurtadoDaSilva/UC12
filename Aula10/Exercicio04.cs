using System;

namespace MiniSistema
{
    class Program
    {
        static void Main(string[] args)
        {
            int opcao = -1;

            // 2. Repetir e encerrar (do-while)
            do
            {
                // 1. Monte o menu
                Console.WriteLine("\n1 - Converter Celsius para Fahrenheit");
                Console.WriteLine("2 - Tabuada");
                Console.WriteLine("3 - Maior de dois números");
                Console.WriteLine("0 - Sair");
                Console.Write("Opção: ");
                
                opcao = int.Parse(Console.ReadLine());

                // 3. Escolha o caminho (switch)
                switch (opcao)
                {
                    case 1:
                        Console.Write("Digite a temperatura em °C: ");
                        double c = double.Parse(Console.ReadLine());
                        double f = (c * 1.8) + 32; // Fórmula do enunciado
                        Console.WriteLine($"{c} °C = {f} °F, e o menu volta");
                        break;

                    case 2:
                        Console.Write("Digite um número para a tabuada: ");
                        int numTabuada = int.Parse(Console.ReadLine());
                        Console.WriteLine($"{numTabuada} x 1 = {numTabuada * 1} ... {numTabuada} x 10 = {numTabuada * 10}, e o menu volta");
                        break;

                    case 3:
                        Console.Write("Digite o primeiro número: ");
                        int num1 = int.Parse(Console.ReadLine());
                        Console.Write("Digite o segundo número: ");
                        int num2 = int.Parse(Console.ReadLine());

                        if (num1 > num2)
                            Console.WriteLine($"O maior é {num1}, e o menu volta");
                        else if (num2 > num1)
                            Console.WriteLine($"O maior é {num2}, e o menu volta");
                        else
                            Console.WriteLine("Os dois são iguais, e o menu volta");
                        break;

                    case 0:
                        Console.WriteLine("Até logo! e o programa termina");
                        break;

                    default:
                        Console.WriteLine("Opção inválida, e o menu volta");
                        break;
                }

            } while (opcao != 0);
        }
    }
}