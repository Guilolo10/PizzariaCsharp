using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pizzaria1.pizzaria
{
    public class pizza
    {
        public int id { get; set; }
       public string Sabor { get; set; }
        public string Preco { get; set; }
        public pizza()
        {
            Sabor = "";
            Preco = "";
        }
    }
}
