using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MasterDetailsApp.Models
{
    public class Restaurant
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; }

        [StringLength(250)]
        public string Address { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<FoodItem> FoodItems { get; set; } = new();
    }
}
