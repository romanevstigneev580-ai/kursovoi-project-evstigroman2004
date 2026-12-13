using System;
using System.Collections.Generic;

namespace SchoolPosechenieAPI.Models;

public partial class Student
{
    public int StudentsId { get; set; }

    public string StudentsLastname { get; set; } = null!;

    public string StudentsFirstname { get; set; } = null!;

    public int ClassesId { get; set; }

    public virtual Class Classes { get; set; } = null!;

    public virtual ICollection<Posechenie> Posechenies { get; set; } = new List<Posechenie>();
}
