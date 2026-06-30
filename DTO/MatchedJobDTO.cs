using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class MatchedJobDTO
    {
        public int JobId { get; set; }
        public string JobName { get; set; }
        public string Information { get; set; }
        public double CompatibilityScore { get; set; } // אחוז התאמה סופי
    }
}

