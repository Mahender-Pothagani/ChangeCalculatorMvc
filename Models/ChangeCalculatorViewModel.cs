using System.ComponentModel.DataAnnotations;

namespace ChangeCalculatorMvc.Models
{
    public class ChangeCalculatorViewModel
    {
        [Required(ErrorMessage = "Please enter the amount given.")]
        [Range(0.01, 100000, ErrorMessage = "Amount given must be greater than 0.")]
        public decimal? AmountGiven { get; set; }

        [Required(ErrorMessage = "Please enter the product price.")]
        [Range(0.01, 100000, ErrorMessage = "Product price must be greater than 0.")]
        public decimal? ProductPrice { get; set; }

        public decimal? ChangeAmount { get; set; }

        public List<string> Denominations { get; set; } = new List<string>();

        public string? ErrorMessage { get; set; }
    }
}