namespace Actividad_3;
using System;

public class potencia
{
    public static void Ejecutar()
    {
        Program.Mensaje("Indique los valores de la potencia, ejemplo 3:4");
        string valor = Comprobar();
        int num1 = valor[0] - '0'; 
        int num2 = valor[2] - '0';
        int s = 1;
        Program.Mensaje("Resultado: " + Potencia(num2, num1, s));
    }

    static string Comprobar()
    {
        string entrada = Console.ReadLine();
        char[] c = entrada.ToCharArray();
        if (c.Length == 3 && char.IsDigit(c[0]) && c[1] == ':' && char.IsDigit(c[2]))
        {
            return entrada;
        }
        else
        {
            Program.Mensaje("Numero invalido, Vuelve a intentar");
            return Comprobar();
        }
    }

    static int Potencia(int p, int b, int m)
    {
        int s = 0;
        if (s != p)
        {
            m =m*b;
            p = p - 1;
            return Potencia(p,b,m);
        }
        return m;
    }
}