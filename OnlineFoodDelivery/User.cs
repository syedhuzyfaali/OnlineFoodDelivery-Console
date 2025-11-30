using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineFoodDelivery
{
    internal class User
    {
        public string UserID { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime CreatedAt { get; set; }

        public User(string email, string phone)
        {
            UserID = Guid.NewGuid().ToString();
            Email = email;
            Phone = phone;
            CreatedAt = DateTime.Now;
        }
    }
}
