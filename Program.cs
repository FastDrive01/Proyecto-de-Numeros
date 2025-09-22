using System;
using System.Collections.Generic;
using System.Linq;

namespace ProyectoNumeros2
{
    public static class Numeros
    {
        // Método original para verificar si un número es par
        public static bool EsPar(int Numero) => (Numero % 2) == 0;

        // Método para verificar si un número es primo utilizando listas para optimización
        public static bool EsPrimo(int numero)
        {
            if (numero <= 1) return false;
            if (numero == 2) return true;
            
            // Utilizar EsPar para descartar números pares rápidamente
            if (EsPar(numero)) return false;
            
            // Crear lista de posibles divisores impares hasta la raíz cuadrada
            List<int> posiblesDivisores = new List<int>();
            for (int i = 3; i * i <= numero; i += 2)
            {
                posiblesDivisores.Add(i);
            }
            
            // Verificar si algún divisor divide exactamente al número
            return !posiblesDivisores.Any(divisor => numero % divisor == 0);
        }

        // Método para calcular factorial con validación usando arreglos
        public static long Factorial(int numero)
        {
            if (numero < 0)
                throw new ArgumentException("El factorial no está definido para números negativos");
            
            // Casos base almacenados en arreglo
            long[] factorialesBase = { 1, 1 }; // 0! = 1, 1! = 1
            
            if (numero <= 1)
                return factorialesBase[numero];
            
            long resultado = 1;
            
            // Crear arreglo con los números del 2 hasta numero
            int[] numerosParaMultiplicar = Enumerable.Range(2, numero - 1).ToArray();
            
            // Multiplicar todos los números del arreglo
            foreach (int num in numerosParaMultiplicar)
            {
                resultado *= num;
            }
            
            return resultado;
        }

        // Método para clasificar un número en diferentes categorías usando listas
        public static Dictionary<string, object> ClasificarNumero(int numero)
        {
            List<string> categorias = new List<string>();
            Dictionary<string, object> resultado = new Dictionary<string, object>();
            
            // Verificar si es par o impar
            bool esPar = EsPar(numero);
            categorias.Add(esPar ? "Par" : "Impar");
            
            // Verificar si es primo
            bool esPrimo = EsPrimo(numero);
            if (esPrimo)
                categorias.Add("Primo");
            
            // Verificar si es perfecto (utilizando listas)
            if (EsPerfecto(numero))
                categorias.Add("Perfecto");
            
            // Calcular factorial si es posible
            long factorial = 0;
            string factorialTexto = "";
            try
            {
                factorial = Factorial(numero);
                factorialTexto = factorial.ToString();
            }
            catch (Exception)
            {
                factorialTexto = "No calculable (número negativo)";
            }
            
            // Llenar el diccionario resultado
            resultado["Numero"] = numero;
            resultado["EsPar"] = esPar;
            resultado["EsImpar"] = !esPar;
            resultado["EsPrimo"] = esPrimo;
            resultado["EsPerfecto"] = EsPerfecto(numero);
            resultado["Categorias"] = categorias;
            resultado["Factorial"] = factorialTexto;
            resultado["FactorialValor"] = factorial;
            
            return resultado;
        }
        
        // Método adicional para verificar si un número es perfecto usando listas
        private static bool EsPerfecto(int numero)
        {
            if (numero <= 1) return false;
            
            List<int> divisores = new List<int>();
            
            // Encontrar todos los divisores propios (menores que el número)
            for (int i = 1; i < numero; i++)
            {
                if (numero % i == 0)
                    divisores.Add(i);
            }
            
            // Un número es perfecto si la suma de sus divisores propios es igual al número
            return divisores.Sum() == numero;
        }
        
