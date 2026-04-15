//Valida un código postal de 5 dígitos (ej. 12345).

using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        string codigo= "12345";
        string patron= @"^\d{5}$";

        if (Regex.IsMatch(codigo, patron))
        {
            System.Console.WriteLine("Codigo correcto");
        }
        else
        {
            System.Console.WriteLine("codigo incorrecto");
        }












    }









}
