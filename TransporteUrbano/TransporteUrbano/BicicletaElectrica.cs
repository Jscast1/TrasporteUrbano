class BicicletaElectrica : Vehiculo
{
	private double costoEnergiaPorKm;

	public BicicletaElectrica(string placa, int capacidad, double velocidad, double costo)
		: base(placa, capacidad, velocidad)
	{
		costoEnergiaPorKm = costo;
	}

	public override double CalcularCostoViaje()
	{
		return GetKilometrosRecorridos() * costoEnergiaPorKm;
	}

	public override void MostrarInformacion()
	{
		Console.WriteLine($"Bicicleta Electrica - Placa: {GetPlaca()}, Capacidad: {GetCapacidad()}, Velocidad Max: {GetVelocidad()} km/h");
	}
}
