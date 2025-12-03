public class Animal
{
    public Animal(string name, int age, string gender, int energylevel, float price, int mealQuantity)
    {
        Name = name;
        Age = age;
        Gender = gender;
        EnergyLevel = energylevel;
        Price = price;
        MealQuantity = mealQuantity;
    }

    public string Name { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }
    public int EnergyLevel { get; set; }
    public float Price { get; set; }
    public int MealQuantity { get; set; }

    virtual public void Eat(int quantity)
    {
        MealQuantity += quantity;
        EnergyLevel += quantity * 10;
        Price += quantity * 2.5f;
    }
   virtual public void Sleep(int hours)
    {
        EnergyLevel += hours * 5;
    }
   virtual public void Play(int duration)
    {
        EnergyLevel -= duration * 8;
    }

}
public class Dog : Animal
{
    public Dog(string Name, int Age, string Gender, int Energylevel, float Price, int MealQuantity) : base(Name, Age, Gender, Energylevel, Price, MealQuantity)
    {
    }
    public void Bark()
    {
        Console.WriteLine("Woof! Woof!");
    }
    public override void Sleep(int hours)
    {
        EnergyLevel += hours * 6;
    }
    public override void Play(int duration)
    {
        if (EnergyLevel == 0)
        {
            Sleep(1);
        }
        EnergyLevel -= duration * 5;
    }
    public override void Eat(int quantity)
    {
        MealQuantity += quantity;
        EnergyLevel += quantity * 12;
        Price += quantity * 3.0f;
    }
}

public class Cat : Animal
{
    public Cat(string name, int age, string gender, int energylevel, float price, int mealQuantity) : base(name, age, gender, energylevel, price, mealQuantity)
    {
    }
    public void burmyau()
    {
        Console.WriteLine("Meow Meow");

    }

    public override void Sleep(int hours)
    {
        EnergyLevel += hours * 7;
    }
    public override void Play(int duration)
    {
        if (EnergyLevel == 0)
        {
            Sleep(1);
        }
        EnergyLevel -= duration * 6;

    }
    public override void Eat(int quantity)
    {
        MealQuantity += quantity;
        EnergyLevel += quantity * 11;
        Price += quantity * 2.8f;
    }

}
public class Bird : Animal
{
    public Bird(string name, int age, string gender, int energylevel, float price, int mealQuantity) : base(name, age, gender, energylevel, price, mealQuantity)
    {
    }
    public void Sing()
    {
        Console.WriteLine("Chic Chic Chic");
    }
    public override void Sleep(int hours) {
       EnergyLevel += hours * 4;
    }
    public override void Play(int duration)
    {
        
        if (EnergyLevel == 0)
        {
            Sleep(1);
        }
        EnergyLevel -= duration * 7;
    }
    public override void Eat(int quantity)
    {
        MealQuantity += quantity;
        EnergyLevel += quantity * 9;
        Price += quantity * 2.0f;
    }
}
public class Fish : Animal
{
    public Fish(string name, int age, string gender, int energylevel, float price, int mealQuantity) : base(name, age, gender, energylevel, price, mealQuantity)
    {
    }
    public void Blub()
    {
        Console.WriteLine("Blub Blub");
    }
    public override void Sleep(int hours)
    {
        EnergyLevel += hours * 3;
    }
    public override void Play(int duration)
    {
        if (EnergyLevel == 0)
        {
            Sleep(2);
        }
        EnergyLevel -= duration * 4;

    }
    public override void Eat(int quantity)
    {
        MealQuantity += quantity;
        EnergyLevel += quantity * 8;
        Price += quantity * 1.5f;
    }
}
public class PetShop
{
    Animal animal;
    List<Dog> dogs = new List<Dog>();
    List<Cat> cats = new List<Cat>();
    List<Bird> birds = new List<Bird>();
    List<Fish> fishes = new List<Fish>();

