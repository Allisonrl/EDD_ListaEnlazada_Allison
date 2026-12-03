using System;

namespace PracticasDotNet
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== EJERCICIO 1: VOCALES ===");
            string palabra = "Hola cachetes";
            Console.WriteLine($"La palabra '{palabra}' tiene: {Vocales(palabra)} vocales.");

            Console.WriteLine("\n=== EJERCICIO 2: SUMA DE DÍGITOS ===");
            // Secuencia de números enteros positivos
            int[] secuencia = { 15, 19,12, 57 };

            int numeroMayor = secuencia[0];
            int sumaMayor = SumaDigitos(secuencia[0]);

            foreach (int num in secuencia)
            {
                int sumaActual = SumaDigitos(num);
                Console.WriteLine($"Número: {num} -> Suma de sus dígitos: {sumaActual}");

                // Condición para encontrar cuál tiene la suma mayor
                if (sumaActual > sumaMayor)
                {
                    sumaMayor = sumaActual;
                    numeroMayor = num;
                }
            }
            Console.WriteLine($"-> El entero con la suma de dígitos mayor es: {numeroMayor} (Suma: {sumaMayor})");

            Console.WriteLine("\n=== EJERCICIO 3: SUMA DE LOS PRIMEROS N NÚMEROS ===");
            int n = 5;
            Console.WriteLine($"La suma de los primeros {n} números positivos es: {SumaN(n)}");

            // Esta línea es solo para que la consola no se cierre de golpe
            Console.ReadLine();
        }

        // ---------------- MÉTODOS RECURSIVOS ----------------

        // 1) Método recursivo para contar vocales
        static int Vocales(string cadena)
        {
            if (string.IsNullOrEmpty(cadena))
            {
                return 0; // Caso base
            }

            char primeraLetra = char.ToLower(cadena[0]);
            int contar = (primeraLetra == 'a' || primeraLetra == 'e' || primeraLetra == 'i' || primeraLetra == 'o' || primeraLetra == 'u') ? 1 : 0;

            // Llamada recursiva mandando la cadena sin la primera letra
            return contar + Vocales(cadena.Substring(1));
        }

        // 2) Método recursivo para sumar los dígitos de un número
        static int SumaDigitos(int numero)
        {
            if (numero == 0)
            {
                return 0; // Caso base
            }
            return (numero % 10) + SumaDigitos(numero / 10);
        }

        // 3) Método recursivo que suma los primeros n números positivos
        static int SumaN(int n)
        {
            if (n == 0)
            {
                return 0; // Caso base
            }
            return n + SumaN(n - 1);
        }
    }
}