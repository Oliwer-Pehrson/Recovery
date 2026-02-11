using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Samverket.Entitetslager.Models
{
    public class Medlem
    {
        public int MedlemId { get; set; }

        public string Namn { get; set; }

        public string Epost { get; set; }

        public string Telefonnummer { get; set; }

        public MedlemsNiva MedlemsNiva { get; set; }

        public BetalStatus BetalStatus { get; set; }

        // Navigation property
        public ICollection<Bokning> Bokningar { get; set; }
    }
}
