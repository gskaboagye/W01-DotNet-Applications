using System.ComponentModel.DataAnnotations;

namespace ContosoPizza.Models
{
    public class Pizza
    {
        // Unique identifier
        public int Id { get; set; }

        // Pizza name
        [Required(ErrorMessage = "Pizza name is required.")]
        [StringLength(100, ErrorMessage = "Pizza name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        // Indicates whether the pizza is gluten free
        public bool IsGlutenFree { get; set; }
    }
}