using System;

namespace DispositivosElectronicos
{
    public class Laptop : IDispositivoElectronico
    {
        public string Marca { get; set; } = "";
        public string Modelo { get; set; } = "";
        public bool EstaEncendido { get; set; }
        public int NivelBateria { get; set; }

        public void Encender()
        {
            EstaEncendido = true;
            Console.WriteLine("La laptop ha sido encendida.");
        }

        public void Apagar()
        {
            EstaEncendido = false;
            Console.WriteLine("La laptop ha sido apagada.");
        }

        public void MostrarEstado()
        {
            Console.WriteLine("----- LAPTOP -----");
            Console.WriteLine($"Marca: {Marca}");
            Console.WriteLine($"Modelo: {Modelo}");
            Console.WriteLine($"Estado: {(EstaEncendido ? "Encendida" : "Apagada")}");
            Console.WriteLine($"Nivel de batería: {NivelBateria}%");
            Console.WriteLine();
        }
    }
}