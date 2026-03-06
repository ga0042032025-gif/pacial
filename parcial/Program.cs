// Program.cs
namespace ParcialesPOO
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===================================");
            Console.WriteLine("   SISTEMA DE VEHÍCULOS - POO      ");
            Console.WriteLine("===================================\n");

            // 1. Crear la lista de vehículos (tipo base para aplicar polimorfismo)
            List<Vehiculo> listaVehiculos = new List<Vehiculo>();

            // 2. Crear objetos de las clases hijas
            Carro carro1 = new Carro("Toyota",  "Corolla", 2021, 4);
            Carro carro2 = new Carro("Ford",    "Mustang", 2023, 2);
            Moto  moto1  = new Moto ("Honda",   "CBR 600", 2022, 600);
            Moto  moto2  = new Moto ("Yamaha",  "MT-07",   2023, 689);

            // 3. Agregar los objetos a la lista
            listaVehiculos.Add(carro1);
            listaVehiculos.Add(carro2);
            listaVehiculos.Add(moto1);
            listaVehiculos.Add(moto2);

            // 4. Recorrer la lista y llamar a los métodos polimórficos
            foreach (Vehiculo v in listaVehiculos)
            {
                Console.WriteLine("-----------------------------------");
                v.MostrarInformacion();   // polimorfismo: cada clase imprime lo suyo
                v.Encender();             // polimorfismo: cada clase enciende a su manera
                Console.WriteLine();
            }

            Console.WriteLine("===================================");
            Console.WriteLine("   FIN DEL PROGRAMA                ");
            Console.WriteLine("===================================");
        }
    }
}