        // Método para obtener estadísticas de una lista de números
        public static Dictionary<string, object> ObtenerEstadisticas(List<int> numeros)
        {
            var estadisticas = new Dictionary<string, object>();
            
            if (numeros == null || numeros.Count == 0)
            {
                estadisticas["Error"] = "Lista vacía";
                return estadisticas;
            }
            
            // Separar números en diferentes categorías usando arreglos y listas
            List<int> pares = numeros.Where(n => EsPar(n)).ToList();
            List<int> impares = numeros.Where(n => !EsPar(n)).ToList();
            List<int> primos = numeros.Where(n => EsPrimo(n)).ToList();
            List<int> perfectos = numeros.Where(n => EsPerfecto(n)).ToList();
            
            estadisticas["TotalNumeros"] = numeros.Count;
            estadisticas["CantidadPares"] = pares.Count;
            estadisticas["CantidadImpares"] = impares.Count;
            estadisticas["CantidadPrimos"] = primos.Count;
            estadisticas["CantidadPerfectos"] = perfectos.Count;
            estadisticas["NumerosPares"] = pares;
            estadisticas["NumerosImpares"] = impares;
            estadisticas["NumerosPrimos"] = primos;
            estadisticas["NumerosPerfectos"] = perfectos;
            
            return estadisticas;
        }
    }

    class Program
    {
        private static List<int> numerosIngresados = new List<int>();
        
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("    CLASIFICADOR DE NÚMEROS v2.0");
            Console.WriteLine("========================================\n");
            
            bool continuar = true;
            
            while (continuar)
            {
                MostrarMenu();
                string opcion = Console.ReadLine() ?? "";
                
                switch (opcion.ToLower())
                {
                    case "1":
                        AnalizarNumeroIndividual();
                        break;
                    case "2":
                        AnalizarVariosNumeros();
                        break;
                    case "3":
                        MostrarEstadisticasGenerales();
                        break;
                    case "4":
                        LimpiarHistorial();
                        break;
                    case "5":
                    case "salir":
                        continuar = false;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente nuevamente.\n");
                        break;
                }
            }
            
            Console.WriteLine("\n¡Gracias por usar el Clasificador de Números!");
            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }
        
        static void MostrarMenu()
        {
            Console.WriteLine("MENÚ PRINCIPAL:");
            Console.WriteLine("1. Analizar un número");
            Console.WriteLine("2. Analizar varios números");
            Console.WriteLine("3. Ver estadísticas generales");
            Console.WriteLine("4. Limpiar historial");
            Console.WriteLine("5. Salir");
            Console.WriteLine($"\nNúmeros analizados hasta ahora: {numerosIngresados.Count}");
            Console.Write("\nSelecciona una opción: ");
        }
        
        static void AnalizarNumeroIndividual()
        {
            Console.Write("\nIngresa un número entero: ");
            
            if (int.TryParse(Console.ReadLine(), out int numero))
            {
                // Agregar el número al historial
                numerosIngresados.Add(numero);
                
                // Clasificar el número
                var clasificacion = Numeros.ClasificarNumero(numero);
                
                // Mostrar resultados
                Console.WriteLine($"\nANÁLISIS DEL NÚMERO {numero}:");
                Console.WriteLine("".PadRight(40, '='));
                
                Console.WriteLine($"Número: {clasificacion["Numero"]}");
                Console.WriteLine($"Paridad: {((bool)clasificacion["EsPar"] ? "PAR" : "IMPAR")}");
                Console.WriteLine($"Es Primo: {((bool)clasificacion["EsPrimo"] ? "SÍ" : "NO")}");
                Console.WriteLine($"Es Perfecto: {((bool)clasificacion["EsPerfecto"] ? "SÍ" : "NO")}");
                
                // Mostrar categorías
                var categorias = (List<string>)clasificacion["Categorias"];
                Console.WriteLine($"Categorías: {string.Join(", ", categorias)}");
                
                // Mostrar factorial
                Console.WriteLine($"Factorial: {clasificacion["Factorial"]}");
                
                Console.WriteLine("".PadRight(40, '='));
            }
            else
            {
                Console.WriteLine("Por favor, ingresa un número entero válido.");
            }
            
            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
        }
        
