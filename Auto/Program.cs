using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auto
{
    internal class Program
    {
        public enum MenuAutos
        {
            Agregar=1, Mostrar, ContarAutos, LitrosGasolinaAuto, AutosCostoTotal, AutosNuevos, Exportar
        }
        static void Main(string[] args)
        {
            Acciones acciones = new Acciones();
            while (true)
            {
                switch (Menu())
                {
                    case MenuAutos.Agregar:
                        acciones.Agregarauto();
                        break;

                    case MenuAutos.Mostrar:
                        acciones.Mostrarauto();
                        break;
                    case MenuAutos.ContarAutos:
                        acciones.ContarAutos();
                        break;
                    case MenuAutos.LitrosGasolinaAuto:
                        acciones.ContarLitros();
                        break;
                    case MenuAutos.AutosCostoTotal:
                        acciones.CostoTotal();
                        break;
                    case MenuAutos.AutosNuevos:
                        acciones.Autosnuevos();
                        break;
                    case MenuAutos.Exportar:
                        acciones.Exportar();
                        break;
                    default:
                        break;


                }
            }
        }

        static MenuAutos Menu()
        {
            Console.WriteLine("1. Agregar auto");
            Console.WriteLine("2. Mostrar auto");
            Console.WriteLine("3.ContarAutos");
            Console.WriteLine("4. ContarLitros auto");
            Console.WriteLine("5. Costo Total");
            Console.WriteLine("6. Autos nuevos");
            Console.WriteLine("7. exportar");
            Console.WriteLine("Selecciona una opcion:");
            MenuAutos opc = (MenuAutos)Convert.ToInt32(Console.ReadLine());
            return opc;

        }
    }

}
