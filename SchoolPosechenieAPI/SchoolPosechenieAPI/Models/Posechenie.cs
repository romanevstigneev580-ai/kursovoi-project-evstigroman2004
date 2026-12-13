using System;
using System.Collections.Generic;

namespace SchoolPosechenieAPI.Models;

public partial class Posechenie
{
    public int PosechenieId { get; set; }

    public int LessonsId { get; set; }

    public int StudentsId { get; set; }

    public string Status { get; set; } = null!;

    public virtual Lesson Lessons { get; set; } = null!;

    public virtual Student Students { get; set; } = null!;
}
