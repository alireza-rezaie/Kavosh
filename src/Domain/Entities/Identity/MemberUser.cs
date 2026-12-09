using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Identity
{
    public class MemberUser
    {
        public int Id { get; set; }
        
        public long BaleUserId { get; set; }
        
        public string FullName { get; set; } = string.Empty;
        
        public string NationalCode { get; set; } = string.Empty;
        
        public string Phone { get; set; } = string.Empty;
        
        public int Score { get; set; }
        
        public DateTime CreatedAt { get; set; }

    }
}
