using System;
using System.Collections.Generic;

namespace ShopManagementSystem
{
    internal class OrderUI
    {
        private readonly OrderService orderService;
        private readonly CustomerService customerService;
        private readonly ProductService productService;

        public OrderUI()
        {
            orderService = new OrderService();
            customerService = new CustomerService();
            productService = new ProductService();
        }

        public void CreateNewSale()
        {
			System.Console.Clear();
            Console.WriteLine("--- CREATE NEW SALE ---");

            Console.WriteLine("Enter customer name: ");
            string customerName = System.Console.ReadLine();

            CustomerModel customer = customerService.FindCustomerByName(customerName);

            if (customer == null)
            {
                Console.WriteLine("New customer. Please provide details:");
                Console.WriteLine("Enter Phone Number: ");
                string phone = System.Console.ReadLine();
                Console.WriteLine("Enter Age: ");
                int age = int.Parse(System.Console.ReadLine());
                Console.WriteLine("Enter Address: ");
                string address = System.Console.ReadLine();

                customer = new CustomerModel(customerName, phone, age, address);
                customerService.AddCustomer(customer);
                Console.WriteLine("New customer created and saved.");
            }
            else
            {
                Console.WriteLine($"Existing customer found: {customer.GetName()}");
            }

            OrderModel newOrder = new OrderModel(
                customer.GetName(),
                customer.GetPhoneNumber(),
                customer.GetAge(),
                customer.GetAddress()
            );

            while (true)
            {
                Console.WriteLine("Enter product name to add (or type 'done' to finish): ");
                string productName = System.Console.ReadLine();

                if (productName == "done")
                {
                    break;
                }

                ProductModel product = productService.FindProductByName(productName);
                if (product == null)
                {
                    Console.WriteLine("Product not found!");
                    continue;
                }

                Console.WriteLine(
                    $"Found: {product.GetName()} | Price: {product.GetSalePrice()} | Discount: {product.GetDiscount()}%"
                );
                Console.WriteLine("Enter quantity: ");
                int quantity = int.Parse(System.Console.ReadLine());

                OrderItemModel item = new OrderItemModel(
                    product.GetName(),
                    product.GetSalePrice(),
                    product.GetDiscount(),
                    quantity
                );

                newOrder.AddItems(item);
                Console.WriteLine("Product added to order.");
            }

            if (newOrder.OrderList.Count > 0)
            {
                orderService.CreateNewOrder(newOrder);

                Console.WriteLine("--- ORDER SUMMARY ---");
				System.Console.WriteLine($"Customer: {newOrder.GetCustomerName()}");
				System.Console.WriteLine($"Date: {newOrder.GetOrderDate()}");
				System.Console.WriteLine("Items:");
                foreach (var item in newOrder.OrderList)
                {
					System.Console.WriteLine(
                        $"- {item.GetProductName()} x{item.GetQuantity()} = {item.GetSubtotal()}"
                    );
                }
                Console.WriteLine($"TOTAL BILL: {newOrder.GetTotalAmount()}");
            }
            else
            {
                Console.WriteLine("No items added. Order cancelled.");
            }

            Console.ReadKey();
        }

        public void ShowHistoryMenu()
        {
			System.Console.Clear();
            Console.WriteLine("VIEW ORDER HISTORY");
            Console.WriteLine("1. View All Orders");
            Console.WriteLine("2. View Orders by Customer Name");
            Console.WriteLine("0. Go Back");
            Console.WriteLine("Enter your choice: ");
            string choice = System.Console.ReadLine();

            if (choice == "1")
            {
                List<OrderModel> orders = orderService.GetAllOrders();
                DisplayOrders(orders);
            }
            else if (choice == "2")
            {
                Console.WriteLine("Enter customer name: ");
                string name = System.Console.ReadLine();
                List<OrderModel> orders = orderService.GetAllOrders();

                List<OrderModel> filtered = new List<OrderModel>();
                foreach (var order in orders)
                {
                    if (order.GetCustomerName() == name)
                    {
                        filtered.Add(order);
                    }
                }

                DisplayOrders(filtered);
            }
            else if (choice == "0")
            {
                return;
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }

            Console.ReadKey();
        }

        private void DisplayOrders(List<OrderModel> orders)
        {
            if (orders.Count == 0)
            {
                Console.WriteLine("No orders found.");
                return;
            }

            foreach (var order in orders)
            {
                Console.WriteLine("--------------------------------------------");
				System.Console.WriteLine(
                    $"Customer: {order.GetCustomerName()} | Date: {order.GetOrderDate()}"
                );
				System.Console.WriteLine($"Phone: {order.GetPhoneNo()} | Address: {order.GetAddress()}");
				System.Console.WriteLine("Items:");
                foreach (var item in order.OrderList)
                {
					System.Console.WriteLine(
                        $"- {item.GetProductName()} (x{item.GetQuantity()}) = {item.GetSubtotal()}"
                    );
                }
                Console.WriteLine($"Total: {order.GetTotalAmount()}");
                Console.WriteLine("--------------------------------------------\n");
            }
        }
    }
}
