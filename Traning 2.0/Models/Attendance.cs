using System;
using System.Collections.Generic;

namespace Traning_2._0.Models;

public partial class Attendance
{
    public int Id { get; set; }

    public int AthleteId { get; set; }

    public int TraningId { get; set; }

    public int Grade { get; set; }

    public string Comment { get; set; } = null!;

    public virtual Athlete Athlete { get; set; } = null!;

    public virtual Traning Traning { get; set; } = null!;
}
