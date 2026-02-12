using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Samverket.Entitetslager.Models
{
    public class Resurs
    {
        public int ResursId { get; set; }
        public string Namn { get; set; }
        
        // Arv på skrivbord (45 platser, 12 flex platser), mötesrum (4st olika storlekar) och konferanssal (1st upp till 30 pers) 
    }
}
