using System.Security.Cryptography.X509Certificates;

namespace Shopping_System
{
    internal class Program
    {
        static public List<string> cartList = new List<string>();
        static public Dictionary<string, double> ItemPrices = new Dictionary<string, double>()
            {
                {"Camera" , 1000},
                {"TV" , 12000},
                {"LabTop" , 19000},
                {"Watch",6000 }

            };
        static Stack<string> actions = new Stack<string>();
        static void Main(string[] args)
        {


            while (true)
            {
                Console.WriteLine("1.Add Item");
                Console.WriteLine("2.View Cart");
                Console.WriteLine("3.Remove Item");
                Console.WriteLine("4. Check Out");
                Console.WriteLine("5.Undo Actions");
                Console.WriteLine("6.Exits");
                string choise = Console.ReadLine();
                int intChoice = Convert.ToInt32(choise);
                switch (intChoice)
                {
                    case 1:
                        AddItem();
                        break;
                    case 2:
                        ViewCart();
                        break;
                    case 3:
                        RemoveItem();
                        break;
                    case 4:
                        CheckOut();
                        break;
                    case 5:
                        Undo();
                        break;
                    case 6:
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Invalid Code Entered , please try again");
                        break;

                }
            }
        }

        public static void AddItem()
        {
            Console.WriteLine("Avaiable Item");
            foreach (var item in ItemPrices)
            {
                Console.WriteLine($"Item : {item.Key} Price : {item.Value}");
                Console.WriteLine("Piease Enter product name ");
            }
            string cartitem = Console.ReadLine();
            if (ItemPrices.ContainsKey(cartitem))
            {
                cartList.Add(cartitem);
                actions.Push($"{cartitem} added to Cart");
                Console.WriteLine($" Item {cartitem} is added to your Cart");
            }
            else
            {
                Console.WriteLine("Item is out of stack or not avaible");
            }

        }
        public static void ViewCart()
        {
            Console.WriteLine("Your Cart Item");
            var PriceCollection = GetCartPrice();
            if (PriceCollection.Any())
            {
                foreach (var item in PriceCollection)
                {
                    Console.WriteLine($"Item : {item.Item1} , Price {item.Item2}");
                }
            }
            else { Console.WriteLine("Cart is Empty"); }
        }
        public static IEnumerable<Tuple<string, double>> GetCartPrice()
        {
            var cartprices = new List<Tuple<string, double>>();
            foreach (var item in cartList)
            {
                double price = 0;
                bool found = ItemPrices.TryGetValue(item, out price);
                if (found == true)
                {
                    Tuple<string, double> itemprices = new Tuple<string, double>(item, price);
                    cartprices.Add(itemprices);
                }

            }
            return cartprices;
        }
        public static void RemoveItem()
        {
            ViewCart();
            if (cartList.Any())
            {
                Console.WriteLine("Please Select item to remove");
                string itemRemove = Console.ReadLine();
                if (cartList.Contains(itemRemove))
                {
                    cartList.Remove(itemRemove);
                    actions.Push($"{itemRemove} removed to Cart");
                    Console.WriteLine($"Item {itemRemove} is removed");
                }
                else { Console.WriteLine("Item is not Found"); }
            }
        }
        public static void CheckOut()
        {
            if (cartList.Any())
            {
                double totalPrice = 0;
                var ItenInCar = GetCartPrice();
                foreach (var item in ItenInCar)
                {
                    totalPrice += item.Item2;
                    Console.WriteLine(item.Item1 + "  " + item.Item2);
                }
                Console.WriteLine($"Total Price to Pay : {totalPrice}");
                Console.WriteLine("Please proceed to payment \n Thank you for Shopping with us");
                cartList.Clear();
            }
        }
        public static void Undo()
        {
            if (actions.Any())
            {
                string LastAction=actions.Pop();
                Console.WriteLine($"Your Last Actions is {LastAction}");
                var actionarray=LastAction.Split();
                if (LastAction.Contains("added"))
                {
                    cartList.Remove(actionarray[0]);
                }
                else if(LastAction.Contains("removed"))
                {
                    
                        cartList.Add(actionarray[0]);
                    
                }
                else
                {
                    Console.WriteLine("Check Out");
                }
            }

        }
    }
}

