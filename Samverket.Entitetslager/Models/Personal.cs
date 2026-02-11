using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Samverket.Entitetslager.Models
{
    public class Personal
    {
        public int PersonalId { get; set; }

        public string Anvandarnamn { get; set; }

        public PersonalRoll Roll { get; set; }

        public string Losenord { get; set; }
    }
}
