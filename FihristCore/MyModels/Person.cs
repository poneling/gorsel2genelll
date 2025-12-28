using System;
using System.Collections.Generic;

namespace FihristCore.MyModels;

public partial class Person
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Lastname { get; set; } = null!;

    public string Gender { get; set; } = null!;
}
