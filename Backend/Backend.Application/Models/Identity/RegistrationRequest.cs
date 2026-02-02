using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Models.Identity
{
    public class RegistrationRequest
    {
        public string Email { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Password { get; set; }
    }
}
