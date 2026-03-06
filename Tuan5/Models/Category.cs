using Tuan5.Models;
using System.ComponentModel.DataAnnotations;

namespace Tuan5.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required]
        public string Name { get; set; }

        public List<Book>? Books { get; set; }
    }
}