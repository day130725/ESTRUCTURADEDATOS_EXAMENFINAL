using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("============================================");
            Console.WriteLine(" SISTEMA DE RECOLECCION LECHERA - RUTALECHE ");
            Console.WriteLine("============================================");

            Console.ResetColor();

            Console.Write("Ingrese cantidad de centros lecheros: ");
             
            int cant = int.Parse(Console.ReadLine());

            Grafo g = new Grafo(cant);

            int opcion;

            int generado = 0;

            do
            {
                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine("=======================================");
                Console.WriteLine(" MENU PRINCIPAL ");
                Console.WriteLine("=======================================");

                Console.ResetColor();

                Console.WriteLine("1. Mostrar centros lecheros");
                Console.WriteLine("2. Generar rutas");
                Console.WriteLine("3. Mostrar matriz");
                Console.WriteLine("4. Iniciar recorrido");
                Console.WriteLine("5. Ver reporte final");
                Console.WriteLine("6. Dijkstra");
                Console.WriteLine("0. Salir");

                Console.Write("\nIngrese opcion: ");

                try
                {
                    opcion = int.Parse(Console.ReadLine());
                }
                catch
                {
                    opcion = -1;
                }

                switch (opcion)
                {
                    case 1:

                        g.MostrarCentros();

                        break;

                    case 2:

                        if (generado == 0)
                        {
                            g.GenerarMatriz();

                            g.CrearGrafo();

                            generado = 1;

                            Console.WriteLine(
                                "\nRutas generadas correctamente");
                        }
                        else
                        {
                            Console.WriteLine(
                                "\nLas rutas ya fueron generadas");
                        }

                        break;

                    case 3:

                        g.MostrarMatriz();

                        break;

                    case 4:

                        if (generado == 0)
                        {
                            Console.WriteLine(
                                "\nPrimero genere las rutas");
                        }
                        else
                        {
                            g.Recorrer(g.GetInicio());
                        }

                        break;

                    case 5:

                        g.MostrarReportes();

                        break;

                    case 6:

                        g.Dijkstra();

                        break;

                    case 0:

                        Console.WriteLine(
                            "\nSaliendo del sistema...");

                        break;

                    default:

                        Console.WriteLine(
                            "\nOpcion incorrecta");

                        break;
                }

                Console.ReadKey();

            } while (opcion != 0);
        }
    }
}