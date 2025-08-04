namespace e1_pilares_POO_individual.Clases_ejercicio01_encapsulamiento;
 
public class E2_01_gerente: E1_empleado
{ 
    public void TomarDesision(string decision)
    {
        if (!string.IsNullOrWhiteSpace(decision))
        { 
            Console.WriteLine($"Se ha tomado la desición de: {decision}");
        }
        else
        { 
            Console.WriteLine("La decision no puede ser vacía");
        }
    }
}

public class E2_02_desarrollador: E1_empleado
{
    public void Programar(string proyecto)
    {
        if (!string.IsNullOrWhiteSpace(proyecto))
        { 
            Console.WriteLine($"Se programará el siguiente proyecto: {proyecto}");
        }
        else
        { 
            Console.WriteLine("No se puede programar un proyecto vacío");
        }
    }
}