//Valida un número decimal con punto (ej. 12.23)
using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        string numero = "12.23";
        string patron = @"^\d+\.\d+$";
        //^\d+\.\d+$ valida un número decimal con punto. El símbolo ^ indica el inicio de la cadena, \d+ representa uno o más dígitos , \. indica el punto decimal obligatorio y \d+ representa uno o más dígitos después del punto,$ fianliza la cadena 

        if (Regex.IsMatch(numero, patron))
        {
            Console.WriteLine("Número decimal válido");
        }
        else
        {
            Console.WriteLine("Número decimal no válido");
        }
    }
}