using System;
using System.Collections.Generic;

namespace WpfApp1_312_EF.ModelsCool;

public partial class Brand
{
    public int Id { get; set; }

    public string BrandName { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public override string ToString()
    {
        return BrandName;
    }
}
