using ClosedXML.Excel;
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
        public void Exportar()
        {
            if (arregloAuto == null|| arregloAuto.Length == 0)
            {
                Console.WriteLine("No hay automoviles´para exportar.");
            }

            string ruta = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\autos.xlsx";

            using (var wb = new XLWorkbook())
            {
                var ws = wb.AddWorksheet("Automoviles");

                // Encabezados
                ws.Cell(1, 1).Value = "Nombre";
                ws.Cell(1, 2).Value = "Marca";
                ws.Cell(1, 3).Value = "Modelo";
                ws.Cell(1, 4).Value = "Litros";
                ws.Cell(1, 5).Value = "Costo";
                ws.Cell(1, 6).Value = "Año";

                // Datos
                for (int i = 0; i < arregloAuto.Length; i++)
                {
                    var a = arregloAuto[i];
                    ws.Cell(i + 2, 1).Value = a.Nombre;
                    ws.Cell(i + 2, 2).Value = a.Marca;
                    ws.Cell(i + 2, 3).Value = a.Modelo;
                    ws.Cell(i + 2, 4).Value = a.Litros;
                    ws.Cell(i + 2, 5).Value = a.Costo;
                    ws.Cell(i + 2, 6).Value = a.anio;
                }

                // Estilos
                ws.Row(1).Style.Font.Bold = true;
                ws.Row(1).Style.Fill.BackgroundColor = XLColor.LightGray;
                ws.Column(4).Style.NumberFormat.Format = "#,##0.00";   // Litros
                ws.Column(5).Style.NumberFormat.Format = "$ #,##0.00"; // Costo
                ws.Column(6).Style.NumberFormat.Format = "0";          // Año
                ws.Columns().AdjustToContents();
                ws.RangeUsed().SetAutoFilter();

                wb.SaveAs(ruta);
            }

            Console.WriteLine($"Archivo exportado correctamente en: {ruta}");
        }
    }
}
