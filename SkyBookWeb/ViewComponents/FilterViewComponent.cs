using Microsoft.AspNetCore.Mvc;
using SkyBookWeb.Application.Dtos;
using SkyBookWeb.Core.Entities;
using SkyBookWeb.Helpers;

namespace SkyBookWeb.ViewComponents
{
    public class FilterViewComponent : ViewComponent
    {
        public FilterViewComponent() { }
        public IViewComponentResult Invoke(Type type, List<OrderBySelection>? includePaths = null)
        {
            var result = new FilterDto
            {
                OrderBySelections = LoadHeaderEntityHelpers
                .GetHeaders(type)
                .Select(x => new OrderBySelection
                {
                    Title = x,
                    Value = x.ToLower()
                }).ToList()
            };
            
            if(includePaths != null)
            {
                result.OrderBySelections.AddRange(includePaths);
            }

            return View(result);
        }
    }
}
