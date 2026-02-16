class BusUrbano : Vehiculo
{
	private double tarifaPorKm;

	public BusUrbano(string placa, int capacidad, double velocidad, double tarifa)
		: base(placa, capacidad, velocidad)
	{
		tarifaPorKm = tarifa;
	}

	public override double CalcularCostoViaje()
	{
		return GetKilometrosRecorridos() * tarifaPorKm;
	}

	public override void MostrarInformacion()
	{
		Console.WriteLine($"Bus Urbano - Placa: {GetPlaca()}, Capacidad: {GetCapacidad()}, Velocidad Max: {GetVelocidad()} km/h");
	}
}
