using System;

namespace DispositivosElectronicos
{
    public class Telefono : IDispositivoElectronico
    {
        public string Marca { get; set; } = "";
        public string Modelo { get; set; } = "";
        public bool EstaEncendido { get; set; }

        public void Encender()
        {
            EstaEncendido = true;
            Console.WriteLine("El teléfono ha sido encendido.");
        }

        public void Apagar()
        {
            EstaEncendido = false;
            Console.WriteLine("El teléfono ha sido apagado.");
        }

        public void MostrarEstado()
        {
            Console.WriteLine("----- TELÉFONO -----");
            Console.WriteLine($"Marca: {Marca}");
            Console.WriteLine($"Modelo: {Modelo}");
            Console.WriteLine($"Estado: {(EstaEncendido ? "Encendido" : "Apagado")}");
            Console.WriteLine();
        }
    }
}