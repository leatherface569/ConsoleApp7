using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Seleciona un ejercicio");
            Console.WriteLine("Ejercicio 1 – Mayor o menor");
            Console.WriteLine("Ejercicio 2 – Tabla de multiplicar");
            Console.WriteLine("Ejercicio 3 – Contador de pares");

            int opcion = Convert.ToInt32(Console.ReadLine());
            switch (opcion)
            {
                case 1:

            Console.WriteLine("numero1");
            int NUMERO1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("numero2");
            int NUMERO2 = Convert.ToInt32(Console.ReadLine());

            if (NUMERO1 > NUMERO2)
            {
                Console.WriteLine($"Mayor {NUMERO1} ");
            }
            else if (NUMERO2 > NUMERO1)
            {
                Console.WriteLine($"mayor {NUMERO2} ");
            }
            else
            {
                Console.WriteLine("son iguales");
            }
                    break;
                case 2:

            Console.WriteLine("Dame la tabla de multiplicar");
            int tabla = Convert.ToInt32(Console.ReadLine());
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{tabla} x {i}={tabla * i}");
            }
                    break;
                case 3:

            int num = 1;
            int suma = 0;
            while (num <= 20)
            {
                if (num % 2 == 0)
                {
                    suma = suma + num;
                    Console.WriteLine($"Número: {num}, Suma acumulada: {suma}");
                }
                num++;
            }
            Console.WriteLine($"la suma es:{suma}");
                    break;
            }
        }
    }
}

