// Vehiculo.cs - Clase Base (proporcionada por el docente)
namespace ParcialesPOO
{
    public class Vehiculo
    {
        // Atributos
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Anio { get; set; }

        // Constructor
        public Vehiculo(string marca, string modelo, int anio)
        {
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
        }

        // Métodos virtuales (pueden ser sobrescritos)
        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"  Marca  : {Marca}");
            Console.WriteLine($"  Modelo : {Modelo}");
            Console.WriteLine($"  Año    : {Anio}");
        }

        public virtual void Encender()
        {
            Console.WriteLine($"El vehículo {Marca} {Modelo} está encendiendo...");
        }
    }
}
