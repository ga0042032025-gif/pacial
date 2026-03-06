// Moto.cs - Clase hija que hereda de Vehiculo
namespace ParcialesPOO
{
    public class Moto : Vehiculo
    {
        // Atributo adicional
        public int Cilindraje { get; set; }

        // Constructor
        public Moto(string marca, string modelo, int anio, int cilindraje)
            : base(marca, modelo, anio)   // llama al constructor de Vehiculo
        {
            Cilindraje = cilindraje;
        }

        // Sobrescritura de MostrarInformacion()
        public override void MostrarInformacion()
        {
            Console.WriteLine("[ MOTO ]");
            base.MostrarInformacion();    // reutiliza la lógica de la clase base
            Console.WriteLine($"  Cilindraje: {Cilindraje} cc");
        }

        // Sobrescritura de Encender()
        public override void Encender()
        {
            Console.WriteLine($"🏍️  La moto {Marca} {Modelo} enciende de un patadón y vibra con fuerza.");
        }
    }
}
