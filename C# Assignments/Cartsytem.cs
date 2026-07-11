using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;

namespace C__Assignments
{
    public class Cartsytem
    {
        public int id {  get; set; }
        public string product { get; set; }
        public double price {  get; set; }
        public static void ViewProducts(List<Cartsytem> product)
        {
            foreach(Cartsytem c in product)
            {
                Console.WriteLine($"{c.id}. {c.product}. {c.price}");
            }
        }

        public static void AddProductsToCart(List<Cartsytem> product, List<Cartsytem> cart)
        {
            Console.WriteLine("Enter the Id to add product to cart");
            string answer = "Y";
            while (answer == "Y")
            {
                if(!int.TryParse(Console.ReadLine(), out int myproduct))
                {
                    Console.WriteLine("Invalid input. Enter a number");
                    continue;
                }
                Cartsytem pickedproduct = product.FirstOrDefault(x => x.id == myproduct);
                if(pickedproduct != null)
                {
                    cart.Add(pickedproduct);
                    Console.WriteLine($"{pickedproduct.product} is added to cart.");
                    Console.WriteLine("Add more product? Y/N");
                    answer = Console.ReadLine().ToUpper();
                }
                else
                {
                    Console.WriteLine("No product found.");
                }
            }
        }

        public static void ViewCart(List<Cartsytem> cart)
        {
            Console.WriteLine("Products in cart");
            if (cart.Count == 0)
            {
                Console.WriteLine("Cart is empty");
                return;
            }
            double total = 0;
            foreach (Cartsytem c in cart)
            {
                Console.WriteLine($"{c.product}. {c.price}");
                total += c.price;
            }
            Console.WriteLine();
            Console.WriteLine($"Items = {cart.Count}");
            Console.WriteLine($"Total = {total}");
        }

        public static void RemoveProductFromCart(List<Cartsytem> cart)
        {
            if (cart.Count == 0)
            {
                Console.WriteLine("Cart is empty");
                return;
            }
            Console.WriteLine("Remove product from cart? Y/N");
            string answer = Console.ReadLine().ToUpper();
            while (answer == "Y")
            {
                Console.WriteLine("Enter the Id to remove product from cart");
                if (!int.TryParse(Console.ReadLine(), out int myproduct))
                {
                    Console.WriteLine("Invalid input. Enter a number");
                    continue;
                }
                Cartsytem removwproduct = cart.FirstOrDefault(x => x.id == myproduct);
                if (removwproduct != null)
                {
                    cart.Remove(removwproduct);
                    Console.WriteLine($"{removwproduct.product} is removed from cart.");
                    Console.WriteLine("Remove more product? Y/N");
                    answer = Console.ReadLine().ToUpper();
                }
                else
                {
                    Console.WriteLine("No product found.");
                }
            }
        }

        public static void CheckOut(List<Cartsytem> cart)
        {
            Console.WriteLine("Checkout");
            if (cart.Count == 0)
            {
                Console.WriteLine("Cart is empty");
                return;
            }
            Console.WriteLine($"Proceed Checkout? Y/N");
            string userAnswer = Console.ReadLine().ToUpper();

            if (userAnswer == "Y")
            {
                Console.WriteLine("Payment Successful!");
                Console.WriteLine("Thank you for shopping with us.");

            }
            else
            {
                Console.WriteLine("Checkout cancelled.");
            }
        }

    }
}
