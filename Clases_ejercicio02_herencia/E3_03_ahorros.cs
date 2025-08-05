namespace e1_pilares_POO_individual.Clases_ejercicio01_encapsulamiento;

public class E3_03_ahorros:E2_cuentaMonetaria
{
    public void CalcularInteres()
    {
        _saldo *= 1.05;
    }
}
public class E3_03_cta_corriente:E2_cuentaMonetaria
{
    public void CalcularInteres()
    {
        _saldo *= 1.07;
    }
}