using System;

class Program
{ 
    // FUNCIONES DEL EJERCICIO 2
     

    // Función 1: Suma de dos números
    static int Sumar(int a, int b)
    {
        return a + b;
    }

    // Función 2: Mayor o menor de edad
    static string VerificarEdad(int edad)
    {
        if (edad >= 18)
            return "Es mayor de edad";
        else
            return "Es menor de edad";
    }

    // Función 3: Área de un círculo
    static double AreaCirculo(double radio)
    {
        return Math.PI * radio * radio;
    }

    // Función 4: Área de un triángulo
    static double AreaTriangulo(double baseT, double altura)
    {
        return (baseT * altura) / 2;
    }

      

    static void Main(string[] args)
    {
         
        // EJERCICIO 1
         

        Console.WriteLine("=== EJERCICIO 1: ANÁLISIS DE N NÚMEROS ===\n");

        int cantidad, numero;
        int pares = 0, impares = 0, mayores10 = 0, positivos = 0, negativos = 0;

        Console.Write("¿Cuántos números desea introducir?: ");
        cantidad = int.Parse(Console.ReadLine());

        for (int i = 1; i <= cantidad; i++)
        {
            Console.Write($"Introduzca el número {i}: ");
            numero = int.Parse(Console.ReadLine());

            // Par o impar
            if (numero % 2 == 0)
                pares++;
            else
                impares++;

            // Mayor que 10
            if (numero > 10)
                mayores10++;

            // Positivo o negativo
            if (numero > 0)
                positivos++;
            else if (numero < 0)
                negativos++;
        }

        Console.WriteLine("\n--- RESULTADOS DEL EJERCICIO 1 ---");
        Console.WriteLine($"Cantidad de pares: {pares}");
        Console.WriteLine($"Cantidad de impares: {impares}");
        Console.WriteLine($"Cantidad mayores a 10: {mayores10}");
        Console.WriteLine($"Cantidad positivos: {positivos}");
        Console.WriteLine($"Cantidad negativos: {negativos}");

         
        // EJERCICIO 2
         

        Console.WriteLine("\n=== EJERCICIO 2: FUNCIONES ===\n");

        // SUMA
        Console.Write("Introduzca el primer número: ");
        int n1 = int.Parse(Console.ReadLine());

        Console.Write("Introduzca el segundo número: ");
        int n2 = int.Parse(Console.ReadLine());

        Console.WriteLine($"La suma es: {Sumar(n1, n2)}\n");

        // EDAD
        Console.Write("Introduzca su edad: ");
        int edad = int.Parse(Console.ReadLine());

        Console.WriteLine(VerificarEdad(edad) + "\n");

        // ÁREA DEL CÍRCULO
        Console.Write("Introduzca el radio del círculo: ");
        double radio = double.Parse(Console.ReadLine());

        Console.WriteLine($"El área del círculo es: {AreaCirculo(radio)}\n");

        // ÁREA DEL TRIÁNGULO
        Console.Write("Introduzca la base del triángulo: ");
        double baseT = double.Parse(Console.ReadLine());

        Console.Write("Introduzca la altura del triángulo: ");
        double altura = double.Parse(Console.ReadLine());

        Console.WriteLine($"El área del triángulo es: {AreaTriangulo(baseT, altura)}\n");

        Console.WriteLine("Presione cualquier tecla para salir...");
        Console.ReadKey();
    }
}
