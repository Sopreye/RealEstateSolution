using Microsoft.AspNetCore.Http;

namespace RealEstate.Application.DTOs.PropertyDocument
{
    public class CreatePropertyDocumentDto
    {
        public Guid PropertyId { get; set; }
        public IFormFile File { get; set; } = null!;
        public string DocumentType { get; set; } = null!;
        public DateTime? IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
