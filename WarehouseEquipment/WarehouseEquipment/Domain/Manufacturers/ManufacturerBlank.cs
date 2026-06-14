using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Manufacturers;

public class ManufacturerBlank
{
    public Guid? Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Country { get; set; }
}