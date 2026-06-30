using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class SatisfactionStatDTO
    {
        public int EnjoyLevel { get; set; } // מידת ההנאה (1-5)
        public int Count { get; set; }      // כמה משתמשים בחרו במידה הזו
    }
}
