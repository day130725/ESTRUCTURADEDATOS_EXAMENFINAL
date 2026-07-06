using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class CentroLechero
    {
        public string nombre;

        public string clima;

        public float temperatura;

        public override string ToString()
        {
            return "Centro Lechero: " + nombre +
                   "\nClima: " + clima +
                   "\nTemperatura: " + temperatura + " °C";
        }
    }
}
