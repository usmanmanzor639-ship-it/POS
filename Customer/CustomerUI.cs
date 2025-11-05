using System;
using System.Collections.Generic;

namespace ShopManagementSystem
{
    internal class CustomerUI
    {
        private CustomerService customerService = new CustomerService();

        public void ShowCustomerMenu()
        {
            while (true)
            {
				System.Console.Clear();
                Console.WriteLine("-----CUSTOMER MANAGEMENT-----");

                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. View All Customers");
                Console.WriteLine("3. Update Customer");
                Console.WriteLine("4. Delete Customer");
                Console.WriteLine("5. Advance Search");
                Console.WriteLine("0. Go Back");

                Console.WriteLine("Enter your choice: ");
                string choice = System.Console.ReadLine();

                if (choice == "1")
                {
                    AddCustomer();
                }
                else if (choice == "2")
                {
                    ViewAllCustomers();
                }
                else if (choice == "3")
                {
                    UpdateCustomer();
                }
                else if (choice == "4")
                {
                    DeleteCustomer();
                }
                else if (choice == "5")
                {
                    AdvanceSearchMenu();
                }
                else if (choice == "0")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid option! Please select again.");
                }

                Console.ReadKey();
            }
        }

        public void AdvanceSearchMenu()
        {
			System.Console.Clear();
            Console.WriteLine("-----ADVANCE SEARCH-----");
            Console.WriteLine("1. Search Customer by Name");
            Console.WriteLine("2. Search Customer by First Character");
            Console.WriteLine("3. Search Customer by Phone Number");
            Console.WriteLine("4. Search Customer by Address");
            Console.WriteLine("5. Search Customer by Age");
            Console.WriteLine("0. Go Back");
            Console.WriteLine("Enter your choice: ");
            string choice = System.Console.ReadLine();

            if (choice == "1")
            {
                SearchCustomerByName();
            }
            else if (choice == "2")
            {
                SearchCustomerByFirstChar();
            }
            else if (choice == "3")
            {
                SearchCustomerByPhNo();
            }
            else if (choice == "4")
            {
                SearchCustomerByAddress();
            }
            else if (choice == "5")
            {
                SearchCustomerByAge();
            }
            else if (choice == "0")
            {
                return;
            }
            else
            {
                Console.WriteLine("Invalid choice! Please try again.");
            }
        }

        private void SearchCustomerByFirstChar()
        {
			System.Console.Clear();
            Console.WriteLine("--SEARCH CUSTOMER BY FIRST CHARACTER--");
            Console.WriteLine("Enter the first character of Customer Name to search: ");
            string firstChar = System.Console.ReadLine();
            List<CustomerModel> customers = customerService.SearchCustomerByFirstChar(firstChar);
            if (customers.Count > 0)
            {
                Console.WriteLine("Customers Found:");
                foreach (CustomerModel customer in customers)
                {
                    Console.WriteLine(customer.ToString());
                }
            }
            else
            {
                Console.WriteLine("No customers found with the given first character!");
            }
        }

        private void SearchCustomerByPhNo()
        {
			System.Console.Clear();
            Console.WriteLine("--SEARCH CUSTOMER BY PHONE NUMBER--");
            Console.WriteLine("Enter Phone Number to search: ");
            string phone = System.Console.ReadLine();
            CustomerModel customer = customerService.FindCustomerByPhoneNumber(phone);
            if (customer != null)
            {
                Console.WriteLine("Customer Found:");
                Console.WriteLine(customer.ToString());
            }
            else
            {
                Console.WriteLine("Customer not found with the given phone number!");
            }
        }

        private void SearchCustomerByAddress()
        {
			System.Console.Clear();
            Console.WriteLine("--SEARCH CUSTOMER BY ADDRESS--");
            Console.WriteLine("Enter Address to search: ");
            string address = System.Console.ReadLine();
            List<CustomerModel> customers = customerService.FindCustomerByAddress(address);
            if (customers.Count > 0)
            {
                Console.WriteLine("Customers Found:");
                foreach (CustomerModel customer in customers)
                {
                    Console.WriteLine(customer.ToString());
                }
            }
            else
            {
                Console.WriteLine("No customers found with the given address!");
            }
        }

