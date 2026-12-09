using SkyBookWeb.Core.Entities;

namespace SkyBookWeb.Core.Specifications
{
    public class OrderSpecification : BaseSpecification<OrderHeader>
    {
        public OrderSpecification(OrderSpecParams specParams) : base(
            x => ((string.IsNullOrEmpty(specParams.Search) || x.Name.Contains(specParams.Search.Trim())) &&
            (string.IsNullOrEmpty(specParams.UserId) || x.ApplicationUserId == specParams.UserId) && 
            (!specParams.Id.HasValue || x.Id == specParams.Id) &&
            (string.IsNullOrEmpty(specParams.status) || x.OrderStatus == specParams.status)))
        {
            if (specParams.IncludeUser == true) AddInclude(x => x.ApplicationUser);
            if (specParams.IncludeDetails == true)
            {
                AddInclude(x => x.OrderDetails);
                AddInclude("OrderDetails.Product");
            };

            AddOrderBy(x => x.OrderDate);
            ApplyPaging(specParams.PageSize, specParams.PageSize * (specParams.PageIndex - 1));
            if (!string.IsNullOrEmpty(specParams.Sort))
            {
                switch (specParams.Sort)
                {
                    case "totalAsc":
                        AddOrderBy(x => x.OrderTotal);
                        break;
                    case "totalDesc":
                        AddOrderByDescending(x => x.OrderTotal);
                        break;
                    default:
                        AddOrderBy(x => x.OrderDate);
                        break;
                }
            }
        }
    }
}
