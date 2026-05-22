using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetCareManagement.Application.DTOs.AuthDto
{
    public class TokenResponseDto
    {
        public string Token { get; set; }
        public string UserName { get; set; }
        public DateTime Expires { get; set; }
    }
}
