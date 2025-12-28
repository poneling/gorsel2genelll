using System;
using System.Collections.Generic;

namespace Catalog.Models;

public partial class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? IsActive { get; set; }

    public int Order { get; set; }

    public virtual ICollection<Product> Products { get; set; }   //Bunlara navigation property denir
}
