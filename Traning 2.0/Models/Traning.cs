using System;
using System.Collections.Generic;

namespace Traning_2._0.Models;

public partial class Traning
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public DateTime Date { get; set; }

    public int Duration { get; set; }

    public int TypeId { get; set; }

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual Type Type { get; set; } = null!;
}
