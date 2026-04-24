using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_LEARNP.Models
{
    public class TermSessionWeightConfig
    {
        public int Id { get; set; }

        public string Term { get; set; }            // e.g. "Ist Term"
        public string Session { get; set; }         // e.g. "2025/2026"

        public decimal CBTWeight { get; set; }      // e.g. 0.6
        public decimal CAWeight { get; set; }
        // e.g. 0.4
        [NotMapped] // ✅ EF Core will now ignore this property
        public Dictionary<string, decimal> CBTWeights { get; set; } = new Dictionary<string, decimal>();

    }
}
