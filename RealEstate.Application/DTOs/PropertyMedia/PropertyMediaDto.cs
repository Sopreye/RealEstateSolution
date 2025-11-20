using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Application.DTOs.PropertyMedia
{
    public class PropertyMediaDto
    {
        public Guid Id { get; set; }
        public Guid PropertyId { get; set; }
        public string Url { get; set; } = string.Empty;
        public string MediaType { get; set; } = null!;
        public bool IsFeatured { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}
