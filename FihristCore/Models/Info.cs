using System;
using System.Collections.Generic;

namespace FihristCore.Models;

public partial class Info
{
    public int Id { get; set; }

    public int PersonId { get; set; }

    public int InfoTypeId { get; set; }

    public string Value { get; set; } = null!;
}
