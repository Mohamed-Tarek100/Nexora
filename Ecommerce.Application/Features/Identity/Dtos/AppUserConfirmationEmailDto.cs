using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Application.Features.Identity.Dtos
{
    public class AppUserConfirmationEmailDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Userid { get; set; }
    }
    
   
}
