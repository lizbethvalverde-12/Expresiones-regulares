//Valida un número entero positivo, que puede tener más de un dígito (ej. 123).
using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        string palabra = "123";
        string patron = @"^\d+$";
        //^empieza aquí, \d un o mas digitos, $termina la cadena.

        if (Regex.IsMatch(palabra, patron))
        {
            System.Console.WriteLine("Formato correcto" );
        }
        else
        {
            System.Console.WriteLine("Formato incorrecto");
        }

    }

}
