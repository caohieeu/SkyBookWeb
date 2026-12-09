using Microsoft.AspNetCore.Mvc.Rendering;
using SkyBookWeb.Core.Entities;

namespace SkyBookWeb.Models.ViewModels
{
    public class RoleManagementVM
    {
        public ApplicationUser ApplicationUser { get; set; }
        public IEnumerable<SelectListItem> RoleList { get; set; }
    }
}
