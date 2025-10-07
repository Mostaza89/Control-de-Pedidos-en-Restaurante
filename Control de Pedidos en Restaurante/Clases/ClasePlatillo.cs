using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Control_de_Pedidos_en_Restaurante.Clases
{
    internal class ClasePlatillo
    {

        public class Platillo
        {
            public string Nombre { get; set; }
            public decimal Precio { get; set; }
            public override string ToString() => $"{Nombre} (${Precio:0.00})";
        }

    }
}
