//2.Valida un número de teléfono con formato de 10 dígitos (ej. 123-456-7890)

using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        string numero = "123-456-7890";
        string patron = @"^\d{3}-\d{3}-\d{4}$";
        //@lea exactamente eso, ^=>empieza la cadena, \d{3}=> exactamente 3 digitos ,-literalmete, asi hasta el {4} que es lo mismo pero seria 4 digitos  y el $ indica que la cadena se termino

        if (Regex.IsMatch(numero, patron))
        {
            Console.WriteLine("Número válido");
        }
        else
        {
            Console.WriteLine("Número no válido");
        }
    }
}


