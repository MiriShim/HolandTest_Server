using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class UsersDTO
    {
        public string UserName { get; set; }
        public int UserId { get; set; }
        public string Email { get; set; }
        public Nullable<int> Age { get; set; }
        public string Phone { get; set; }
        public Nullable<bool> Gender { get; set; }
        public Nullable<int>  ScoreEnjoy { get; set; }



    }
}
