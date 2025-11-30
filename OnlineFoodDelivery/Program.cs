using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineFoodDelivery
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========== FOOD DELIVERY SYSTEM ==========\n");

            var system = new OrderManagementSystem();

            // Register Restaurants
            var pizzaHut = new Restaurant("Pizza Hut", "contact@pizzahut.com", "555-1001");
            pizzaHut.AddMenuItem(new MenuItem("Margherita Pizza", 12.99m, "Pizza"));
            pizzaHut.AddMenuItem(new MenuItem("Pepperoni Pizza", 14.99m, "Pizza"));
            pizzaHut.AddMenuItem(new MenuItem("Garlic Bread", 4.99m, "Sides"));
            system.AddRestaurant(pizzaHut);

            var burgerKing = new Restaurant("Burger King", "contact@burgerking.com", "555-1002");
            burgerKing.AddMenuItem(new MenuItem("Whopper", 8.99m, "Burger"));
            burgerKing.AddMenuItem(new MenuItem("Chicken Sandwich", 7.99m, "Burger"));
            burgerKing.AddMenuItem(new MenuItem("French Fries", 2.99m, "Sides"));
            system.AddRestaurant(burgerKing);

            // Register Customers
            var customer1 = new Customer("john@email.com", "555-5001", "123 Main St");
            system.AddCustomer(customer1);

            var customer2 = new Customer("jane@email.com", "555-5002", "456 Oak Ave");
            system.AddCustomer(customer2);

            // Display available restaurants
            system.DisplayAllRestaurants();

            // ===== CUSTOMER 1: PLACE ORDER WITH PIZZA HUT =====
            Console.WriteLine("\n[SCENARIO 1] Customer John places order with Pizza Hut");
            Console.WriteLine("================================================\n");

            var order1 = system.CreateOrder(customer1, pizzaHut);
            order1.AddItem(pizzaHut.Menu[0], 2);  // 2x Margherita Pizza
            order1.AddItem(pizzaHut.Menu[2], 1);  // 1x Garlic Bread
            order1.DisplayOrderDetails();

            // Place and pay for order
            order1.PlaceOrder();
            order1.ProcessPayment(order1.TotalAmount);

            // Simulate order progress
            order1.UpdateStatus(OrderStatus.Preparing);
            System.Threading.Thread.Sleep(1000);
            order1.TrackOrder();

            order1.UpdateStatus(OrderStatus.Ready);
            System.Threading.Thread.Sleep(1000);

            order1.UpdateStatus(OrderStatus.Dispatched);
            System.Threading.Thread.Sleep(1000);
            order1.TrackOrder();

            order1.UpdateStatus(OrderStatus.InTransit);
            System.Threading.Thread.Sleep(1000);
            order1.TrackOrder();

            order1.UpdateStatus(OrderStatus.Delivered);
            System.Threading.Thread.Sleep(1000);
            order1.DisplayOrderDetails();

            // ===== CUSTOMER 2: PLACE ORDER WITH BURGER KING =====
            Console.WriteLine("\n[SCENARIO 2] Customer Jane places order with Burger King");
            Console.WriteLine("================================================\n");

            var order2 = system.CreateOrder(customer2, burgerKing);
            order2.AddItem(burgerKing.Menu[0], 1);  // 1x Whopper
            order2.AddItem(burgerKing.Menu[1], 1);  // 1x Chicken Sandwich
            order2.AddItem(burgerKing.Menu[2], 2);  // 2x French Fries
            order2.DisplayOrderDetails();

            // Place and pay
            order2.PlaceOrder();
            order2.ProcessPayment(order2.TotalAmount);
            order2.UpdateStatus(OrderStatus.Preparing);
            order2.UpdateStatus(OrderStatus.Ready);
            order2.UpdateStatus(OrderStatus.Delivered);

            Console.WriteLine("\n[FINAL] Display Order History");
            Console.WriteLine("================================================\n");

            system.DisplayOrderHistory(customer1);
            system.DisplayOrderHistory(customer2);

            Console.WriteLine("\n========== SYSTEM SHUTDOWN ==========");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
