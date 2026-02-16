using System;

class Program
{
	static void Main()
	{
		// Nombre: José Said Castillo Flores
		// Cuenta: 20231900147

		BusUrbano bus = new BusUrbano("BUS123", 40, 80, 5); // tarifa por km = 5
		Taxi taxi = new Taxi("TAXI456", 4, 120, 20, 10);   // tarifa base 20 + 10 por km
		BicicletaElectrica bici = new BicicletaElectrica("BICI789", 1, 30, 2); // costo energia 2 por km

		// Viaje 1: 10 km
		bus.RecorrerKilometros(10);
		taxi.RecorrerKilometros(10);
		bici.RecorrerKilometros(10);

		// Viaje 2: 30 km
		bus.RecorrerKilometros(30);
		taxi.RecorrerKilometros(30);
		bici.RecorrerKilometros(30);

		// Mostrar resultados
		bus.MostrarInformacion();
		Console.WriteLine($"Costo total viaje: {bus.CalcularCostoViaje()}\n");

		taxi.MostrarInformacion();
		Console.WriteLine($"Costo total viaje: {taxi.CalcularCostoViaje()}\n");

		bici.MostrarInformacion();
		Console.WriteLine($"Costo total viaje: {bici.CalcularCostoViaje()}\n");
	}
}
