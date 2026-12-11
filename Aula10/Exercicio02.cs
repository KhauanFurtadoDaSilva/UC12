using System;
using System.Globalization;

namespace MediaDaTurma
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

            // 1. Variáveis e entrada
            Console.Write("Quantas notas? ");
            int n = int.Parse(Console.ReadLine());

            double soma = 0;

            // 2. Processamento
            for (int i = 1; i <= n; i++)
            {
                Console.Write($"Nota {i}: ");
                double nota = double.Parse(Console.ReadLine());
                soma += nota; // Acumula o valor total
            }

            // 3. Saída
            double media = soma / n;
            string situacao = media >= 7 ? "Aprovado" : "Reprovado";

            // O enunciado mostra a saída com o número da média formatado
            Console.WriteLine($"Média {media} - {situacao}");
        }
    }
}