using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using SkyBookWeb.Core.Interfaces;

namespace SkyBookWeb.Core.Entities
{
    public class OrderHeader : BaseEntity, IEntity<int>
    {
        [Display(AutoGenerateField = false)]
        public string ApplicationUserId { get; set; }
        [ForeignKey("ApplicationUserId")]
        [ValidateNever]
        [Display(AutoGenerateField = false)]
        public ApplicationUser ApplicationUser { get; set; }
        public DateTime OrderDate { get; set; }
        [Display(AutoGenerateField = false)]
        public DateTime ShippingDate { get; set; }
        public double OrderTotal { get; set; }
        [Display(AutoGenerateField = false)]
        public string? OrderStatus { get; set; }
        [Display(AutoGenerateField = false)]
        public string? TrackingNumber { get; set; }
        [Display(AutoGenerateField = false)]
        public string? Carrier { get; set; }
        [Display(AutoGenerateField = false)]
        public string? SessionId { get; set; }
        [Display(AutoGenerateField = false)]
        public string? PaymentIntentId { get; set; }
        public string PhoneNumber { get; set; }
        [Display(AutoGenerateField = false)]
        public string StreetAddress { get; set; }
        [Display(AutoGenerateField = false)]
        public string City { get; set; }
        [Display(AutoGenerateField = false)]
        public string State { get; set; }
        [Display(AutoGenerateField = false)]
        public string PostalCode { get; set; }
        public string Name { get; set; }
        [ValidateNever]
        public IEnumerable<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}
