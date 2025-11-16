using System;
using System.Collections.Generic;

namespace AR_MANGEMENT.Models;

public partial class Employee
{
    public int EmpId { get; set; }

    public string? Name { get; set; }

    public int? Age { get; set; }

    public string? Gender { get; set; }

    public string? Desg { get; set; }

    public decimal? Salary { get; set; }
}
