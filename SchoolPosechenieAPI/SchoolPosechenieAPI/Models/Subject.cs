using System;
using System.Collections.Generic;

namespace SchoolPosechenieAPI.Models;

public partial class Subject
{
    public int SubjectsId { get; set; }

    public string SubjectsTitle { get; set; } = null!;

    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}
