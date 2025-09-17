using System;
using System.Collections.Generic;

namespace Traning_2._0.Models;

public partial class Type
{
    public int Id { get; set; }

    public string Type1 { get; set; } = null!;

    public virtual ICollection<Traning> Tranings { get; set; } = new List<Traning>();
}
