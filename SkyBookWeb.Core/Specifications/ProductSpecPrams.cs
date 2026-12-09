
namespace SkyBookWeb.Core.Specifications
{
    public class ProductSpecPrams : BaseSpecParams
    {
        public int? CategoryId { get; set; }
        public bool IncludeCategory { get; set; } = false;
    }
}
