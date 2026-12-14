namespace Actividad_3;
using System;
public class Factorial
{
    public static void Ejecutar5()
    {
        Program.Mensaje("Ingresa un Numero entero Positivo");
        int numero = Comprobar();
        long resultado = factor(numero, numero);
        Program.Mensaje("Resultado: " + resultado);
    }

    static long factor(long numero, int n)
    {
        if (n > 1)
        {
            numero = numero * (n-1);
            return factor(numero, n-1);
        }
        return numero;
    }

    static int Comprobar()
    {
        int num;
        string text = Console.ReadLine();
        if (int.TryParse(text, out num) && num >= 1 && num <= 20)
        {
            return num;
        }
        Program.Mensaje("Numero invalido, ingresa un valor de 1 a 20");
        return Comprobar();
    }
}