        static void AnalizarVariosNumeros()
        {
            Console.WriteLine("\nANÁLISIS MÚLTIPLE DE NÚMEROS");
            Console.WriteLine("Ingresa números separados por espacios (ej: 1 2 3 4 5):");
            
            string input = Console.ReadLine() ?? "";
            string[] numerosTexto = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            List<int> numerosActuales = new List<int>();
            
            foreach (string numeroTexto in numerosTexto)
            {
                if (int.TryParse(numeroTexto, out int numero))
                {
                    numerosActuales.Add(numero);
                    numerosIngresados.Add(numero);
                }
            }
            
            if (numerosActuales.Count > 0)
            {
                Console.WriteLine($"\nANÁLISIS DE {numerosActuales.Count} NÚMEROS:");
                Console.WriteLine("".PadRight(50, '='));
                
                foreach (int numero in numerosActuales)
                {
                    var clasificacion = Numeros.ClasificarNumero(numero);
                    var categorias = (List<string>)clasificacion["Categorias"];
                    
                    Console.WriteLine($"🔢 {numero,3} → {string.Join(", ", categorias)}");
                }
                
                // Mostrar estadísticas de este grupo
                var stats = Numeros.ObtenerEstadisticas(numerosActuales);
                Console.WriteLine("\nESTADÍSTICAS DE ESTE GRUPO:");
                Console.WriteLine($"Pares: {stats["CantidadPares"]}");
                Console.WriteLine($"Impares: {stats["CantidadImpares"]}");
                Console.WriteLine($"Primos: {stats["CantidadPrimos"]}");
                Console.WriteLine($"Perfectos: {stats["CantidadPerfectos"]}");
                
                Console.WriteLine("".PadRight(50, '='));
            }
            else
            {
                Console.WriteLine("No se pudieron procesar los números ingresados.");
            }
            
            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
        }
        
        static void MostrarEstadisticasGenerales()
        {
            Console.WriteLine("\nESTADÍSTICAS GENERALES");
            Console.WriteLine("".PadRight(40, '='));
            
            if (numerosIngresados.Count == 0)
            {
                Console.WriteLine("No hay números en el historial.");
            }
            else
            {
                var estadisticas = Numeros.ObtenerEstadisticas(numerosIngresados);
                
                Console.WriteLine($"Total de números analizados: {estadisticas["TotalNumeros"]}");
                Console.WriteLine($"Números pares: {estadisticas["CantidadPares"]}");
                Console.WriteLine($"Números impares: {estadisticas["CantidadImpares"]}");
                Console.WriteLine($"Números primos: {estadisticas["CantidadPrimos"]}");
                Console.WriteLine($"Números perfectos: {estadisticas["CantidadPerfectos"]}");
                
                // Mostrar listas detalladas
                var pares = (List<int>)estadisticas["NumerosPares"];
                var primos = (List<int>)estadisticas["NumerosPrimos"];
                var perfectos = (List<int>)estadisticas["NumerosPerfectos"];
                
                if (pares.Count > 0)
                    Console.WriteLine($"\nPares encontrados: [{string.Join(", ", pares.OrderBy(x => x))}]");
                
                if (primos.Count > 0)
                    Console.WriteLine($"Primos encontrados: [{string.Join(", ", primos.OrderBy(x => x))}]");
                
                if (perfectos.Count > 0)
                    Console.WriteLine($"Perfectos encontrados: [{string.Join(", ", perfectos.OrderBy(x => x))}]");
            }
            
            Console.WriteLine("".PadRight(40, '='));
            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
        }
        
        static void LimpiarHistorial()
        {
            Console.Write("\n¿Estás seguro de que quieres limpiar el historial? (s/n): ");
            string respuesta = Console.ReadLine()?.ToLower() ?? "";
            
            if (respuesta == "s" || respuesta == "si" || respuesta == "sí")
            {
                numerosIngresados.Clear();
                Console.WriteLine("Historial limpiado exitosamente.");
            }
            else
            {
                Console.WriteLine("Operación cancelada.");
            }
            
            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}