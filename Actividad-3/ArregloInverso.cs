namespace Actividad_3;
using System;
public class ArregloInverso
{
    public static void Ejecutar6()
    {
        Program.Mensaje("Ingresa la Palabra que quieres invertir: ");
        string texto = Console.ReadLine();
        Program.Mensaje("Palabra invertida: " + inverso(texto, texto.Length));
    }

    static string inverso(string texto, int numero)
    {
        string resultado = "";
        if (numero != 0)
        {
            resultado += texto[numero - 1];
            numero--;
            resultado += inverso(texto, numero);
        }
        return resultado;
    }
}