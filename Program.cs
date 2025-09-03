using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Conversor de Romanos a Decimal ===");
        Console.Write("Ingresa un número romano: ");
        string romano = Console.ReadLine().ToUpper();

        try
        {
            int decimalValue = RomanoADecimal(romano);
            Console.WriteLine($"El valor decimal de {romano} es: {decimalValue}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }

    static int RomanoADecimal(string romano)
    {
        Dictionary<char, int> valores = new Dictionary<char, int>
        {
            {'I', 1 },
            {'V', 5 },
            {'X', 10 },
            {'L', 50 },
            {'C', 100 },
            {'D', 500 },
            {'M', 1000 }
        };

        int total = 0;
        int prevValue = 0;

        for (int i = romano.Length - 1; i >= 0; i--)
        {
            if (!valores.ContainsKey(romano[i]))
                throw new ArgumentException("El número romano contiene caracteres inválidos.");

            int valorActual = valores[romano[i]];

            if (valorActual < prevValue)
                total -= valorActual;
            else
                total += valorActual;

            prevValue = valorActual;
        }

        return total;
    }
}
