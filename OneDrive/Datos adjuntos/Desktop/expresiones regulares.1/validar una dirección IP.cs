//4Valida una dirección IP en formato IPv4 (ej. 192.168.1.1).
using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        string IP = "192.168.1.1";
        string patron = @"^\d{3}\.\d{3}\.\d{1}\.\d{1}$";

        // esto es igual al ejercicio anterior (2), el problema que tiene es q es  fijo y limitado si queremos un rango seria mas complejo.

        if (Regex.IsMatch(IP, patron))
        {
            System.Console.WriteLine("Formato correcto ");
        }
        else
        {
            System.Console.WriteLine("Formato incorrecto");
        }

    }


}
