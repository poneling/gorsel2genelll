using System;
using System.Collections.Generic;

namespace Catalog.Models;

public partial class Comment
{
    public int Id { get; set; }

    public int Productld { get; set; }

    public string? Email { get; set; }

    public int Star { get; set; }

    public string Content { get; set; } = null!;

    public string CreatedAt { get; set; } = null!;

    public virtual Product ProductldNavigation { get; set; } = null!;
}
