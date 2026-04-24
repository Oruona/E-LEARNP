using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace E_LEARNP.Models
{
    public class Rs
    {
        public int QuestnID { get; set; }

        [MaxLength(30)]
        public string? Subject { get; set; }

    }
}
