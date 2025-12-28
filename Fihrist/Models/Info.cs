using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fihrist.Models
{
    public class Info
    {
        public int Id { get; set; }
        public int PersonId { get; set; }
        public int InfoTypeId { get; set; }
        public string Value { get; set; }
        public InfoType Type { get; set; }

    }
}
