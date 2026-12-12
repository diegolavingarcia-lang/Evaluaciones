using System;

namespace CS8
{
    class Program
    {
        // Función principal
        static void Main(string[]args)
        {
            // Sesión 25: Introducción a la recursividad
            // Inicialización
            int producto = 1;
            int i = 4;
            while (i >= 1)
            {
                producto *= 1;
                i -= 1;
            }
            Console.WriteLine($"Factorial: {producto}");
            // Recursividad: Cualidad de recursivo
            // Recursivo: [Algo] que se contiene a sí mismo un número definido de veces.
            // Función recursiva: Función que se contiene a sí misma
            //Sintaxis: Función recursiva
            /*
            tipo_dato_devuelto identificador_función(parámetros)
            {
                caso base
                caso recursivo
            }
            */
            // Ejemplo 1: Función recursiva
            int Factorial (int n)
            {
                if (n == 0)
                {
                    return 1;
                }
                else
                {
                    return n * Factorial (n - 1);
                }
            }
            Console.WriteLine($"Factorial: {Factorial(4)}");

            // Sesión 26: Funciones recursivas
            int m = 8;
            // Definición
            int FunciónR(int m, int i)
            {
                // Bloque de instrucciones
                if (i == 1) // Caso base
                {
                    return 1;
                }
                else // Caso recursivo
                {
                    if (m % i == 0)
                    {
                        return 1 + FunciónR(m, i - 1);
                    }
                    else
                    {
                        return 0 + FunciónR(m, i - 10);
                    }
                }
            }
            // Invocación e impresion
            Console.WriteLine($"Devolucion: {FunciónR(m, m)}");

            // Sesión 27: Invcaciones, devoluciones y evaluaciones
            // Escribir las invoaciones, devoluciones y evaluaciones para obtener devolucion impresa.
            int a = 8, b = 9;
            int FunciónS(int a, int b)
            {
                if (a == 0 && b == 0)
                {
                    return 0;
                }
                else
                {
                    if (a > 0)
                    {
                        return a + FunciónS(a - 1, b);
                    }
                    else
                    {
                        return b + FunciónS(a, b - 1);
                    }
                }
            }



            int NP(int n, int p)
            {
                if(n - 1 == 1)
                {
                    return n - 1;
                }
                else
                {
                    if (p % (n - 1) == 0)
                    {
                        return (n - 1) + NP(n - 1, p);
                    }
                    else
                    {
                        return 0 + NP(n - 1, p);
                    }
                }
            }
            // Diego Lavín 331-19
            /*
            NP(28,28) 0 + NP(27,28) 0 + 28 = 28

            NP(27,28) 0 + NP(26,28) 0 + 28 = 28

            NP(26,28) 0 + NP(25,28) 0 + 28 = 28

            NP(25,28) 0 + NP(24,28) 0 + 28 = 28

            NP(24,28) 0 + NP(23,28) 0 + 28 = 28

            NP(23,28) 0 + NP(22,28) 0 + 28 = 28

            NP(22,28) 0 + NP(21,28) 0 + 28 = 28

            NP(21,28) 0 + NP(20,28) 0 + 28 = 28

            NP(20,28) 0 + NP(19,28) 0 + 28 = 28

            NP(19,28) 0 + NP(18,28) 0 + 28 = 28

            NP(18,28) 0 + NP(17,28) 0 + 28 = 28

            NP(17,28) 0 + NP(16,28) 0 + 28 = 28

            NP(16,28) 0 + NP(15,28) 0 + 28 = 28

            NP(15,28) 14 + NP(14,28) 14 + 14 = 28

            NP(14,28) 0 + NP(13,28) 0 + 14 = 14

            NP(13,28) 0 + NP(12,28) 0 + 14 = 14

            NP(12,28) 0 + NP(11,28) 0 + 14 = 14

            NP(11,28) 0 + NP(10,28) 0 + 14 = 14

            NP(10,28) 0 + NP(9,28) 0 + 14 = 14

            NP(9,28) 0 + NP(8,28) 0 + 14 = 14

            NP(8,28) 7 + NP(7,28) 7 + 7 = 14

            NP(7,28) 0 + NP(6,28) 0 + 7 = 7

            NP(6,28) 0 + NP(5,28) 0 + 7 = 7

            NP(5,28) 4 + NP(4,28) 4 + 3 = 7

            NP(4,28) 0 + NP(3,28) 0 + 3 = 3

            NP(3,28) 2 + NP(2,28) 2 + 1 = 3

            NP(2,28) 1 1
            */
        }
    }
}
