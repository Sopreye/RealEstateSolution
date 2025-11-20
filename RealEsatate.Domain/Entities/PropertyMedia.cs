using RealEstate.Domain.Common;

namespace RealEstate.Domain.Entities;

public class PropertyMedia : BaseEntity
{
    public Guid PropertyId { get; set; }
    public BaseProperty? Property { get; set; }
    public string Url { get; set; } = string.Empty;
    public string MediaType { get; set; } = null!;
    public bool IsFeatured { get; set; } = false;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
