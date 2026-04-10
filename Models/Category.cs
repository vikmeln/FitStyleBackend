using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FitStyle.Models
{
    [Index(nameof(Name), IsUnique = true)]
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Название не должно превышать 100 символов")]
        public string Name { get; set; }
    }
}
