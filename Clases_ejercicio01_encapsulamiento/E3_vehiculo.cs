using System;

namespace e1_pilares_POO_individual.Clases_ejercicio01_encapsulamiento
{
    public class E3_vehiculo
    {
        private bool _estaEncendido;

        public bool Encendido
        {
            get { return _estaEncendido; }
            private set { _estaEncendido = value; }
        }

        public void Encender()
        {
            Encendido = true;
            Console.WriteLine("El vehículo se ha encendido.");
        }

        public void Apagar()
        {
            Encendido = false;
            Console.WriteLine("El vehículo se ha apagado.");
        }
    }
}