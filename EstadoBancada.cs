using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AULA_26._06.Models
{
    public class EstadoBancada
    {
        public double Nivel { get; set; }
        // Indica se a válvula de escoamento ou enchimento está ativa
        public bool ValvulaAberta { get; set; }
    }
}