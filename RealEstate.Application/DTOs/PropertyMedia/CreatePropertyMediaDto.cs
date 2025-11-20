using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace RealEstate.Application.DTOs.PropertyMedia
{
    public class CreatePropertyMediaDto
    {
        public Guid PropertyId { get; set; }
        public IFormFile File { get; set; } = null!;
        public string MediaType { get; set; } = null!;
        public DateTime? IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
