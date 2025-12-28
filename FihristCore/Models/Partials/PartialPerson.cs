using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FihristCore.Models
{
    public partial class Person
    {
        public string FullName { get => $"{Name} {Lastname}"; }
    }
}
