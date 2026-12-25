using System;
using System.Collections.Generic;
using System.Text;

namespace Interfaces.DTO
{
    public class OrderDTO
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = "";
        public decimal TotalPrice { get; set; }
    }
}
