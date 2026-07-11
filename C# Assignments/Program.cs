// See https://aka.ms/new-console-template for more information

using C__Assignments;

//Console.WriteLine("Hello, World!");
List<Cartsytem> listOfProducts = new List<Cartsytem>();
listOfProducts.Add(new Cartsytem { id = 1, product = "Pineapple", price = 2000 });
listOfProducts.Add(new Cartsytem { id = 2, product = "Apple", price = 1500 });
listOfProducts.Add(new Cartsytem { id = 3, product = "Mango", price = 3000 });
listOfProducts.Add(new Cartsytem { id = 4, product = "Pawpaw", price = 1000 });
listOfProducts.Add(new Cartsytem { id = 5, product = "Orange", price = 2700 });
listOfProducts.Add(new Cartsytem { id = 6, product = "Carrot", price = 3300 });
listOfProducts.Add(new Cartsytem { id = 7, product = "Watermelon", price = 3500 });
listOfProducts.Add(new Cartsytem { id = 8, product = "Cashew", price = 1900 });
listOfProducts.Add(new Cartsytem { id = 9, product = "Grape", price = 4000 });
listOfProducts.Add(new Cartsytem { id = 10, product = "Cucumber", price = 4500 });

List<Cartsytem> cart = new List<Cartsytem>();


Cartsytem.ViewProducts(listOfProducts);
Cartsytem.AddProductsToCart(listOfProducts, cart);
Cartsytem.ViewCart(cart);
Cartsytem.RemoveProductFromCart(cart);
Cartsytem.ViewCart(cart);
Cartsytem.CheckOut(cart);