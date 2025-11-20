using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Domain.Entities
{
    public class SmtpSettings
    {
        public string Host { get; set; } = string.Empty;      // e.g. "smtp.gmail.com"
        public int Port { get; set; }           // e.g. 587
        public string Username { get; set; } = string.Empty;   // your email address
        public string Password { get; set; } = string.Empty;    // your email password or app password
        public string SenderEmail { get; set; } = string.Empty; // the "From" email
        public string SenderName { get; set; } = string.Empty;  // optional, e.g. "RealEstate App"
    }

}
