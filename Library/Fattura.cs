using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class Fattura
    {
        public float Imponibile { get; set; }
        public float IVA { get; set; }
        public float PrezzoTot { get; set; }
        public Destinatario Persona{get;set;}
    }
}
