using System;
using System.Collections.Generic;
namespace e1_pilares_POO_individual.Clases_ejercicio01_encapsulamiento;
class Program {
	public static void Main(string[] args)
	{
   		Console.WriteLine("*************** EJERCICIOS INTRODUCCION A POO ***************");
		// EncapsulamientoEjercicio_01(); // Comentado para enfocarnos en el ejercicio 2
		EncapsulamientoEjercicio_02();
   		Console.WriteLine("*************** EJERCICIOS INTRODUCCION A POO ***************");
	}
	private static void EncapsulamientoEjercicio_01()
	{
		Console.WriteLine("\n--- Probando la clase E1_empleado ---");

		E1_empleado empleado = new E1_empleado();

		// Caso 1: Asignar valores válidos
		Console.WriteLine("\n** Caso 1: Asignando valores válidos **");
		empleado.Nombre = "Juan Pérez";
		empleado.Salario = 50000;
		Console.WriteLine($"Nombre del empleado: {empleado.Nombre}");
		Console.WriteLine($"Salario del empleado: {empleado.Salario}");

		// Caso 2: Intentar asignar un nombre inválido (vacío)
		Console.WriteLine("\n** Caso 2: Intentando asignar un nombre inválido **");
		Console.WriteLine("Intentando asignar un nombre vacío...");
		empleado.Nombre = ""; 
		Console.WriteLine($"El nombre del empleado sigue siendo: {empleado.Nombre}");

		// Caso 3: Intentar asignar un salario inválido (cero)
		Console.WriteLine("\n** Caso 3: Intentando asignar un salario inválido **");
		Console.WriteLine("Intentando asignar un salario de 0...");
		empleado.Salario = 0;
		Console.WriteLine($"El salario del empleado sigue siendo: {empleado.Salario}");
		
		Console.WriteLine("\n--- Fin de la prueba ---");
	}

	private static void EncapsulamientoEjercicio_02()
	{
		Console.WriteLine("\n--- Probando la clase E2_cuentaMonetaria ---");
		E2_cuentaMonetaria miCuenta = new E2_cuentaMonetaria();
		Console.WriteLine($"Saldo inicial: GTQ{miCuenta.SaldoActual}");

		// Caso 1: Depósito inválido (valor no positivo)
		Console.WriteLine("\n** Caso 1: Depósito inválido **");
		miCuenta.Deposito(-100);
		Console.WriteLine($"Saldo actual: GTQ{miCuenta.SaldoActual}");
		
		// Caso 2: Depósito Válido
		Console.WriteLine("\n** Caso 2: Depósito válido **");
		miCuenta.Deposito(4000);
		Console.WriteLine($"Saldo actual: GTQ{miCuenta.SaldoActual}");

		// Caso 3: Retiro con saldo insuficiente
		Console.WriteLine("\n** Caso 3: Retiro con saldo insuficiente **");
		miCuenta.Retiro(5000);
		Console.WriteLine($"Saldo actual: GTQ{miCuenta.SaldoActual}");

		// Caso 4: Retiro que excede el límite diario inicial
		Console.WriteLine("\n** Caso 4: Retiro que excede el límite diario **");
		miCuenta.Retiro(3001);
		Console.WriteLine($"Saldo actual: GTQ{miCuenta.SaldoActual}");
		
		// Caso 5: Retiro válido
		Console.WriteLine("\n** Caso 5: Retiro válido **");
		miCuenta.Retiro(1500);
		Console.WriteLine($"Saldo actual: GTQ{miCuenta.SaldoActual}");
		
		// Caso 6: Segundo retiro válido (no excede el límite restante)
		Console.WriteLine("\n** Caso 6: Segundo retiro válido **");
		miCuenta.Retiro(1000); // Límite restante: 3000 - 1500 = 1500. Esto es válido.
		Console.WriteLine($"Saldo actual: GTQ{miCuenta.SaldoActual}");

		// Caso 7: Tercer retiro que excede el límite diario restante
		Console.WriteLine("\n** Caso 7: Tercer retiro que excede límite **");
		miCuenta.Retiro(600); // Límite restante: 1500 - 1000 = 500. Esto debe fallar.
		Console.WriteLine($"Saldo actual: GTQ{miCuenta.SaldoActual}");

		Console.WriteLine("\n--- Fin de la prueba ---");
	}
}