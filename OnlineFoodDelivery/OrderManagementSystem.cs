using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineFoodDelivery
{
    internal class OrderManagementSystem
    {
        private List<Customer> customers;
        private List<Restaurant> restaurants;
        private List<Order> orders;

        public OrderManagementSystem()
        {
            customers = new List<Customer>();
            restaurants = new List<Restaurant>();
            orders = new List<Order>();
        }

        public void AddCustomer(Customer customer)
        {
            customers.Add(customer);
            Console.WriteLine($"[SYSTEM] Customer '{customer.Email}' registered");
        }

        public void AddRestaurant(Restaurant restaurant)
        {
            restaurants.Add(restaurant);
            Console.WriteLine($"[SYSTEM] Restaurant '{restaurant.Name}' registered");
        }

        public Customer FindCustomerByEmail(string email)
        {
            return customers.FirstOrDefault(c => c.Email == email);
        }

        public Restaurant FindRestaurantByName(string name)
        {
            return restaurants.FirstOrDefault(r => r.Name == name);
        }

        public Order CreateOrder(Customer customer, Restaurant restaurant)
        {
            var order = new Order(customer, restaurant);
            orders.Add(order);
            return order;
        }

        public void DisplayAllRestaurants()
        {
            Console.WriteLine("\n========== AVAILABLE RESTAURANTS ==========");
            foreach (var restaurant in restaurants)
            {
                Console.WriteLine($"\n{restaurant.Name}");
                Console.WriteLine("Menu Items:");

                if (restaurant.Menu.Count == 0)
                {
                    Console.WriteLine("  (No items available)");
                }
                else
                {
                    foreach (var item in restaurant.Menu)
                    {
                        Console.WriteLine($"  - {item}");
                    }
                }
            }
            Console.WriteLine($"==========================================\n");
        }

        public void DisplayOrderHistory(Customer customer)
        {
            Console.WriteLine($"\n========== ORDER HISTORY FOR {customer.Email.ToUpper()} ==========");

            if (customer.OrderHistory.Count == 0)
            {
                Console.WriteLine("No orders found");
            }
            else
            {
                foreach (var order in customer.OrderHistory)
                {
                    Console.WriteLine($"Order ID: {order.OrderID}");
                    Console.WriteLine($"Restaurant: {order.Restaurant.Name}");
                    Console.WriteLine($"Total: ${order.TotalAmount:F2}");
                    Console.WriteLine($"Delivered: {order.DeliveredAt:g}");
                    Console.WriteLine("---");
                }
            }
            Console.WriteLine($"======================================\n");
        }
    }
}
