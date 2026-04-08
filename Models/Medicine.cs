using System.ComponentModel.DataAnnotations;

namespace MedicineApp.Models
{
    public class Medicine
    {
        [Required]
        public string FullName { get; set; }

        public string Notes { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        [Required]
        public string Brand { get; set; }
    }
}