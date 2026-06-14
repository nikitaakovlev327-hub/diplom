namespace Service.Suppliers.Repository.Models;

public class SupplierDB
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Inn { get; set; }
    public string? Kpp { get; set; }

    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }

    public DateTime CreatedDateTime { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
    public bool IsRemoved { get; set; }
}