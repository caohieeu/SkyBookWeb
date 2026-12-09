using SkyBookWeb.Core.Entities;

namespace SkyBookWeb.Core.Specifications
{
    public class UserSpecification : BaseSpecification<ApplicationUser>
    {
        public UserSpecification(UserSpecParams specParams) : base(
            x => ((string.IsNullOrEmpty(specParams.UserId) || specParams.UserId == x.Id)))
        {
            AddOrderBy(x => x.Name);
            ApplyPaging(specParams.PageSize, specParams.PageSize * (specParams.PageIndex - 1));

            if (!string.IsNullOrEmpty(specParams.Sort))
            {
                switch (specParams.Sort)
                {
                    case "nameAsc":
                        AddOrderBy(x => x.Name);
                        break;
                    case "nameDesc":
                        AddOrderByDescending(x => x.Name);
                        break;
                    default:
                        AddOrderBy(x => x.Name);
                        break;
                }
            }
        }
    }
}
