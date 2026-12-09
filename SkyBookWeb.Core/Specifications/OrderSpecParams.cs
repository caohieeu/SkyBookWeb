using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkyBookWeb.Core.Specifications
{
    public class OrderSpecParams : BaseSpecParams
    {
        public int? OrderHeaderId { get; set; } = 0;
        public string? UserId { get; set; } = string.Empty;
        public string? status { get; set; } = string.Empty;
        public bool? IncludeUser { get; set; } = false;
        public bool? IncludeDetails { get; set; } = false;
    }
}
