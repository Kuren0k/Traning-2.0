using System;
using System.Collections.Generic;

namespace Traning_2._0.Models;

public partial class SkillLevel
{
    public int Id { get; set; }

    public string Skill { get; set; } = null!;

    public virtual ICollection<Athlete> Athletes { get; set; } = new List<Athlete>();
}
