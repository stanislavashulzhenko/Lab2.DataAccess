using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace Lab2.DataAccess
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        [StringLength(60)]
        public string Author { get; set; }

        [Required]
        [Range(1, 10000)]
        public int PageCount { get; set; }

        public Library? Library { get; set; }
        public Publisher? Publisher { get; set; }
    }
}
