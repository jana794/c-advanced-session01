using System;
using System.Collections.Generic;
using System.Threading;

namespace GenericsAssignment
{
    public class Container<T>
    {
        private List<T> _items = new List<T>();

        public void Add(T item)
        {
            _items.Add(item);
        }

        public T Get(int index)
        {
            return _items[index];
        }

        public int Count
        {
            get { return _items.Count; }
        }
    }

    public class Pair<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }

        public void Show()
        {
            Console.WriteLine($"{Key} - {Value}");
        }
    }

    public static class MethodsHelper
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }

        public static T FindMax<T>(T[] items) where T : IComparable<T>
        {
            T max = items[0];
            for (int i = 1; i < items.Length; i++)
            {
                if (items[i].CompareTo(max) > 0)
                {
                    max = items[i];
                }
            }
            return max;
        }

        public static T GetDefault<T>()
        {
            return default(T);
        }
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Product()
        {
            Id = 0;
            Name = "Unknown";
        }
    }

    public interface IRepository<T>
    {
        void Add(T item);
        T Get(int id);
        List<T> GetAll();
    }

    public class ProductRepository : IRepository<Product>
    {
        private List<Product> _products = new List<Product>();

        public void Add(Product item)
        {
            _products.Add(item);
        }

        public Product Get(int id)
        {
            return _products.Find(p => p.Id == id);
        }

        public List<Product> GetAll()
        {
            return _products;
        }
    }

    public class StructBox<T> where T : struct
    {
        public T Value { get; set; }

        public StructBox(T value)
        {
            Value = value;
        }
    }

    public class ClassBox<T> where T : class
    {
        public T Item { get; set; }

        public ClassBox(T item)
        {
            Item = item;
        }
    }

    public class Factory<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }

    public interface IPrintable
    {
        void Print();
    }

    public class Document : IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Document printed");
        }
    }

    public class Report : IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Report printed");
        }
    }

    public class Printer<T> where T : IPrintable
    {
        public void PrintItem(T item)
        {
            item.Print();
        }
    }

    public class Person
    {
        public string Name { get; set; }
    }

    public class Student : Person
    {
        public int Grade { get; set; }
    }

    public class PersonService<T> where T : Person
    {
        public void ShowName(T person)
        {
            Console.WriteLine($"Name: {person.Name}");
        }
    }

    public interface IAuditable
    {
        void Audit();
    }

    public class BaseEntity
    {
        public int Id { get; set; }
    }

    public class Order : BaseEntity, IAuditable
    {
        public void Audit()
        {
            Console.WriteLine("Order audited");
        }

        public Order() { }
    }

    public class EntityRepository<T> where T : BaseEntity, IAuditable, new()
    {
        public T Create()
        {
            T entity = new T();
            entity.Audit();
            return entity;
        }
    }

    public class SafeList<T>
    {
        private List<T> _items = new List<T>();

        public void Add(T item)
        {
            _items.Add(item);
        }

        public T Get(int index)
        {
            if (index < 0 || index >= _items.Count)
            {
                return default(T);
            }
            return _items[index];
        }
    }

    public class Animal
    {
        public string Name { get; set; }
    }

    public class Dog : Animal { }

    public interface IProducer<out T>
    {
        T Get();
    }

    public class DogProducer : IProducer<Dog>
    {
        public Dog Get()
        {
            return new Dog { Name = "Buddy" };
        }
    }

    public interface IProcessor<in T>
    {
        void Process(T item);
    }

    public class AnimalProcessor : IProcessor<Animal>
    {
        public void Process(Animal item)
        {
            Console.WriteLine($"Processing animal: {item.Name}");
        }
    }

    public class Counter<T>
    {
        public static int Count = 0;

        public Counter()
        {
            Count++;
        }
    }

    public class BaseList<T>
    {
        protected List<T> Items = new List<T>();

        public void Add(T item)
        {
            Items.Add(item);
        }

        public void ShowAll()
        {
            foreach (T item in Items)
            {
                Console.WriteLine(item);
            }
        }
    }

    public class IntList : BaseList<int> { }

    public class MyList<T> : BaseList<T> { }

    public class CacheItem<TValue>
    {
        public TValue Value { get; set; }
        public DateTime ExpiresAt { get; set; }
    }

    public class Cache<TKey, TValue>
    {
        private Dictionary<TKey, CacheItem<TValue>> _data = new Dictionary<TKey, CacheItem<TValue>>();

        public void Add(TKey key, TValue value, TimeSpan expiration)
        {
            CacheItem<TValue> item = new CacheItem<TValue>();
            item.Value = value;
            item.ExpiresAt = DateTime.Now.Add(expiration);
            _data[key] = item;
        }

        public TValue Get(TKey key)
        {
            if (Contains(key))
            {
                return _data[key].Value;
            }
            return default(TValue);
        }

        public bool Remove(TKey key)
        {
            return _data.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (!_data.ContainsKey(key))
            {
                return false;
            }

            if (_data[key].ExpiresAt < DateTime.Now)
            {
                _data.Remove(key);
                return false;
            }

            return true;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Q2();
            Q3();
            Q4();
            Q5();
            Q6();
            Q7();
            Q8();
            Q9();
            Q10();
            Q11();
            Q12();
            Q13();
            Q14();
            Q15();
            Q16();
            Q18();
            Q19();
            Q20();
        }

        static void Title(string text)
        {
            Console.WriteLine();
            Console.WriteLine("===== " + text + " =====");
        }

        static void Q2()
        {
            Title("Q2 Container<T>");
            Container<int> numbers = new Container<int>();
            numbers.Add(10);
            numbers.Add(20);
            Console.WriteLine(numbers.Get(0));
            Console.WriteLine(numbers.Get(1));

            Container<string> names = new Container<string>();
            names.Add("Sara");
            Console.WriteLine(names.Get(0));
        }

        static void Q3()
        {
            Title("Q3 Pair<TKey, TValue>");
            Pair<int, string> p1 = new Pair<int, string>(1, "One");
            Pair<string, double> p2 = new Pair<string, double>("Pi", 3.14);
            p1.Show();
            p2.Show();
        }

        static void Q4()
        {
            Title("Q4 Swap<T>");
            int a = 5, b = 10;
            Console.WriteLine($"Before: a = {a}, b = {b}");
            MethodsHelper.Swap(ref a, ref b);
            Console.WriteLine($"After: a = {a}, b = {b}");

            string s1 = "Hello", s2 = "World";
            Console.WriteLine($"Before: s1 = {s1}, s2 = {s2}");
            MethodsHelper.Swap(ref s1, ref s2);
            Console.WriteLine($"After: s1 = {s1}, s2 = {s2}");
        }

        static void Q5()
        {
            Title("Q5 FindMax<T>");
            int[] numbers = { 4, 18, 7, 12 };
            double[] doubles = { 2.5, 7.3, 1.1 };
            string[] words = { "apple", "banana", "cherry" };

            Console.WriteLine(MethodsHelper.FindMax(numbers));
            Console.WriteLine(MethodsHelper.FindMax(doubles));
            Console.WriteLine(MethodsHelper.FindMax(words));
        }

        static void Q6()
        {
            Title("Q6 IRepository<T>");
            IRepository<Product> repo = new ProductRepository();
            repo.Add(new Product { Id = 1, Name = "Laptop" });
            repo.Add(new Product { Id = 2, Name = "Phone" });

            Product p = repo.Get(1);
            Console.WriteLine($"{p.Id} - {p.Name}");

            foreach (Product item in repo.GetAll())
            {
                Console.WriteLine($"{item.Id} - {item.Name}");
            }
        }

        static void Q7()
        {
            Title("Q7 struct constraint");
            StructBox<int> b1 = new StructBox<int>(10);
            StructBox<double> b2 = new StructBox<double>(5.5);
            StructBox<DateTime> b3 = new StructBox<DateTime>(DateTime.Now);
            Console.WriteLine(b1.Value);
            Console.WriteLine(b2.Value);
            Console.WriteLine(b3.Value);
        }

        static void Q8()
        {
            Title("Q8 class constraint");
            ClassBox<string> b1 = new ClassBox<string>("Hello");
            ClassBox<Person> b2 = new ClassBox<Person>(new Person { Name = "Ali" });
            Console.WriteLine(b1.Item);
            Console.WriteLine(b2.Item.Name);
        }

        static void Q9()
        {
            Title("Q9 new() constraint");
            Factory<Product> factory = new Factory<Product>();
            Product p = factory.Create();
            Console.WriteLine($"{p.Id} - {p.Name}");
        }

        static void Q10()
        {
            Title("Q10 interface constraint");
            Printer<Document> p1 = new Printer<Document>();
            p1.PrintItem(new Document());

            Printer<Report> p2 = new Printer<Report>();
            p2.PrintItem(new Report());
        }

        static void Q11()
        {
            Title("Q11 base class constraint");
            PersonService<Person> s1 = new PersonService<Person>();
            s1.ShowName(new Person { Name = "Mona" });

            PersonService<Student> s2 = new PersonService<Student>();
            s2.ShowName(new Student { Name = "Omar", Grade = 90 });
        }

        static void Q12()
        {
            Title("Q12 multiple constraints");
            EntityRepository<Order> repo = new EntityRepository<Order>();
            Order order = repo.Create();
            Console.WriteLine($"Order Id: {order.Id}");
        }

        static void Q13()
        {
            Title("Q13 default keyword");
            Console.WriteLine(MethodsHelper.GetDefault<int>());
            Console.WriteLine(MethodsHelper.GetDefault<bool>());
            Console.WriteLine(MethodsHelper.GetDefault<string>() == null);
        }

        static void Q14()
        {
            Title("Q14 SafeList<T>");
            SafeList<int> list = new SafeList<int>();
            list.Add(5);
            list.Add(8);
            Console.WriteLine(list.Get(0));
            Console.WriteLine(list.Get(1));
            Console.WriteLine(list.Get(10));

            SafeList<string> names = new SafeList<string>();
            names.Add("Ahmed");
            Console.WriteLine(names.Get(0));
            Console.WriteLine(names.Get(5) == null);
        }

        static void Q15()
        {
            Title("Q15 covariance (out)");
            IProducer<Dog> dogProducer = new DogProducer();
            IProducer<Animal> animalProducer = dogProducer;
            Animal a = animalProducer.Get();
            Console.WriteLine(a.Name);
        }

        static void Q16()
        {
            Title("Q16 contravariance (in)");
            IProcessor<Animal> animalProcessor = new AnimalProcessor();
            IProcessor<Dog> dogProcessor = animalProcessor;
            dogProcessor.Process(new Dog { Name = "Buddy" });
        }

        static void Q18()
        {
            Title("Q18 static members");
            Counter<int> c1 = new Counter<int>();
            Counter<int> c2 = new Counter<int>();
            Counter<string> c3 = new Counter<string>();
            Console.WriteLine($"Counter<int>.Count = {Counter<int>.Count}");
            Console.WriteLine($"Counter<string>.Count = {Counter<string>.Count}");
        }

        static void Q19()
        {
            Title("Q19 inherit from generic class");
            IntList intList = new IntList();
            intList.Add(1);
            intList.Add(2);
            intList.ShowAll();

            MyList<string> stringList = new MyList<string>();
            stringList.Add("A");
            stringList.Add("B");
            stringList.ShowAll();
        }

        static void Q20()
        {
            Title("Q20 Cache<TKey, TValue>");
            Cache<string, int> cache = new Cache<string, int>();
            cache.Add("age", 25, TimeSpan.FromSeconds(2));
            cache.Add("score", 90, TimeSpan.FromSeconds(10));

            Console.WriteLine(cache.Contains("age"));
            Console.WriteLine(cache.Get("age"));
            Console.WriteLine(cache.Get("score"));

            Console.WriteLine("Waiting 3 seconds...");
            Thread.Sleep(3000);

            Console.WriteLine(cache.Contains("age"));
            Console.WriteLine(cache.Get("age"));
            Console.WriteLine(cache.Contains("score"));

            cache.Remove("score");
            Console.WriteLine(cache.Contains("score"));
        }
    }
}
