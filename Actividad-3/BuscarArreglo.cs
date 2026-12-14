namespace Actividad_3;
using System;

public class BuscarArreglo
{
    public static void Ejecutar4()
    {
        Program.Mensaje("Cuantos numeros tendra el arreglo?");
        int n = Comprobar();
        while (n <= 0)
        {
            Program.Mensaje("Debe ser mayor a 0, Vuelve a intentar");
            n = Comprobar();
        }

        int[] arreglo = new int[n];
        for (int i = 0; i < n; i++)
        {
            Program.Mensaje("Numero para la posicion " + i + ":");
            arreglo[i] = Comprobar();
        }

        Program.Mensaje("Que valor desea buscar?");
        int valor = Comprobar();

        int posicion = Buscar(arreglo, valor, 0);

        if (posicion == -1)
        {
            Program.Mensaje("El valor no existe, resultado: " + posicion);
        }
        else
        {
            Program.Mensaje("El valor esta en la posicion: " + posicion);
        }
    }

    static int Comprobar()
    {
        string entrada = Console.ReadLine();
        if (int.TryParse(entrada, out int numero))
        {
            return numero;
        }
        else
        {
            Program.Mensaje("Numero invalido, Vuelve a intentar");
            return Comprobar();
        }
    }

    static int Buscar(int[] arreglo, int valor, int posicion)
    {
        if (posicion == arreglo.Length)
        {
            return -1;
        }

        if (arreglo[posicion] == valor)
        {
            return posicion;
        }

        return Buscar(arreglo, valor, posicion + 1);
    }
}