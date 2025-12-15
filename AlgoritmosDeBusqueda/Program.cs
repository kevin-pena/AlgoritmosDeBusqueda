using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        const int TAMANIO = 20;
        List<int> datos = new List<int>();
        Random random = new Random();

        // Generar datos aleatorios
        for (int i = 0; i < TAMANIO; i++)
            datos.Add(random.Next(1, 101));

        Console.WriteLine("Lista generada:");
        MostrarLista(datos);

        Console.Write("\nIngrese el número a buscar: ");
        int objetivo = int.Parse(Console.ReadLine());

        // Búsqueda secuencial
        int posSecuencial = BusquedaSecuencial(datos, objetivo);
        MostrarResultado("Búsqueda Secuencial", posSecuencial);

        // Ordenar para búsquedas avanzadas
        datos.Sort();
        Console.WriteLine("\nLista ordenada:");
        MostrarLista(datos);

        // Búsqueda binaria
        int posBinaria = BusquedaBinaria(datos, objetivo);
        MostrarResultado("Búsqueda Binaria", posBinaria);

        // Búsqueda por interpolación
        int posInterpolacion = BusquedaInterpolacion(datos, objetivo);
        MostrarResultado("Búsqueda por Interpolación", posInterpolacion);

        // Búsqueda por hashing
        bool encontradoHash = BusquedaHash(datos, objetivo);
        Console.WriteLine($"Búsqueda Hashing: {(encontradoHash ? "Elemento encontrado" : "Elemento no encontrado")}");

        // Búsqueda con LINQ
        bool encontradoLinq = BusquedaLinq(datos, objetivo);
        Console.WriteLine($"Búsqueda LINQ: {(encontradoLinq ? "Elemento encontrado" : "Elemento no encontrado")}");

        Console.ReadKey();
    }

    static int BusquedaSecuencial(List<int> lista, int valor)
    {
        for (int i = 0; i < lista.Count; i++)
            if (lista[i] == valor)
                return i;
        return -1;
    }

    static int BusquedaBinaria(List<int> lista, int valor)
    {
        int inicio = 0;
        int fin = lista.Count - 1;

        while (inicio <= fin)
        {
            int medio = (inicio + fin) / 2;

            if (lista[medio] == valor)
                return medio;
            else if (lista[medio] < valor)
                inicio = medio + 1;
            else
                fin = medio - 1;
        }
        return -1;
    }

    static int BusquedaInterpolacion(List<int> lista, int valor)
    {
        int bajo = 0;
        int alto = lista.Count - 1;

        while (bajo <= alto && valor >= lista[bajo] && valor <= lista[alto])
        {
            if (bajo == alto)
                return lista[bajo] == valor ? bajo : -1;

            int pos = bajo + ((valor - lista[bajo]) * (alto - bajo) /
                     (lista[alto] - lista[bajo]));

            if (lista[pos] == valor)
                return pos;
            else if (lista[pos] < valor)
                bajo = pos + 1;
            else
                alto = pos - 1;
        }
        return -1;
    }

    static bool BusquedaHash(List<int> lista, int valor)
    {
        HashSet<int> hash = new HashSet<int>(lista);
        return hash.Contains(valor);
    }

    static bool BusquedaLinq(List<int> lista, int valor)
    {
        return lista.Contains(valor);
    }

    static void MostrarLista(List<int> lista)
    {
        foreach (int n in lista)
            Console.Write(n + " ");
        Console.WriteLine();
    }

    static void MostrarResultado(string metodo, int posicion)
    {
        if (posicion != -1)
            Console.WriteLine($"{metodo}: elemento encontrado en la posición {posicion}");
        else
            Console.WriteLine($"{metodo}: elemento no encontrado");
    }
}
