using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EFCoreDomain.Models
{
    public class BaseClass
    {
        [Key] public Guid Id { get; set; }
    }
}