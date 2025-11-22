using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pizzaria1.pizzaria
{
    public class usuario
    {
        public int id { get; set; }
        public String Login { get; set; }
        public String Senha { get; set; }

        public usuario()
        {
            Login = "";
            Senha = "";

        }
    }
}