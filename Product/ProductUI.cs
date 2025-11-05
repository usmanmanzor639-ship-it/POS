using System;
using System.Collections.Generic;

namespace ShopManagementSystem
{
    internal class ProductUI
    {
        private ProductService productService = new ProductService();

        public void ShowProductMenu()
        {
            while (true)
            {
				System.Console.Clear();
                Console.WriteLine("----PRODUCT MANAGEMENT----");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. View All Products");
                Console.WriteLine("3. Update Product");
                Console.WriteLine("4. Delete Product");
                Console.WriteLine("5. Advance Search Option");
                Console.WriteLine("0. Go Back");

                Console.WriteLine("Enter your choice: ");
                string choice = System.Console.ReadLine();

                if (choice == "1")
                {
                    AddProduct();
                }
                else if (choice == "2")
                {
                    ViewAllProducts();
                }
                else if (choice == "3")
                {
                    UpdateProduct();
                }
                else if (choice == "4")
                {
                    DeleteProduct();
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
                    Console.WriteLine("Invalid choice! Please try again.");
                }
                Console.ReadKey();
            }
        }

        public void AdvanceSearchMenu()
        {
			System.Console.Clear();
            Console.WriteLine("----ADVANCE SEARCH OPTIONS----");
            Console.WriteLine("1. Search Product by Name");
            Console.WriteLine("2. Search All Products by Price");
            Console.WriteLine("3. Find Products Between a Given Price Range");
            Console.WriteLine("4. Find Products with Price Difference");
            Console.WriteLine("5. Find Products by Substring");
            Console.WriteLine("0. Go Back");
            Console.WriteLine("Enter your choice: ");
            string choice = System.Console.ReadLine();

            if (choice == "1")
            {
                SearchProductByName();
            }
            else if (choice == "2")
            {
                SearchProductsByPrice();
            }
            else if (choice == "3")
            {
                SearchProductsByPriceRange();
            }
            else if (choice == "4")
                SearchProductsByPriceDifference();
            else if (choice == "5")
            {
                SearchProductsBySubstring();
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

        private void AddProduct()
        {
			System.Console.Clear();
            Console.WriteLine("--ADD NEW PRODUCT--");

            Console.WriteLine("Enter Product Name: ");
            string name = System.Console.ReadLine();

            Console.WriteLine("Enter Purchase Price: ");
            double purchasePrice = double.Parse(System.Console.ReadLine());

            Console.WriteLine("Enter Sale Price: ");
            double salePrice = double.Parse(System.Console.ReadLine());

            Console.WriteLine("Enter Discount (%): ");
            double discount = double.Parse(System.Console.ReadLine());

            ProductModel product = new ProductModel(name, purchasePrice, salePrice, discount);
            productService.AddProduct(product);

            Console.WriteLine("Product added successfully!");
        }

        private void ViewAllProducts()
        {
			System.Console.Clear();
            Console.WriteLine("--ALL PRODUCTS--");

            List<ProductModel> products = productService.GetAllProducts();

            if (products.Count == 0)
            {
                Console.WriteLine("No products found!");
                return;
            }

            foreach (ProductModel product in products)
            {
                Console.WriteLine(product.ToString());
            }
        }

        private void SearchProductByName()
        {
			System.Console.Clear();
            Console.WriteLine("--SEARCH PRODUCT--");

            Console.WriteLine("Enter Product Name to search: ");
            string name = System.Console.ReadLine();

            ProductModel product = productService.FindProductByName(name);

            if (product != null)
            {
                Console.WriteLine("Product Found:");
                Console.WriteLine(product.ToString());
            }
            else
            {
                Console.WriteLine("Product not found!");
            }
        }

        private void SearchProductsByPrice()
        {
			System.Console.Clear();
            Console.WriteLine("--SEARCH PRODUCTS BY PRICE--");
            Console.WriteLine("Enter Sale Price to search: ");
            double price = double.Parse(System.Console.ReadLine());
            List<ProductModel> products = productService.FindProductsByPrice(price);
            if (products.Count > 0)
            {
                Console.WriteLine($"Found {products.Count} products:");
                foreach (var product in products)
                {
                    Console.WriteLine(product.ToString());
                }
            }
            else
            {
                Console.WriteLine("No products found with the given price!");
            }
        }

        private void SearchProductsByPriceRange()
        {
			System.Console.Clear();
            Console.WriteLine("--SEARCH PRODUCTS BY PRICE RANGE--");
            Console.WriteLine("Enter Minimum Price: ");
            double minPrice = double.Parse(System.Console.ReadLine());
            Console.WriteLine("Enter Maximum Price: ");
            double maxPrice = double.Parse(System.Console.ReadLine());
            List<ProductModel> products = productService.FindProductsByPriceRange(
                minPrice,
                maxPrice
            );
            if (products.Count > 0)
            {
                Console.WriteLine($"Found {products.Count} products:");
                foreach (var product in products)
                {
                    Console.WriteLine(product.ToString());
                }
            }
            else
            {
                Console.WriteLine("No products found in the given price range!");
            }
        }

        private void SearchProductsByPriceDifference()
        {
			System.Console.Clear();
            Console.WriteLine("--SEARCH PRODUCTS BY PRICE DIFFERENCE--");
            Console.WriteLine("Enter Price Difference: ");
            double priceDiff = double.Parse(System.Console.ReadLine());
            List<ProductModel> products = productService.FindProductByPirceDiff(priceDiff);
            if (products.Count > 0)
            {
                Console.WriteLine($"Found {products.Count} products:");
                foreach (var product in products)
                {
                    Console.WriteLine(product.ToString());
                }
            }
            else
            {
                Console.WriteLine("No products found with the given price difference!");
            }
        }

        private void SearchProductsBySubstring()
        {
			System.Console.Clear();
            Console.WriteLine("--SEARCH PRODUCTS BY SUBSTRING--");
            Console.WriteLine("Enter Substring to search in Product Names: ");
            string substring = System.Console.ReadLine();
            List<ProductModel> products = productService.FindProductsBySubString(substring);
            if (products.Count > 0)
            {
                Console.WriteLine($"Found {products.Count} products:");
                foreach (var product in products)
                {
                    Console.WriteLine(product.ToString());
                }
            }
            else
            {
                Console.WriteLine("No products found with the given substring!");
            }
        }

        private void UpdateProduct()
        {
			System.Console.Clear();
            Console.WriteLine("--UPDATE PRODUCT--");

            Console.WriteLine("Enter Product Name to Update: ");
            string name = System.Console.ReadLine();

            ProductModel product = productService.FindProductByName(name);

            if (product == null)
            {
                Console.WriteLine("Product not found!");
                return;
            }

            Console.WriteLine(
                $"Enter New Sale Price (current: {product.GetSalePrice()}): "
            );
            double newSalePrice = double.Parse(System.Console.ReadLine());

            Console.WriteLine($"Enter New Discount (current: {product.GetDiscount()}): ");
            double newDiscount = double.Parse(System.Console.ReadLine());

            bool updated = productService.UpdateProduct(name, newSalePrice, newDiscount);

            if (updated)
            {
                Console.WriteLine("Product updated successfully!");
            }
            else
            {
                Console.WriteLine("Failed to update product!");
            }
        }

        private void DeleteProduct()
        {
			System.Console.Clear();
            Console.WriteLine("--DELETE PRODUCT--");

            Console.WriteLine("Enter Product Name to Delete: ");
            string name = System.Console.ReadLine();

            ProductModel product = productService.FindProductByName(name);

            if (product == null)
            {
                Console.WriteLine("Product not found!");
                return;
            }

            Console.WriteLine($"Found: {product.GetName()}");
            Console.WriteLine($"Are you sure you want to delete {name}? (Y/N): ");
            string confirm = System.Console.ReadLine().Trim().ToUpper();

            if (confirm == "Y")
            {
                bool deleted = productService.DeleteProduct(name);

                if (deleted)
                {
                    Console.WriteLine("Product deleted successfully!");
                }
                else
                {
                    Console.WriteLine("Failed to delete product!");
                }
            }
            else
            {
                Console.WriteLine("Deletion cancelled.");
            }
        }
    }
}
