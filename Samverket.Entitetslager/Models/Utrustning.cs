using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Samverket.Entitetslager.Models
{
    public class Utrustning
    {
        public int Id { get; set; }
        public string Namn { get; set; }

        // arv på projector, whiteboard samt skärm. 
    }
}
