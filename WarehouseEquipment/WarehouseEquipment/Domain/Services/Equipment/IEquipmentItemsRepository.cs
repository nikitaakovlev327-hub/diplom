using Domain.Equipment;

namespace Domain.Services.Equipment;

public interface IEquipmentItemsRepository
{
    Task<List<EquipmentItem>> GetAllAsync();

    Task<Guid> CreateAsync(EquipmentItemBlank blank);

    Task UpdateAsync(EquipmentItemBlank blank);

    Task SoftDeleteAsync(Guid id);
}
