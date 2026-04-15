//1.Valida una dirección de correo electrónico (ej. usuario@dominio.com).

using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        string gmail = "usuario@dominio.co";
        string patron = @"^\w+@\w+\.\w{2,3}$";
        //@ no hace falta escapar, indica el inicio de la cadena ^, \w+@  1 o mas caracteres seguido de un @, escapar el punto, \w{2,3} caracteress pero en este caso seria exactamente 2 o 3 caracteres para poder poner .es ||.com y finaliza la cadena$.

        if (Regex.IsMatch(gmail, patron)) 
            Console.WriteLine("Gmail Válido");
        else
            Console.WriteLine("Gmail no válido");
    }

    
}