    public void AddDog(Dog dog)
    {
        dogs.Add(dog);
    }
    public void AddCat(Cat cat)
    {
        cats.Add(cat);
    }
    public void AddBird(Bird bird)
    {
        birds.Add(bird);
    }
    public void AddFish(Fish fish)
    {
        fishes.Add(fish);
    }
    public void RemoveByName(string name)
    {
        dogs.RemoveAll(d => d.Name == name);
        cats.RemoveAll(c => c.Name == name);
        birds.RemoveAll(b => b.Name == name);
        fishes.RemoveAll(f => f.Name == name);
    }
    public void ViewAllAnimals()
    {
        Console.WriteLine("Dogs:");
        foreach (var dog in dogs)
        {
            Console.WriteLine($"Name: {dog.Name}, Age: {dog.Age}, Gender: {dog.Gender}, EnergyLevel: {dog.EnergyLevel}, Price: {dog.Price}, MealQuantity: {dog.MealQuantity}");
        }
        foreach (var cat in cats)
        {
            Console.WriteLine($"Name: {cat.Name} Age: {cat.Age}, Gender: {cat.Gender}, EnergyLevel: {cat.EnergyLevel}, Price: {cat.Price}, MealQuantity: {cat.MealQuantity}");

        }
        foreach (var bird in birds)
        {
            Console.WriteLine($"Name: {bird.Name} Age: {bird.Age}, Gender: {bird.Gender}, EnergyLevel: {bird.EnergyLevel}, Price: {bird.Price}, MealQuantity: {bird.MealQuantity}");

        }
        foreach (var fish in fishes)
        {
            Console.WriteLine($"Name: {fish.Name} Age: {fish.Age}, Gender : {fish.Gender}, EnergyLevel: {fish.EnergyLevel}, Price: {fish.Price}, MealQuantity: {fish.MealQuantity}");
        }
    }
    public void SearchByName(string name)
    {
        foreach (var dog in dogs)
        {
            if (dog.Name == name)
            {
                Console.WriteLine($"Found Dog - Name: {dog.Name}, Age: {dog.Age}, Gender: {dog.Gender}, EnergyLevel: {dog.EnergyLevel}, Price: {dog.Price}, MealQuantity: {dog.MealQuantity}");
            }
            else
            {
                Console.WriteLine("Dog not found.");
            }

        }
        foreach (var cat in cats)
        {
            if (cat.Name == name)
            {

                Console.WriteLine($"Found Cat - Name: {cat.Name}, Age: {cat.Age} , Gender: {cat.Gender}, EnergyLevel: {cat.EnergyLevel}, Price: {cat.Price}, MealQuantity: {cat.MealQuantity}");
            }
            else
            {
                Console.WriteLine("Cat not found.");
            }
        }
        foreach (var bird in birds)
        {
            if (bird.Name == name)
            {
                Console.WriteLine($"Found Bird - Name: {bird.Name}, Age: {bird.Age} , Gender: {bird.Gender}, EnergyLevel: {bird.EnergyLevel}, Price: {bird.Price}, MealQuantity: {bird.MealQuantity}");
            }
            else
            {
                Console.WriteLine("Bird not found.");
            }
        }
        foreach (var fish in fishes)
        {
            if (fish.Name == name)
            {
                Console.WriteLine($"Found Fish - Name: {fish.Name}, Age: {fish.Age} , Gender : {fish.Gender} , EnergyLevel: {fish.EnergyLevel}, Price: {fish.Price}, MealQuantity: {fish.MealQuantity}");
            }
            else
            {
                Console.WriteLine("Fish not found.");
            }
        }
    }
}
class Program
{
    static void Main(string[] args)
    {
        PetShop petShop = new PetShop();
        Dog buddy = new Dog("Buddy", 3, "Male", 80, 300.0f, 5);
        petShop.AddDog(buddy);    
        buddy.Play(5);
        buddy.Eat(2);
        buddy.Bark();
        Console.WriteLine($"Buddy enerji: {buddy.EnergyLevel}, Yemək miqdarı: {buddy.MealQuantity}, Qiymət: {buddy.Price}");
        petShop.ViewAllAnimals();
        Dog max = new Dog("Max", 2, "Male", 70, 250.0f, 4);
        petShop.AddDog(max);
        max.Sleep(3);
        max.Play(2);
        petShop.ViewAllAnimals();

        Console.ReadLine();
    }
}


