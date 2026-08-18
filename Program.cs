using System;

namespace DispositivosElectronicos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Telefono telefono = new Telefono
            {
                Marca = "Samsung",
                Modelo = "Galaxy S23",
                EstaEncendido = false
            };

            Laptop laptop = new Laptop
            {
                Marca = "Dell",
                Modelo = "XPS 15",
                EstaEncendido = false,
                NivelBateria = 85
            };

            Console.WriteLine("=================================");
            Console.WriteLine("         ESTADO INICIAL");
            Console.WriteLine("=================================");
            Console.WriteLine();

            telefono.MostrarEstado();
            laptop.MostrarEstado();

            Console.WriteLine("=================================");
            Console.WriteLine("     ENCENDIENDO DISPOSITIVOS");
            Console.WriteLine("=================================");
            Console.WriteLine();

            telefono.Encender();
            telefono.MostrarEstado();

            laptop.Encender();
            laptop.MostrarEstado();

            Console.WriteLine("=================================");
            Console.WriteLine("      APAGANDO DISPOSITIVOS");
            Console.WriteLine("=================================");
            Console.WriteLine();

            telefono.Apagar();
            telefono.MostrarEstado();

            laptop.Apagar();
            laptop.MostrarEstado();

            Console.WriteLine("Programa finalizado.");
        }
    }
}