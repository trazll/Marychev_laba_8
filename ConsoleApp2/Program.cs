struct Person
{
    public string name; 
    public int age;
    public Person(string name = "Tom", int age = 1) 
    {
        this.name = name; 
        this.age = age;
    }
    public void Print() => Console.WriteLine($"Имя: {name} Возраст: {age}");
    
    private static void Main(string[] args)
    {
        Person ahri = new();
        Person brand = new("Brand");
        Person darius = new("Darius", 25);
        ahri.Print();
        brand.Print();
        darius.Print();
    }
}