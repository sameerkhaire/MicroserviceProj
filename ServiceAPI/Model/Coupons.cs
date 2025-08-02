using System.ComponentModel.DataAnnotations;

namespace ServiceAPI.Model
{
    public class Coupons
    {
        [Key]
        public int CouponId { get; set; }
        [Required]
        public string CouponCode { get; set; }
        [Required]
        public double DiscountAmount {  get; set; }
        public int MinAmount { get; set; }

    }
}
