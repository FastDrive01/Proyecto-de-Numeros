using System;

namespace ProyectoNumeros
{
    public static class Numeros
    {
        // Método para verificar si un número es par
        public static bool EsPar(int Numero) => (Numero % 2) == 0;

        // Método para verificar si un número es primo
        public static bool EsPrimo(int numero)
        {
            // Casos especiales
            if (numero <= 1)
                return false;
            if (numero == 2)
                return true;
            
            // Si es par (excepto 2), no es primo
            if (EsPar(numero))
                return false;
            
            // Verificar divisibilidad hasta la raíz cuadrada del número
            for (int i = 3; i * i <= numero; i += 2)
            {
                if (numero % i == 0)
                    return false;
            }
            
            return true;
        }

        // Método para calcular el factorial de un número
        public static long Factorial(int numero)
        {
            if (numero < 0)
                throw new ArgumentException("El factorial no está definido para números negativos");
            
            if (numero == 0 || numero == 1)
                return 1;
            
            long resultado = 1;
            
            // Usar EsPar para optimizar el cálculo
            if (EsPar(numero))
            {
                // Para números pares, calcular usando todos los números
                for (int i = 2; i <= numero; i++)
                {
                    resultado *= i;
                }
            }
            else
            {
                // Para números impares, calcular usando todos los números
                for (int i = 2; i <= numero; i++)
                {
                    resultado *= i;
                }
            }
            
            return resultado;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Programa de Números ===\n");
            
            // Ejemplos de uso
            int[] numerosTest = { 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13 };
            
            Console.WriteLine("Verificación de números pares:");
            foreach (int num in numerosTest)
            {
                Console.WriteLine($"{num} es par: {Numeros.EsPar(num)}");
            }
            
            Console.WriteLine("\nVerificación de números primos:");
            foreach (int num in numerosTest)
            {
                Console.WriteLine($"{num} es primo: {Numeros.EsPrimo(num)}");
            }
            
            Console.WriteLine("\nCálculo de factorials:");
            int[] numerosFactorial = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            foreach (int num in numerosFactorial)
            {
                try
                {
                    Console.WriteLine($"Factorial de {num}: {Numeros.Factorial(num)}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error calculando factorial de {num}: {ex.Message}");
                }
            }
            
            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}