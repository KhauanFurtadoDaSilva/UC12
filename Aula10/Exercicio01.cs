using System;
using System.Globalization;

namespace CalculadoraIMC
{
    class Program
    {
        static void Main(string[] args)
        {
            // Definindo a cultura para usar ponto como separador decimal (ex: 1.75)
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

            // 1. Variáveis e entrada
            Console.Write("Digite o peso (kg): ");
            double peso = double.Parse(Console.ReadLine());

            Console.Write("Digite a altura (m): ");
            double altura = double.Parse(Console.ReadLine());

            // 2. Processamento
            // O cálculo do IMC é: peso / (altura * altura)
            double imc = peso / (altura * altura);
            string classificacao = "";

            // Estrutura de decisão para a classificação
            if (imc < 18.5)
            {
                classificacao = "Abaixo do peso";
            }
            else if (imc >= 18.5 && imc < 25)
            {
                classificacao = "Peso normal";
            }
            else if (imc >= 25 && imc < 30)
            {
                classificacao = "Sobrepeso";
            }
            else // imc >= 30
            {
                classificacao = "Obesidade";
            }

            // 3. Saída (Formatada com uma casa decimal {0:F1})
            Console.WriteLine($"IMC {imc:F1} - {classificacao}");
            
            // Pausa para o console não fechar imediatamente no VS Code
            Console.ReadLine();
        }
    }
}