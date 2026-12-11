using System;
using System.Globalization;

namespace Cofrinho
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;

            // 1. Variáveis e entrada
            Console.Write("Meta: ");
            double meta = double.Parse(Console.ReadLine());

            Console.Write("Depósito mensal: ");
            double deposito = double.Parse(Console.ReadLine());

            double saldo = 0;
            int meses = 0;

            // 2. Processamento
            while (saldo < meta)
            {
                saldo += deposito;
                meses++;
            }

            // 3. Saída
            Console.WriteLine($"Meta em {meses} mes(es), com {saldo}");
        }
    }
}