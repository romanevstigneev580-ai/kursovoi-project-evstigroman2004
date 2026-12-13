using System;
using System.Collections.Generic;

namespace SchoolPosechenieAPI.Models;

public partial class Role
{
    public int RolesId { get; set; }

    public string RolesName { get; set; } = null!;

    public virtual ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
}
