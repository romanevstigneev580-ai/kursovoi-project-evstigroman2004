using System;
using System.Collections.Generic;

namespace SchoolPosechenieAPI.Models;

public partial class Lesson
{
    public int LessonsId { get; set; }

    public int SubjectsId { get; set; }

    public int TeachersId { get; set; }

    public int ClassesId { get; set; }

    public DateOnly LessonsDate { get; set; }

    public TimeOnly LessonsStartTime { get; set; }

    public virtual Class Classes { get; set; } = null!;

    public virtual ICollection<Posechenie> Posechenies { get; set; } = new List<Posechenie>();

    public virtual Subject Subjects { get; set; } = null!;

    public virtual Teacher Teachers { get; set; } = null!;
}
