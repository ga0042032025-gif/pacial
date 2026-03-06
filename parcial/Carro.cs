// Carro.cs - Clase hija que hereda de Vehiculo
namespace ParcialesPOO
{
    public class Carro : Vehiculo
    {
        // Atributo adicional
        public int NumeroPuertas { get; set; }

        // Constructor
        public Carro(string marca, string modelo, int anio, int numeroPuertas)
            : base(marca, modelo, anio)   // llama al constructor de Vehiculo
        {
            NumeroPuertas = numeroPuertas;
        }

        // Sobrescritura de MostrarInformacion()
        public override void MostrarInformacion()
        {
            Console.WriteLine("[ CARRO ]");
            base.MostrarInformacion();    // reutiliza la lógica de la clase base
            Console.WriteLine($"  Puertas: {NumeroPuertas}");
        }

        // Sobrescritura de Encender()
        public override void Encender()
        {
            Console.WriteLine($"🚗 El carro {Marca} {Modelo} enciende con llave y el motor ruge.");
        }
    }
}
