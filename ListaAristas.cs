using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ListaAristas
    {
        public Arista primero = null;

        public void Insertar(
            Vertice d,
            float t,
            float l,
            float p)
        {
            Arista nuevo = new Arista();

            nuevo.destino = d;

            nuevo.tiempo = t;

            nuevo.litros = l;

            nuevo.peso = p;

            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {
                Arista temp = primero;

                while (temp.sig != null)
                {
                    temp = temp.sig;
                }

                temp.sig = nuevo;
            }
        }

        public void Mostrar()
        {
            Arista temp = primero;

            int i = 1;

            while (temp != null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine("====================================");

                Console.WriteLine(i + ". Destino: "
                    + temp.destino.dato.nombre);

                Console.WriteLine("Tiempo: "
                    + temp.tiempo + " min");

                Console.WriteLine("Litros: "
                    + temp.litros + " L");

                Console.WriteLine("Peso: "
                    + temp.peso + " Kg");

                Console.WriteLine("Baldes aproximados: "
                    + (temp.litros / 20));

                Console.WriteLine("====================================");

                Console.ResetColor();

                temp = temp.sig;

                i++;
            }
        }
    }
}