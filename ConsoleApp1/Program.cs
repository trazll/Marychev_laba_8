using Base;
internal class Program
{
    static void Main(string[] args)
    {
        // Person person = new Person();
        // Console.WriteLine(person.Name);
        // person.Age = 37;
        // person.Print();
        // Product banana = new Product() { Name = "banana", Price = 20, Quantity = 10 };
        // Product apple = new Product() { Name = "apple", Price = 20, Quantity = -10 };
        // Console.WriteLine($"{banana.Name} x {banana.Quantity} = {banana.TotalPrice} руб.");
        // Console.WriteLine($"{apple.Name} x {apple.Quantity} = {apple.TotalPrice} руб.");
        // int number = 10;
        // int number2 = number;
        // number2 = 15;
        // Console.WriteLine(number);
        // Console.WriteLine(number2);
        // Student2 roman = new();
        // roman.name = "Роман";
        // Student2 kolyan = roman;
        // kolyan.name = "Николай";
        // Console.WriteLine(roman.name);
        // Console.WriteLine(kolyan.name);
        // Hero hero = new Hero("Ривен", 120);
        // Console.WriteLine($"Имя героя: {hero.Name}\nУровень героя: {hero.Level}\nМана: {hero.Mana}\nСтатус: {hero.Status}");

        // hero.TakeDamage(50);
        // hero.Heal(30);
        // hero.TakeDamage(200);
        // hero.Heal(50);
        Base.Person tom = new("Tom");
        tom.Print();
    }
}
    // class Student1
    // {
    //     public string name;
    // }
    // struct Student2
    // {
    //     public string name;
    namespace Base
    {
    class Person
    {
        string name;
        public Person(string name) => this.name = name;
        public void Print() => Console.WriteLine($"Имя: {name}");
    }
    }
