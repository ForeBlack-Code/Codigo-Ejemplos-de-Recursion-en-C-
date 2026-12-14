namespace Actividad_3;
using System;

public class IsPrimo
{
    public static void Ejecutar3()
    {
        Program.Mensaje("Ingresa el un numero entero positivo");
        int numero = Comprobar();
        if (numero <= 1)
        {
            Program.Mensaje($"{numero} no es primo.");
        }
        else if (primo(numero))
        {
            Program.Mensaje($"{numero} es un número primo.");
        }
        else
        {
            Program.Mensaje($"{numero} no es un número primo.");
        }
        
        
    }

    static int Comprobar()
    {
        string Text = Console.ReadLine();
        if (int.TryParse(Text, out int numero))
        {
            return numero;
        }
        else
        {
            Program.Mensaje($"Entrada no valida");
            return Comprobar();
        }
    }

    static bool primo(int n, int i = 3)
    {
        if (n <= 1) return false;
        if (n == 2) return true;
        if (n % 2 == 0) return false;

        if (i > (int)Math.Sqrt(n)) return true;
        if (n % i == 0) return false;

        return primo(n, i + 2);
    }
    
}