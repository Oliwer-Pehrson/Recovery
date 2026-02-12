using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Samverket.Entitetslager.Models
{
    public class Bokning
    {
        public int BokningId { get; set; }
        public int MedlemId { get; set; }
        public int ResursId { get; set; }
        public DateTime StartTid { get; set; }
        public DateTime SlutTid { get; set; }
        public DateOnly Datum { get; set; }
    }
}
