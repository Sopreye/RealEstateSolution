using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Application.DTOs.PropertyDocument
{
    public class PropertyDocumentDto
    {
        public Guid Id { get; set; }
        public Guid PropertyId { get; set; }
        public string Document { get; set; } = null!;
        public string DocumentType { get; set; } = null!;
        public DateTime? IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string FileUrl { get; set; } = null!;
        public bool Verified { get; set; }
        public string? VerifiedBy { get; set; }
        public DateTime? VerifiedAt { get; set; }
    }
}
