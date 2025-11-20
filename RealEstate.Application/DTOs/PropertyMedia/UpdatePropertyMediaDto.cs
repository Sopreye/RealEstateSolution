using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Application.DTOs.PropertyMedia
{
    public class UpdatePropertyMediaDto
    {
        public Guid Id { get; set; }
        public string? Url { get; set; }
        public string? MediaType { get; set; }
        public bool? IsFeatured { get; set; }
    }
}
