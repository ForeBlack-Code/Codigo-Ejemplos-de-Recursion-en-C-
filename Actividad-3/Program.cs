namespace Actividad_3;
using System;

public class Program
{
    static void Main(string[] args)
    {
        string opcion;
        do
        {
            Mensaje(" ");
            Mensaje("=== Ejemplos de recursion ===");
            Mensaje("1. Potencia");
            Mensaje("2. SumarCadena");
            Mensaje("3. ComprobarPrimo");
            Mensaje("4. BuscarArreglo");
            Mensaje("5. Factorial");
            Mensaje("6. ArregloInverso");
            Mensaje("7. Palindromo");
            Mensaje("0. Salir");
            opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    potencia.Ejecutar();
                    break;
                case "2":
                    SumaCadena.Ejecutar2();
                    break;
                case "3":
                    IsPrimo.Ejecutar3();
                    break;
                case "4":
                    BuscarArreglo.Ejecutar4();
                    break;
                case "5":
                    Factorial.Ejecutar5();
                    break;
                case "6":
                    ArregloInverso.Ejecutar6();
                    break;
                case "7":
                    Palindromo.Ejecutar7();
                    break;
                case "0":
                    break;
                default:
                    Mensaje("Opcion invalida");
                    break;
            }
        } while (opcion != "0");
    }
    public static void Mensaje(string mostrar)
    {
        Console.WriteLine(mostrar);
    }
}