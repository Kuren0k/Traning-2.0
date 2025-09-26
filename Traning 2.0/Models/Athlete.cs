using System;
using System.Collections.Generic;

namespace Traning_2._0.Models;

public partial class Athlete
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public DateTime DateOfBirth { get; set; }

    public int CategoryId { get; set; }

    public int SkillLevelId { get; set; }

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual Category Category { get; set; } = null!;

    public virtual SkillLevel SkillLevel { get; set; } = null!;
}
