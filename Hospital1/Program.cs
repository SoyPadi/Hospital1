using System;

class Program
{
    static void Main(string[] args)
    {
        string n;
        int e;
        double p;
        double es;
        string tel;
        string mail;
        string doc;
        string diag;

        Console.ForegroundColor = ConsoleColor.DarkMagenta;
        Console.WriteLine("════════════════════════════════════════════");
        Console.WriteLine("      BIENVENIDO A HOSPITAL LA LUPITA");
        Console.WriteLine("════════════════════════════════════════════");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.DarkGreen;
        Console.WriteLine("Ingrese su nombre completo: ");
        n = Console.ReadLine();

        Console.WriteLine("Ingrese su edad: ");
        e = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Ingrese su peso: ");
        p = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese su estatura: ");
        es = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Ingrese su telefono: ");
        tel = Console.ReadLine();

        Console.WriteLine("Ingrese su correo: ");
        mail = Console.ReadLine();

        Console.WriteLine("Ingrese su doctor asignado: ");
        doc = Console.ReadLine();

        Console.WriteLine("Ingrese su diagnostico anterior: ");
        diag = Console.ReadLine();
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("\n══════════════════════════════════════════════");
        Console.WriteLine("        HOSPITAL LA LUPITA - FICHA MEDICA");
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("► Nombre: " + n);
        Console.WriteLine("► Edad: " + e + " años");
        Console.WriteLine("► Peso: " + p + "kg");
        Console.WriteLine("► Estatura: " + es + "m");
        Console.WriteLine("► Telefono: " + tel);
        Console.WriteLine("► Correo: " + mail);
        Console.WriteLine("► Doctor: " + doc);
        Console.WriteLine("► Diagnostico anterior: " + diag);
        Console.WriteLine("");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.DarkCyan;
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.WriteLine("       AVENIDA CENTRAL NUMERO 520");
        Console.WriteLine("     TELEFONO DE EMERGENCIA: 615412");
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("\nGRACIAS POR CONFIAR EN NUESTROS SERVICIOS");
        Console.ResetColor();
    }
}