//Valida un código de color hexadecimal (ej. #A3C1D7).
using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        string color = "#A3C1D7";
        string patron = @"^#[A-Fa-f0-9]{6}$";
        //^ indica el inicio de la cadena y # es obligatorio al principio. [A-Fa-f0-9] permite letras de la A a la F (mayúsculas o minúsculas) y números del 0 al 9, y {6} indica que deben ser exactamente 6 caracteres.

        if (Regex.IsMatch(color, patron))
        {
            Console.WriteLine("Color hexadecimal válido");
        }
        else
        {
            Console.WriteLine("Color hexadecimal no válido");
        }
    }
}