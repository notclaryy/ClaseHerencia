using System;

public class Empleado

{
    public string Nombre { get; set; }
    public double Salario { get; set; }

    public void Saludar ()

        {
        Console.WriteLine($"Hola, mi nombre es {Nombre}.");

        }
}

public class Desarrolar : Empleado
{
    public string Lenguajeprincipal {  get; set; }
    public void MostrarStack()

    {
        Console.WriteLine($"Especialiad: " +
        $"Programacion en {Lenguajeprincipal}");

        Console.WriteLine($"Mi salario es: {Salario} ");       
    }
}

class prgram
{

    static void Main(string[] arg)

    {
       // Instanciacion        
        Desarrolar dev = new Desarrolar();
        //intanciacion
        
        dev.Nombre = "Robert";
        dev.Salario = 3500;
        dev.Lenguajeprincipal = "c#";
        dev.Saludar ();
        dev.MostrarStack();

        Console.ReadKey();
    }

}