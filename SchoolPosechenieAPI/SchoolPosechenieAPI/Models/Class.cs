using System;
using System.Collections.Generic;

namespace SchoolPosechenieAPI.Models;

public partial class Class
{
    public int ClassesId { get; set; }

    public string ClassesName { get; set; } = null!;

    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
