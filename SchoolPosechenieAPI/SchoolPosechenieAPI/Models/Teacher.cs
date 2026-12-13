using System;
using System.Collections.Generic;

namespace SchoolPosechenieAPI.Models;

public partial class Teacher
{
    public int TeachersId { get; set; }

    public string TeachersLastname { get; set; } = null!;

    public string TeachersFirstname { get; set; } = null!;

    public string TeachersLogin { get; set; } = null!;

    public string TeachersPassword { get; set; } = null!;

    public int RolesId { get; set; }

    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();

    public virtual Role Roles { get; set; } = null!;
}
