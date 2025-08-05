namespace e1_pilares_POO_individual.Clases_ejercicio01_encapsulamiento;
public class E2_cuentaMonetaria
{
    protected double _saldo = 0.00;
    private double _limiteRetiroDiario = 3000.00;

    public void Deposito(double value)
    {
        if (value > 0)
        {
            _saldo += value;
            Console.WriteLine($"Deposito exitoso por GTQ{value}");
        }
        else
        {
            Console.WriteLine("El monto del depósito debe ser mayor a 0");
        }
    }

    public void Retiro(double value)
    {
        if (value > _limiteRetiroDiario) 
        {
            Console.WriteLine("No se puede retirar mas de GTQ3,000.00");
        }
        else if (value > _saldo)
        {
            Console.WriteLine("Saldo insuficiente");
        }
        else
        {
            _saldo -= value;
            _limiteRetiroDiario -= value;
            Console.WriteLine($"Retiro exitoso por GTQ{value}");
        }
    }

    public double SaldoActual
    {
        get { return _saldo; }
    }
}