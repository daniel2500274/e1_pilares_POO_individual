using System;

namespace e1_pilares_POO_individual.Clases_ejercicio01_encapsulamiento;

public class Automovil : E3_vehiculo
{
    private bool _radioEncendido = false;

    public void Avanzar(int velocidad)
    {
        if (velocidad > 0)
        {
            Console.WriteLine($"Avanzando a una velocidad de: {velocidad}");
        }
        else
        {
            Console.WriteLine("La velocidad no puede ser menor o igual a 0");
        }
    }

    public void EncencerRadio()
    {
        if (_radioEncendido)
        {
            Console.WriteLine("La radio ya está encendida");
        }
        else
        {
            _radioEncendido = true;
            Console.WriteLine("Radio encendida, sintoniza una frecuencia");
        }
    }

    public void EncencerRadio(int emisora)
    {
        if (emisora > 0)
        {
            Console.WriteLine($"Escuchando FM: {emisora}");
        }
        else
        {
            Console.WriteLine("Debes proporcionar una emisora válida");
        }
    }
}

public class Motocicleta : E3_vehiculo
{
    public void Avanzar(int velocidad)
    {
        if (velocidad > 0)
        {
            Console.WriteLine($"Avanzando a una velocidad de: {velocidad}");
        }
        else
        {
            Console.WriteLine("La velocidad no puede ser menor o igual a 0");
        }
    }

    public void HacerCaballito()
    {
        Console.WriteLine("    ___                                .'-----\\ _");
        Console.WriteLine("    \\  \\                              //      #``.) __");
        Console.WriteLine("     \\  \\_________                     __--~~--_-/\\/ |)");
        Console.WriteLine("      \\           ~~-              _-~~         -_``.|)");
        Console.WriteLine("|\\_.--~~~~~~~~~~-._  \\________   _~   Harley-   |   \\\\");
        Console.WriteLine("|/   (} _..._/*/   \\          ~\\~      Davidson |    ``.--~~~~~--__");
        Console.WriteLine("/___-~~~    /=/~-_  ~~~--------~~--------------/    .-~\\ _________~");
        Console.WriteLine("  *     ---/=/    \\  \\       /{}===_____===_  ||   /  __``.    / \\   *");
        Console.WriteLine("      / __/=/_\\____\\__\\     /[]###/===  \\###\\ ||  /__/    \\\\ /");
        Console.WriteLine(" |   | [ |*|___________~~~~~==/ ##\\_____/## \\ \\|  |  |------*------|  |");
        Console.WriteLine("      \\ ~~___________________/ /_##+++++##*  | |           / \\");
        Console.WriteLine("  *     ---\\)_________________/___________\\_/ /    *   \\ /     \\ /   *");
        Console.WriteLine("    *           *     \\)_____________________/       *    ~~~~~    *");
        Console.WriteLine("     -------                                           -------");
    }
}
