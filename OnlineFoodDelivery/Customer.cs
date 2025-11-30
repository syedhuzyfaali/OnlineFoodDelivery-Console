using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineFoodDelivery
{
    internal class Customer:User
    {
        public string Address { get; set; }
        public List<Order> OrderHistory { get; set; }

        public Customer(string email, string phone, string address)
            : base(email, phone)
        {
            Address = address;
            OrderHistory = new List<Order>();
        }
    }
}
