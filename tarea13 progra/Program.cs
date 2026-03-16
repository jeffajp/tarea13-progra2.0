//Un laboratorio de informática desea desarrollar un programa en C# que permita registrar el rendimiento de varios dispositivos tecnológicos durante pruebas de funcionamiento.
using System;
using System.Collections.Generic;

List<Dispositivos> dispositivo = new List<Dispositivos>();
Console.WriteLine("Cuantos Dispositivos desea agregar: ");
int n = int.Parse(Console.ReadLine());

for (int i = 0; i < n; i++)
{
	Dispositivos d = new Dispositivos();
	Console.WriteLine($"listado de Dispositivos--- ");
	Console.WriteLine("nombre:  "); d.Nombre = Console.ReadLine();
	Console.WriteLine("prueba de rendimiento 1"); d.PruebaRendimiento1 = double.Parse(Console.ReadLine());
	Console.WriteLine("prueba de rendimiento 2"); d.PruebaRendimiento2 = double.Parse(Console.ReadLine());
	Console.WriteLine("prueba de rendimiento 3"); d.PruebaRendimiento3 = double.Parse(Console.ReadLine());
	dispositivo.Add(d);
}

double CalcularRendimiento = 0;
Dispositivos mejor = dispositivo[0];
Console.WriteLine("Listado de dispositivos---");
foreach (Dispositivos d in dispositivo)
{
	d.MostrarDatos();
	CalcularRendimiento += d.CalcularRendimiento();
	if (d.CalcularRendimiento() > mejor.CalcularRendimiento()) { mejor = d; }
}
Console.WriteLine($"\nRendimiento total: {CalcularRendimiento / dispositivo.Count:F2}");
Console.WriteLine("Mejor rendimiento:  ");
mejor.MostrarDatos();




class Dispositivos
{
	public string Nombre;
	public double PruebaRendimiento1;
	public double PruebaRendimiento2;
	public double PruebaRendimiento3;
	

	public double CalcularRendimiento()
	{
		return (PruebaRendimiento1 + PruebaRendimiento2 + PruebaRendimiento3) / 3;
	}
	public string EstadoCompu()
	{
		if (CalcularRendimiento() >= 80)
			return "Dispositivo Optimo  ";
		else 
			return "Necesita Mantenimiento ";
	}
	public void MostrarDatos()
	{
		Console.WriteLine($"nombre del dispositivo {Nombre}---Rendimiento {CalcularRendimiento()}---Estado {EstadoCompu()}");
	}

}

