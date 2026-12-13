using System;
using System.Globalization;

namespace PrimeiroProjeto {
    internal class Program {
        static void Main(string[] args) {

            Console.WriteLine("Entre Com Seu Nome Completo :");
            string nome = Console.ReadLine();
            Console.WriteLine("");
            Console.WriteLine(nome);
            Console.WriteLine("");

            Console.WriteLine("Quantos Quartos tem na sua casa ? ");
            int quartos=int.Parse(Console.ReadLine());
            

            Console.WriteLine("Entre com o preço de um Produto");
            double preco = double.Parse(Console.ReadLine(),CultureInfo.InvariantCulture);
           

            Console.WriteLine("Entre seu Último nome , idade e altura (mesma linha )");
            Console.WriteLine("");
            string ultimo_nome = Console.ReadLine();
            int idade = int.Parse(Console.ReadLine());
            double altura = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.WriteLine("");
            Console.WriteLine($"{ultimo_nome}");
            Console.WriteLine($"{idade}");
            Console.WriteLine($"{altura}");



        }
    }
}



