using System;
using System.Collections.Generic;
namespace Task14noyabr
{
    internal class Program
    {
        /*public delegate bool ProductFilter(Product product);                     //task3 -  Delegate tapşırığı*/

        static void Main(string[] args)
        {
            /*int movcud_balans = 500;                                         //task1 - Interface tapşırığı
               Console.WriteLine("Movcud balans: "+movcud_balans);
               int odenis = 600;
               Console.WriteLine("Cixartmaq istediyiniz mebleg: " + odenis);
             // IPayment obyektlərini listdə saxlamaq
            List<IPayment> payments = new List<IPayment>()
            {
                new CardPayment(movcud_balans),
                //new CashPayment()
            };

           // Hər bir obyektin Pay və GetPaymentInfo metodlarını çağırmaq

           foreach (var payment in payments)
            {
              payment.Pay(odenis);
              Console.WriteLine(payment.GetPaymentInfo());            
            }*/
            /*List<Product> products = new List<Product>()                        //task3 - Delegate tapşırığı
            {
                new Product(1, "Alma", 3, "Erzaq"),
                new Product(2, "TV", 1800, "Elektronika"),
                new Product(3, "Corwk", 1, "Erzaq"),
                new Product(4, "Laptop", 2500, "Elektronika"),
                new Product(5, "Avocado", 5, "Food"),
                new Product(6, "Redmi", 650, "Elektronika")
            };

            // Qiymeti 10-dan ucuz olan mehsullar
            var mehsul1 = FilterProducts(products, p => p.Price >500);
            Console.WriteLine("Qiymeti 10-dan ucuz olan mehsullar:");
            PrintProducts(mehsul1);

            // kateqoriyasi  Food olan mehsullar
            var foods = FilterProducts(products, p => p.Category == "Erzaq");
            Console.WriteLine("\n'Erzaq' kateqoriyasına aid mehsullar:");
            PrintProducts(foods);

            //  Adı A ile başlayan mehsullar
            var Mehsullar = FilterProducts(products, p => p.Name.StartsWith("A"));
            Console.WriteLine("\nAdı 'A' ile başlayan mehsullar:");
            PrintProducts(Mehsullar);*/
            /*IRepository<Student> repository = new InMemoryRepository<Student>();  //task 2 - Generics tapşırığı

            var s1 = new Student { Id = 1, Name = "Ali" };
            var s2 = new Student { Id = 2, Name = "Asif" };
            var s3 = new Student { Id = 3, Name = "Murad" };

            repository.Add(s1);
            repository.Add(s2);
            repository.Add(s3);
 
            repository.Remove(s2);

            Console.WriteLine("Repository-de qalan telebeler:");
            foreach (var student in repository.GetAll())
            {
                Console.WriteLine($"{student.Id} - {student.Name}");
            }

            Console.ReadLine();*/

        }

       /* public static List<Product> FilterProducts(List<Product> products, ProductFilter filter)    //task3 - Delegate tapşırığı
        {
            List<Product> result = new List<Product>();

            foreach (var product in products)
            {
                if (filter(product))
                {
                    result.Add(product);
                }
            }
            return result;
        }
        public static void PrintProducts(List<Product> products)
        {
            foreach (var p in products)
            {
                Console.WriteLine($"{p.Id}. {p.Name} - {p.Price} AZN - {p.Category}");
            }
        }*/
    }
}
/*public interface IPayment      //task1 -Interface tapşırığı
{
    void Pay(int amount);
    string GetPaymentInfo();
}

class CardPayment : IPayment
{
    public int Balance { get; set; }

    public CardPayment(int balance)
    {
        Balance = balance;
    }
    public void Pay(int amount)
    {
        if (Balance >= amount)
        {
            Balance -= amount;
            Console.WriteLine("Kart odenisi ugurludur.");
        }
        else
        {
            Console.WriteLine("Kart odenisi ugursuzdur. Balansda kifayet qeder pul yoxdur.");
        }
    }
    public string GetPaymentInfo()
    {
        return $"Kart balansi: {Balance}";
    }
}
class CashPayment : IPayment
{
    public void Pay(int amount)
    {
        Console.WriteLine($"Kart odenisi tamamlandi: {amount}");
    }

    public string GetPaymentInfo()
    {
        return "Nagd odenis – balans yoxdur.";
    }
}*/
/*class Product                     //task3 - Delegate tapşırığı
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Price { get; set; }
    public string Category { get; set; }

    public Product(int id, string name, int price, string category)
    {
        Id = id;
        Name = name;
        Price = price;
        Category = category;
    }
}*/
/*class Student     //Task 2 - Generics tapşırığı
{
    public int Id { get; set; }
    public string Name { get; set; }    
    
}
public interface IRepository<T>
{
    void Add(T item);
    void Remove(T item);
    IEnumerable<T> GetAll();
}
public class InMemoryRepository<T> : IRepository<T>
{
    private readonly List<T> _items = new List<T>();

    public void Add(T item)
    {
        _items.Add(item);
    }

    public void Remove(T item)
    {
        _items.Remove(item);
    }

    public IEnumerable<T> GetAll()
    {
        return _items;
    }
}*/
