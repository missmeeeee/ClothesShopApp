using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.DTO
{
    public class UserDTO
    {
        public int UserId { get; set; }
        public int? BuyerId { get; set; }
        public int? WorkerId { get; set; }
        public int? AdministratorId { get; set; }
        public string Login { get; set; } = "";
        public string Name { get; set; } = "";
        public string? Surname { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public UserRole Role { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
