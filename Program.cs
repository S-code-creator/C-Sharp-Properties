class Person
{
    public string name;
    private int age;
    
    public string Name
    {
        set { name = value; }
        get{ return name; }
    }

    public int Age
    {
        set { if (value >= 18)
            {
                age = value;
        } }
        get { return age; }

    }
}

public class MyClass
{
    public static void Main(String[] args)
    {
        Person p1 = new Person();

        p1.Name = "Rahim";
        p1.Age = 24;

        Console.WriteLine($"Name = {p1.Name}, Age = {p1.Age}");
    }
}