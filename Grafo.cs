using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Grafo
    {
        ListaSimple l_vertices = new ListaSimple();

        int[,] ma;

        string[] nombres =
        {
            "GRANJA PORCON", "CELENDIN","LLACANORA","JESUS","NAMORA",
            "BAMBAMARCA","CHOTA","CAJABAMBA"
        };

        string[] climas =
        {
            "FRIO","TEMPLADO","FRIO","TEMPLADO","HELADO",
            "FRIO","HELADO","FRIO"
        };

        float totalTiempo = 0;

        float totalLitros = 0;

        float totalPeso = 0;

        string historial = "";

        public Grafo(int cant)
        {
            Random r = new Random();

            if (cant > nombres.Length)
            {
                cant = nombres.Length;
            }

            for (int i = 0; i < cant; i++)
            {
                CentroLechero c = new CentroLechero();

                c.nombre = nombres[i];

                c.clima = climas[i];

                c.temperatura = r.Next(5, 20);

                l_vertices.Insertar(c);
            }

            ma = new int[cant, cant];
        }

        public Vertice GetInicio()
        {
            return l_vertices.primero;
        }

        public void MostrarCentros()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("\n========== CENTROS LECHEROS ==========\n");

            l_vertices.Mostrar();

            Console.ResetColor();
        }

        public void GenerarMatriz()
        {
            Random r = new Random();

            for (int i = 0; i < ma.GetLength(0); i++)
            {
                int conexiones = 0;

                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    if (i == j)
                    {
                        ma[i, j] = 0;
                    }
                    else
                    {
                        ma[i, j] = r.Next(0, 2);

                        if (ma[i, j] == 1)
                        {
                            conexiones++;
                        }
                    }
                }


                //Evita nodos vacios. Y eso hace que no genere rutas vacias. 
                if (conexiones == 0)
                {
                    int destino;

                    do
                    {
                        destino = r.Next(0, ma.GetLength(1));

                    } while (destino == i);

                    ma[i, destino] = 1;
                }
            }
        }

        public void MostrarMatriz()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;

            Console.WriteLine("\n========== MATRIZ ==========\n");

            for (int i = 0; i < ma.GetLength(0); i++)
            {
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    Console.Write(ma[i, j] + "\t");
                }

                Console.WriteLine();
            }

            Console.ResetColor();
        }

        public void CrearGrafo()
        {
            Random r = new Random();

            Vertice temp_i = l_vertices.primero;

            for (int i = 0; i < ma.GetLength(0); i++)
            {
                Vertice temp_j = l_vertices.primero;

                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    if (ma[i, j] == 1)
                    {
                        float tiempo = r.Next(20, 80);

                        float litros = r.Next(100, 500);

                        float peso = litros * 1.03f;

                        if (temp_j.dato.clima == "HELADO")
                        {
                            tiempo += 25;
                        }

                        if (temp_j.dato.clima == "FRIO")
                        {
                            tiempo += 10;
                        }

                        temp_i.ls.Insertar(
                            temp_j,
                            tiempo,
                            litros,
                            peso
                        );
                    }

                    temp_j = temp_j.sig;
                }

                temp_i = temp_i.sig;
            }
        }

        public void Recorrer(Vertice v)
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("======================================");
            Console.WriteLine(" CENTRO LECHERO ACTUAL                ");
            Console.WriteLine("======================================");

            Console.ResetColor();

            Console.WriteLine(v.dato);

            Console.WriteLine("\nRUTAS DISPONIBLES:\n");

            v.ls.Mostrar();

            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("0. Salir");

            Console.ResetColor();

            Console.Write("\nSeleccione ruta: ");

            int op;

            try
            {
                op = int.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Dato inválido");

                Console.ReadKey();

                Recorrer(v);

                return;
            }

            if (op == 0)
            {
                return;
            }

            Arista temp = v.ls.primero;

            for (int i = 1; i < op; i++)
            {
                if (temp != null)
                {
                    temp = temp.sig;
                }
            }

            if (temp == null)
            {
                Console.WriteLine("Ruta inexistente");

                Console.ReadKey();

                Recorrer(v);

                return;
            }

            totalTiempo += temp.tiempo;

            totalLitros += temp.litros;

            totalPeso += temp.peso;

            historial += "\n--------------------------------";

            historial += "\nDestino: "
                + temp.destino.dato.nombre;

            historial += "\nTiempo: "
                + temp.tiempo + " min";

            historial += "\nLitros: "
                + temp.litros + " L";

            historial += "\nPeso: "
                + temp.peso + " Kg";

            historial += "\nClima: "
                + temp.destino.dato.clima;

            if (temp.destino.dato.temperatura <= 8)
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine("\nALERTA CLIMATICA");

                Console.WriteLine("La temperatura es muy baja.");

                Console.WriteLine("El transporte puede retrasarse.");

                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Blue;

                Console.WriteLine("\nRuta estable.");

                Console.WriteLine("El transporte puede continuar.");

                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("\nTiempo acumulado: "
                + totalTiempo + " min");

            Console.WriteLine("Total litros: "
                + totalLitros + " L");

            Console.WriteLine("Peso total: "
                + totalPeso + " Kg");

            Console.ResetColor();

            Console.ReadKey();

            Recorrer(temp.destino);
        }

        public void MostrarReportes()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("======================================");
            Console.WriteLine(" REPORTE FINAL                        ");
            Console.WriteLine("======================================");

            Console.ResetColor();

            if (totalTiempo == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine("\nNo existen recorridos registrados.");

                Console.WriteLine("Primero debe iniciar un recorrido.");

                Console.ResetColor();

                return;
            }

            Console.WriteLine(historial);

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("\n======================================");

            Console.WriteLine("TOTAL TIEMPO: "
                + totalTiempo + " min");

            Console.WriteLine("TOTAL LITROS: "
                + totalLitros + " L");

            Console.WriteLine("TOTAL PESO: "
                + totalPeso + " Kg");

            Console.WriteLine("BALDES APROXIMADOS: "
                + (totalLitros / 20));

            Console.WriteLine("======================================");

            Console.ResetColor();
        }

        public void Dijkstra()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("======================================");
            Console.WriteLine("               DIJKSTRA               ");
            Console.WriteLine("======================================");

            Console.ResetColor();

            int n = ma.GetLength(0);

            float[] distancia = new float[n];

            int[] recorrido = new int[n];

            int[] visitado = new int[n];

            for (int i = 0; i < n; i++)
            {
                distancia[i] = 99999;

                recorrido[i] = -1;

                visitado[i] = 0;
            }

            distancia[0] = 0;

            for (int k = 0; k < n - 1; k++)
            {
                float menor = 99999;

                int pos = -1;

                for (int i = 0; i < n; i++)
                {
                    if (visitado[i] == 0 &&
                        distancia[i] < menor)
                    {
                        menor = distancia[i];

                        pos = i;
                    }
                }

                if (pos == -1)
                {
                    break;
                }

                visitado[pos] = 1;

                for (int j = 0; j < n; j++)
                {
                    if (ma[pos, j] == 1 &&
                        visitado[j] == 0)
                    {
                        float peso = 50;

                        if (distancia[pos] + peso
                            < distancia[j])
                        {
                            distancia[j] =
                                distancia[pos] + peso;

                            recorrido[j] = pos;
                        }
                    }
                }
            }

            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("\nRUTAS MAS OPTIMAS:\n");

            for (int i = 1; i < n; i++)
            {
                Console.WriteLine(
                    nombres[0]
                    + " -> "
                    + nombres[i]);

                Console.WriteLine(
                    "Tiempo minimo: "
                    + distancia[i]
                    + " min");

                Console.WriteLine("---------------------------");
            }

            Console.ResetColor();
        }
    }
}