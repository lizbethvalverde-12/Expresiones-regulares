//3Valida una fecha en formato día/mes/año ej. 29/02/2024).

using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        string fecha= "29/02/2024";
        string patron=@"^\d{2}/\d{2}/\d{2,4}$";
        //@lee literalmente eso, ^=>inicio dde la cadena, \d digitos exactamente 2, / literal con hace falta escapar eso porque no tiene ningun significado enRegex, el 2,4 significa 2 || 4 digitos,  finaliza la cadena con $. 

        if (Regex.IsMatch(fecha, patron))
        {
            System.Console.WriteLine("formato correcto");
        }
        else
        {
            System.Console.WriteLine("Formato incorrecto");
        }








    }












}
