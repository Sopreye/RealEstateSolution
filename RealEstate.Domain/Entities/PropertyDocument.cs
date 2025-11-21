using RealEstate.Domain.Common;
using RealEstate.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEatate.Domain.Entities;

public class PropertyDocument : BaseEntity
{
    public Guid PropertyId { get; set; }
    //public Property? Property { get; set; }
    public string DocumentType { get; set; } = string.Empty;
    public string? Document { get; set; }
    public DateTime? IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    //public string FilePath { get; set; } = string.Empty;
    public bool Verified { get; set; } = false;
    public string? VerifiedBy { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public BaseProperty Property { get; set; } = null!;
}
