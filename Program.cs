using System;

public class SimuladorTarifaIndrive
{
    public static void Main(string[] args)
    {
        // ── ENTRADA DE DATOS ──────────────────────────────
        Console.WriteLine("========================================");
        Console.WriteLine("       InDrive - Simulador de Tarifa    ");
        Console.WriteLine("========================================");

        Console.Write("Nombre del pasajero: ");
        string nombre = Console.ReadLine() ?? "";

        Console.Write("Distancia del viaje (KM): ");
        double distancia = double.Parse(Console.ReadLine() ?? "0");

        Console.Write("Hora de salida (0 - 23): ");
        int hora = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine("\nTipo de vehículo:");
        Console.WriteLine("  1. Económico");
        Console.WriteLine("  2. Confort");
        Console.WriteLine("  3. Premium");
        Console.WriteLine("  4. Moto");
        Console.Write("Ingrese la opción: ");
        int tipoVehiculo = int.Parse(Console.ReadLine() ?? "0");

        // ── PROCESO ──────────────────────────────────────
        double tarifaBase;
        double costoKm;
        string nombreVehiculo;

        if (tipoVehiculo == 1)
        {
            tarifaBase = 2.00;
            costoKm = 1.50;
            nombreVehiculo = "Económico";
        }
        else if (tipoVehiculo == 2)
        {
            tarifaBase = 3.00;
            costoKm = 2.00;
            nombreVehiculo = "Confort";
        }
        else if (tipoVehiculo == 3)
        {
            tarifaBase = 5.00;
            costoKm = 3.00;
            nombreVehiculo = "Premium";
        }
        else if (tipoVehiculo == 4)
        {
            tarifaBase = 1.50;
            costoKm = 1.00;
            nombreVehiculo = "Moto";
        }
        else
        {
            Console.WriteLine("Opción inválida.");
            return;
        }

        // Regla 1 - Subtotal base
        double subtotal = tarifaBase + costoKm * distancia;

        // Regla 2 - Recargo hora pico (7-9 o 17-20)
        if ((hora >= 7 && hora <= 9) || (hora >= 17 && hora <= 20))
            subtotal = subtotal * 1.30;

        // Regla 3 - Descuento distancia larga (mayor a 15 KM)
        if (distancia > 15)
            subtotal = subtotal * 0.95;

        // Regla 4 - Tarifa mínima
        double tarifa = Math.Max(subtotal, 5.00);

        // Regla 5 - Redondeo
        tarifa = Math.Round(tarifa, 2);

        // ── SALIDA ───────────────────────────────────────
        Console.WriteLine("\n========================================");
        Console.WriteLine("           RESUMEN DEL VIAJE            ");
        Console.WriteLine("========================================");
        Console.WriteLine($"Pasajero    : {nombre}");
        Console.WriteLine($"Vehículo    : {nombreVehiculo}");
        Console.WriteLine($"Distancia   : {distancia} KM");
        Console.WriteLine($"Hora        : {hora}:00 hrs");
        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"TOTAL A PAGAR: S/ {tarifa}");
        Console.WriteLine("========================================");
    }
}