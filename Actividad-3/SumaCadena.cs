namespace Actividad_3;

using System;
using System.Linq;

public class SumaCadena
{
    public static void Ejecutar2()
    {
        Program.Mensaje("Indique una cadena de numeros, ejemplo 12345");
        string valor = Comprobar();
        Program.Mensaje("Resultado: " + Sumar(valor, 0));
    }

    static string Comprobar()
    {
        string entrada = Console.ReadLine();
        if (entrada.Length > 0 && entrada.All(char.IsDigit))
        {
            return entrada;
        }
        else
        {
            Program.Mensaje("Cadena invalida, Vuelve a intentar");
            return Comprobar();
        }
    }

    static int Sumar(string cadena, int posicion)
    {
        if (posicion == cadena.Length)
        {
            return 0;
        }

        int digito = cadena[posicion] - '0';
        return digito + Sumar(cadena, posicion + 1);
    }
}