//Valida una palabra que contenga solo letras, sin números ni caracteres especiales (ej. "Hola").

using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        string palabra = "Hola";
        string patron = @"^[A-Za-z]+$";
        //@que lo lea literalmente, ^ =>inicio de cadena, rango de A-Z mayu y minu, se pone + para que permita 1 || mas letras, $=> finaliza la cadena

        if (Regex.IsMatch(palabra,patron))
        {
            System.Console.WriteLine("Formato correcto:"+ " " + palabra);
        }
        else
        {
            System.Console.WriteLine("Formato incorrecto");
        }

    }

}


