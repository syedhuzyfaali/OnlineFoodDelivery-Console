using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineFoodDelivery
{
    internal class Restaurant:User
    {
        public string Name { get; set; }
        public List<MenuItem> Menu { get; set; }
        public decimal Rating { get; set; }

        public Restaurant(string name, string email, string phone)
            : base(email, phone)
        {
            Name = name;
            Menu = new List<MenuItem>();
            Rating = 0;
        }

        public void AddMenuItem(MenuItem item)
        {
            Menu.Add(item);
            Console.WriteLine($"[RESTAURANT] MenuItem '{item.Name}' added to {Name}");
        }

        public void RemoveMenuItem(string menuItemID)
        {
            var item = Menu.FirstOrDefault(m => m.MenuItemID == menuItemID);
            if (item != null)
            {
                Menu.Remove(item);
                Console.WriteLine($"[RESTAURANT] MenuItem '{item.Name}' removed from {Name}");
            }
        }
    }
}
