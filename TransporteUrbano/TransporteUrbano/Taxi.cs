class Taxi : Vehiculo
{
	private double tarifaBase;
	private double tarifaPorKm;

	public Taxi(string placa, int capacidad, double velocidad, double baseTarifa, double tarifa)
		: base(placa, capacidad, velocidad)
	{
		tarifaBase = baseTarifa;
		tarifaPorKm = tarifa;
	}

	public override double CalcularCostoViaje()
	{
		return tarifaBase + (GetKilometrosRecorridos() * tarifaPorKm);
	}

	public override void MostrarInformacion()
	{
		Console.WriteLine($"Taxi - Placa: {GetPlaca()}, Capacidad: {GetCapacidad()}, Velocidad Max: {GetVelocidad()} km/h");
	}
}
