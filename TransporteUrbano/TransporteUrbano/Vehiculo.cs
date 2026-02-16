using System;

abstract class Vehiculo
{
	private string placa;
	private int capacidadPasajeros;
	private double velocidadMaxima;
	private double kilometrosRecorridos;

	public Vehiculo(string placa, int capacidad, double velocidad)
	{
		this.placa = placa;
		capacidadPasajeros = capacidad;
		velocidadMaxima = velocidad;
		kilometrosRecorridos = 0;
	}

	public void RecorrerKilometros(double km)
	{
		kilometrosRecorridos += km;
	}

	public double GetKilometrosRecorridos()
	{
		return kilometrosRecorridos;
	}

	public string GetPlaca() => placa;
	public int GetCapacidad() => capacidadPasajeros;
	public double GetVelocidad() => velocidadMaxima;

	public abstract double CalcularCostoViaje();
	public abstract void MostrarInformacion();
}
