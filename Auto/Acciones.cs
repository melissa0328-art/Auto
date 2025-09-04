using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auto
{
    internal class Acciones
    {
        auto a = new auto();
        auto[] arregloAuto;

        public void Agregarauto()
        {
            Console.WriteLine("Cuantos autos vas agregar");
            int numautos = Convert.ToInt32(Console.ReadLine());
            arregloAuto = new auto[numautos];

            for (int i = 0; i < arregloAuto.Length; i++)
            {
                Console.WriteLine("Nombre");
                a.Nombre = Console.ReadLine();

                Console.WriteLine("Marca");
                a.Marca = Console.ReadLine();
                Console.WriteLine("Modelo");
                a.Modelo = Console.ReadLine();
                Console.WriteLine("Litros");
                a.Litros = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Costo");
                a.Costo = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Anio");
                a.anio = Convert.ToInt32(Console.ReadLine());

                arregloAuto[i] = new auto(a.Nombre, a.Marca, a.Modelo, a.Litros, a.Costo, a.anio);
            }

        }

        public void Mostrarauto()
        {
            foreach (var i in arregloAuto)
            {
                Console.WriteLine("--------------------------");
                Console.WriteLine($"Nombre:{i.Nombre}");
                Console.WriteLine($"Marca:{i.Marca}");
                Console.WriteLine($"Modelo:{i.Modelo}");
                Console.WriteLine($"Litros:{i.Litros}");
                Console.WriteLine($"Costo:{i.Costo}");
                Console.WriteLine($"anio:{i.anio}");
                Console.WriteLine("--------------------------");
            }
        }
    public void ContarLitros()
        {
            double suma = 0;
            for (int i = 0; i < arregloAuto.Length; i++) 
            {
                suma += arregloAuto[i].Litros;
            }
            Console.WriteLine($"Total de Litros:{suma}");

        }
        public void ContarAutos()
        {
            Console.WriteLine($"Total autos: {arregloAuto.Length}");
        }
        public void CostoTotal()
        {
            double suma = 0;
            for (int i = 0; i < arregloAuto.Length; i++)
            {
                suma += arregloAuto[i].Costo;
            }
            Console.WriteLine($"Costo total: {suma}");
        }
        public void Autosnuevos()
        {
            int contador = 0;
            for (int i = 0; i < arregloAuto.Length; i++)
            {
                if (arregloAuto[i].anio > 2000)
                {
                    contador++;
                }
            }
            Console.WriteLine($"Autos con año mayor a 2000: {contador}");
        }
    }
}
