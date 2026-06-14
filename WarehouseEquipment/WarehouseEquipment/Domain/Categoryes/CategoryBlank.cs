using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Categoryes;


public class CategoryBlank
{
    public Guid? Id { get; set; }

    public Guid? DepartmentId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}