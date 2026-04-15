//Valida una URL (ej. http://www.ejemplo.com/)
using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        string url = "http://www.ejemplo.com/";
        string patron = @"^https?:\/\/(www\.)?\w+\.\w+\/?$";

        //^ indica el inicio, https? permite http o https, :\/\/ representa “://”, (www\.)? indica que www es opcional, \w+ es el dominio, \. es el punto, \w+ es la extensión como com o es, \/? hace opcional la barra final y $ indica el final de la cadena.

        if (Regex.IsMatch(url, patron))
        {
            Console.WriteLine("URL válida");
        }
        else
        {
            Console.WriteLine("URL no válida");
        }
    }
}