using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class RadarData
    {
        public List<string> TalentNames { get; set; } = new List<string> { "אומנותי", "חקרני", "חברותי", "יזמי", "מנהלתי", "ביצועי" };
        public List<double> UserScores { get; set; } // ציוני המשתמש מנורמלים (0-100)
        public List<double> JobRequirements { get; set; } // דרישות המקצוע (0-100)
    }
}
