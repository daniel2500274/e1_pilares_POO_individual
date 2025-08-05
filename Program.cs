using System;
using System.Collections.Generic;
namespace e1_pilares_POO_individual.Clases_ejercicio01_encapsulamiento;
class Program {
	public static void Main(string[] args)
	{
   		Console.WriteLine("*************** EJERCICIOS INTRODUCCION A POO ***************");
		EncapsulamientoEjercicio_01();
        HerenciaEjercicio_01(); // Pruebas para las clases derivadas Gerente y Desarrollador
		EncapsulamientoEjercicio_02();
		HerenciaEjercicio_02();
		EncapsulamientoEjercicio_03();
		HerenciaEjercicio_03();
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
		miCuenta.Retiro(1000);  
		Console.WriteLine($"Saldo actual: GTQ{miCuenta.SaldoActual}");

		// Caso 7: Tercer retiro que excede el límite diario restante
		Console.WriteLine("\n** Caso 7: Tercer retiro que excede límite **");
		miCuenta.Retiro(600);  
		Console.WriteLine($"Saldo actual: GTQ{miCuenta.SaldoActual}");

		Console.WriteLine("\n--- Fin de la prueba ---");
	}

	private static void EncapsulamientoEjercicio_03()
	{
		Console.WriteLine("\n--- Probando la clase E3_vehiculo ---");
		E3_vehiculo miVehiculo = new E3_vehiculo();

		// Caso 1: Verificar estado inicial
		Console.WriteLine("\n** Caso 1: Estado inicial del vehículo **");
		Console.WriteLine($"El vehículo está encendido: {miVehiculo.Encendido}");

		// Caso 2: Encender el vehículo
		Console.WriteLine("\n** Caso 2: Encendiendo el vehículo **");
		miVehiculo.Encender();
		Console.WriteLine($"El vehículo está encendido: {miVehiculo.Encendido}");

		// Caso 3: Apagar el vehículo
		Console.WriteLine("\n** Caso 3: Apagando el vehículo **");
		miVehiculo.Apagar();
		Console.WriteLine($"El vehículo está encendido: {miVehiculo.Encendido}");

		// Caso 4: Intentar apagar un vehículo ya apagado
		Console.WriteLine("\n** Caso 4: Intentando apagar un vehículo ya apagado **");
		miVehiculo.Apagar();
		Console.WriteLine($"El vehículo está encendido: {miVehiculo.Encendido}");

		Console.WriteLine("\n--- Fin de la prueba ---");
	}
	private static void HerenciaEjercicio_01()
    {
        Console.WriteLine("\n--- Probando las clases E2_01_gerente y E2_02_desarrollador ---");

        // --- Pruebas para la clase Gerente ---
        Console.WriteLine("\n** Probando la clase Gerente **");
        E2_01_gerente gerente = new E2_01_gerente();
        gerente.Nombre = "Ana Fuentes";
        gerente.Salario = 85000;
        Console.WriteLine($"Gerente creado: {gerente.Nombre} con salario de {gerente.Salario}");

        // Caso 1: Tomar una decisión válida
        Console.WriteLine("\n* Caso 1: Tomando una decisión válida *");
        gerente.TomarDesision("Contratar nuevo personal para el equipo de ventas.");

        // Caso 2: Intentar tomar una decisión vacía
        Console.WriteLine("\n* Caso 2: Intentando tomar una decisión inválida (vacía) *");
        gerente.TomarDesision("   ");  

        // --- Pruebas para la clase Desarrollador ---
        Console.WriteLine("\n** Probando la clase Desarrollador **");
        E2_02_desarrollador desarrollador = new E2_02_desarrollador();
        desarrollador.Nombre = "Carlos Ramírez";
        desarrollador.Salario = 60000;
        Console.WriteLine($"Desarrollador creado: {desarrollador.Nombre} con salario de {desarrollador.Salario}");

        // Caso 3: Asignar un proyecto válido
        Console.WriteLine("\n* Caso 3: Asignando un proyecto válido *");
        desarrollador.Programar("Módulo de autenticación de usuarios.");

        // Caso 4: Intentar asignar un proyecto inválido
        Console.WriteLine("\n* Caso 4: Intentando asignar un proyecto inválido (nulo o vacío) *");
        desarrollador.Programar("");

        Console.WriteLine("\n--- Fin de la prueba de Herencia ---");
    }
	private static void HerenciaEjercicio_03()
	{
    Console.WriteLine("\n--- Probando las clases Automovil y Motocicleta ---");

    // --- Pruebas para la clase Automovil ---
    Console.WriteLine("\n** Probando la clase Automovil **");
    Automovil miAutomovil = new Automovil();

    // Caso 1: Avanzar con velocidad válida
    Console.WriteLine("\n* Caso 1: Avanzar con velocidad válida *");
    miAutomovil.Avanzar(60);

    // Caso 2: Intentar avanzar con velocidad inválida
    Console.WriteLine("\n* Caso 2: Intentar avanzar con velocidad inválida *");
    miAutomovil.Avanzar(-10);

    // Caso 3: Encender la radio sin emisora
    Console.WriteLine("\n* Caso 3: Encender la radio sin emisora *");
    miAutomovil.EncencerRadio();

    // Caso 4: Encender la radio con emisora válida
    Console.WriteLine("\n* Caso 4: Encender la radio con emisora válida *");
    miAutomovil.EncencerRadio(985);

    // Caso 5: Intentar encender la radio con emisora inválida
    Console.WriteLine("\n* Caso 5: Intentar encender la radio con emisora inválida *");
    miAutomovil.EncencerRadio(-1);

    // --- Pruebas para la clase Motocicleta ---
    Console.WriteLine("\n** Probando la clase Motocicleta **");
    Motocicleta miMotocicleta = new Motocicleta();

    // Caso 6: Avanzar con velocidad válida
    Console.WriteLine("\n* Caso 6: Avanzar con velocidad válida *");
    miMotocicleta.Avanzar(45);

    // Caso 7: Intentar avanzar con velocidad inválida
    Console.WriteLine("\n* Caso 7: Intentar avanzar con velocidad inválida *");
    miMotocicleta.Avanzar(0);

    // Caso 8: Hacer un caballito
    Console.WriteLine("\n* Caso 8: Hacer un caballito *");
    miMotocicleta.HacerCaballito();

    Console.WriteLine("\n--- Fin de la prueba de Herencia ---");
	}
	private static void HerenciaEjercicio_02()
	{
		Console.WriteLine("\n--- Probando las clases de Cuentas Derivadas ---");

		// --- Pruebas para la clase Ahorros ---
		Console.WriteLine("\n** Probando la cuenta de Ahorros **");
		E3_03_ahorros cuentaAhorros = new E3_03_ahorros();
		
		// Caso 1: Depósito y cálculo de interés
		Console.WriteLine("\n* Caso 1: Depósito y cálculo de interés en cuenta de ahorros *");
		cuentaAhorros.Deposito(10000);
		Console.WriteLine($"Saldo antes de interés: GTQ{cuentaAhorros.SaldoActual}");
		cuentaAhorros.CalcularInteres();
		Console.WriteLine($"Saldo después de interés (5%): GTQ{Math.Round(cuentaAhorros.SaldoActual, 2)}");

		// Caso 2: Retiro
		Console.WriteLine("\n* Caso 2: Retiro de cuenta de ahorros *");
		cuentaAhorros.Retiro(2000);
		Console.WriteLine($"Saldo actual: GTQ{Math.Round(cuentaAhorros.SaldoActual, 2)}");


		// --- Pruebas para la clase Cuenta Corriente ---
		Console.WriteLine("\n** Probando la Cuenta Corriente **");
		E3_03_cta_corriente cuentaCorriente = new E3_03_cta_corriente();

		// Caso 3: Depósito y cálculo de interés
		Console.WriteLine("\n* Caso 3: Depósito y cálculo de interés en cuenta corriente *");
		cuentaCorriente.Deposito(15000);
		Console.WriteLine($"Saldo antes de interés: GTQ{cuentaCorriente.SaldoActual}");
		cuentaCorriente.CalcularInteres();
		Console.WriteLine($"Saldo después de interés (7%): GTQ{Math.Round(cuentaCorriente.SaldoActual, 2)}");

		// Caso 4: Retiro que excede el límite
		Console.WriteLine("\n* Caso 4: Retiro excediendo límite en cuenta corriente *");
		cuentaCorriente.Retiro(4000);
		Console.WriteLine($"Saldo actual: GTQ{Math.Round(cuentaCorriente.SaldoActual, 2)}");

		Console.WriteLine("\n--- Fin de la prueba de Cuentas ---");
	}

}