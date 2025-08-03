namespace e1_pilares_POO_individual.Clases_ejercicio01_encapsulamiento;

public class E1_empleado
{
    private string _nombre;
    private int _salario;

    public string Nombre
    {
        get { return _nombre; }
        set 
        { 
            if (!string.IsNullOrWhiteSpace(value))
            {
                _nombre = value;
            }
            else
            {
                Console.WriteLine("El nombre no puede ser vacío o espacios");
            }
        }
    }

    public int Salario
    {
        get { return _salario; }
        set 
        { 
            if (value > 0)
            {
                _salario = value;
            }
            else
            {
                Console.WriteLine("El salario no puede ser menor o igual a 0");
            }
        }
    }
}