        private void SearchCustomerByAge()
        {
			System.Console.Clear();
            Console.WriteLine("--SEARCH CUSTOMER BY AGE--");
            Console.WriteLine("Enter Age to search: ");
            int age = int.Parse(System.Console.ReadLine());
            List<CustomerModel> customers = customerService.FindCustomerByAge(age);
            if (customers.Count > 0)
            {
                Console.WriteLine("Customers Found:");
                foreach (CustomerModel customer in customers)
                {
                    Console.WriteLine(customer.ToString());
                }
            }
            else
            {
                Console.WriteLine("No customers found with the given age!");
            }
        }

        private void AddCustomer()
        {
			System.Console.Clear();
            Console.WriteLine("--ADD NEW CUSTOMER--");

            Console.WriteLine("Enter Customer Name: ");
            string name = System.Console.ReadLine();

            Console.WriteLine("Enter Phone Number: ");
            string phone = System.Console.ReadLine();

            Console.WriteLine("Enter Age: ");
            int age = int.Parse(System.Console.ReadLine());

            Console.WriteLine("Enter Address: ");
            string address = System.Console.ReadLine();

            CustomerModel newCustomer = new CustomerModel(name, phone, age, address);
            customerService.AddCustomer(newCustomer);

            Console.WriteLine("Customer added successfully!");
        }

        private void ViewAllCustomers()
        {
			System.Console.Clear();
            Console.WriteLine("VIEW ALL CUSTOMERS");

            List<CustomerModel> customers = customerService.GetAllCustomers();

            if (customers.Count == 0)
            {
                Console.WriteLine("No customers found!");
                return;
            }

            foreach (CustomerModel customer in customers)
            {
                Console.WriteLine(customer.ToString());
            }
        }

        private void SearchCustomerByName()
        {
			System.Console.Clear();
            Console.WriteLine("--SEARCH CUSTOMER--");

            Console.WriteLine("Enter Customer Name to search: ");
            string name = System.Console.ReadLine();

            CustomerModel customer = customerService.FindCustomerByName(name);

            if (customer != null)
            {
                Console.WriteLine("Customer Found:");
                Console.WriteLine(customer.ToString());
            }
            else
            {
                Console.WriteLine("Customer not found!");
            }
        }

        private void UpdateCustomer()
        {
			System.Console.Clear();
            Console.WriteLine("--UPDATE CUSTOMER--");

            Console.WriteLine("Enter the original Customer Name: ");
            string originalName = System.Console.ReadLine();

            CustomerModel existingCustomer = customerService.FindCustomerByName(originalName);

            if (existingCustomer == null)
            {
                Console.WriteLine("Customer not found!");
                return;
            }

            Console.WriteLine("Enter new Customer Name: ");
            string newName = System.Console.ReadLine();

            Console.WriteLine("Enter new Phone Number: ");
            string newPhone = System.Console.ReadLine();

            Console.WriteLine("Enter new Age: ");
            int newAge = int.Parse(System.Console.ReadLine());

            Console.WriteLine("Enter new Address: ");
            string newAddress = System.Console.ReadLine();

            bool updated = customerService.UpdateCustomer(
                originalName,
                newName,
                newPhone,
                newAge,
                newAddress
            );

            if (updated)
            {
                Console.WriteLine("Customer updated successfully!");
            }
            else
            {
                Console.WriteLine("Failed to update customer!");
            }
        }

        private void DeleteCustomer()
        {
			System.Console.Clear();
            Console.WriteLine("--DELETE CUSTOMER--");

            Console.WriteLine("Enter Customer Name to delete: ");
            string name = System.Console.ReadLine();

            CustomerModel customer = customerService.FindCustomerByName(name);

            if (customer == null)
            {
                Console.WriteLine("Customer not found!");
                return;
            }

            Console.WriteLine($"Found Customer: {customer.GetName()}");
            Console.WriteLine($"Are you sure you want to delete {name}? (Y/N): ");
            string confirmation = System.Console.ReadLine().Trim().ToUpper();

            if (confirmation == "Y")
            {
                bool deleted = customerService.DeleteCustomer(name);

                if (deleted)
                {
                    Console.WriteLine("Customer deleted successfully!");
                }
                else
                {
                    Console.WriteLine("Failed to delete customer!");
                }
            }
            else
            {
                Console.WriteLine("Deletion cancelled.");
            }
        }
    }
}
