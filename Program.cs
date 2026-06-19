using AutoDrive;

class Program
{
    static void Main(string[] args)
    {
        List<Vehiculo> vehiculos = new List<Vehiculo>()
        {
            new AutoElectrico("Tesla", 500),
            new Camioneta("Ford", true),
            new AutoElectrico("Nissan", 350),
            new Camioneta("Toyota", false)
        };

        foreach (Vehiculo vehiculo in vehiculos)
        {
            Console.WriteLine(vehiculo.Arrancar());
        }
    }
}