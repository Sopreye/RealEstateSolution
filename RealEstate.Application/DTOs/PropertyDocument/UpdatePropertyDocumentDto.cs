using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Application.DTOs.PropertyDocument
{
    public class UpdatePropertyDocumentDto
    {
        public Guid Id { get; set; }   // Identify the document

        public string? DocumentType { get; set; }
        public DateTime? IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool? Verified { get; set; }
        public string? VerifiedBy { get; set; }
    }
}
