namespace Actividad_3;
using System;
using System.Linq;

public class Palindromo
{
    public static void Ejecutar7()
    {
        Program.Mensaje("Ingrese una palabra, ejemplo reconocer");
        string palabra = Comprobar();

        if (EsPalindromo(palabra.ToLower(), 0, palabra.Length - 1))
        {
            Program.Mensaje(palabra + " es un palindromo");
        }
        else
        {
            Program.Mensaje(palabra + " no es un palindromo");
        }
    }

    static string Comprobar()
    {
        string entrada = Console.ReadLine();
        if (entrada.Length > 0 && entrada.All(char.IsLetter))
        {
            return entrada;
        }
        else
        {
            Program.Mensaje("Palabra invalida, Vuelve a intentar");
            return Comprobar();
        }
    }

    static bool EsPalindromo(string cadena, int inicio, int fin)
    {
        if (inicio >= fin) 
        {
            return true;
        }

        if (cadena[inicio] != cadena[fin])
        {
            return false;
        }

        return EsPalindromo(cadena, inicio + 1, fin - 1);
    }
}