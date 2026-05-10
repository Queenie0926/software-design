using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EFCoreDomain.Models
{
    public class Product : BaseClass
    {
        [Required] public string? Name { get; set; }
        public string? Description { get; set; }
    }

}