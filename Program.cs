using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aulFuncao
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tabuada(3);
        }

        public static void Boas_Vindas(string nome)
        {
            Console.WriteLine($"Seja muito bem vindo {nome}");
        }
        
        public static string Ler_Nome()
        {
            string nome;
            Console.Write("Qual o seu nome: ");
            nome = Console.ReadLine();
            return nome;
        }

        public static int Quadrado(int n)
        {
            int quadrado = n * n;

            return quadrado;
        }

        public static int Cubo(int n)
        {
            int cubo = Quadrado(n) * n;

            return cubo;
        }

        public static double Raiz_Quadrada(int n)
        {
            double raiz = Math.Sqrt(n * n);

            return raiz;
        }

        public static void Tabuada(int n)
        {
            Console.WriteLine($"*********** Tabuada do {n} ***************");
            for (int i = 0; i <= 10; i++)
            {
                Console.WriteLine($"{n} x {i} = {n*i}");
            }
        }

        public static void Macumba(int a)
        {
            int soma = 0;
            for(int i = a; i!= 0; i = i / 10)
            {
                soma = soma + (i % 10);
            }
        }
    }
}
