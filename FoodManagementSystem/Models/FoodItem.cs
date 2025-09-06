using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MasterDetailsApp.Models
{
    public class FoodItem
    {
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        public string Name { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        // FK
        public int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; }
    }
}
