using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogEngine.Domain.Models
{
    public class Category
    {
        public string? Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
    }
}
