using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auto
{
    class auto
    {
        public auto()
        {
        }

        public auto(string nombre, string marca, string modelo, int litros, double costo, int Anio)
        {
            Nombre = nombre;
            Marca = marca;
            Modelo = modelo;
            Litros = litros;
            Costo = costo;
            Anio = anio;
        }

        public string Nombre { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Litros { get; set; }
        public double Costo { get; set; }
        public int anio { get; set; }   

    }
}
