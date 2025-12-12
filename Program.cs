Dog dog = new Dog();
Cat cat = new Cat();
Horse horse = new Horse();
Veterinar person = new Veterinar();
person.treatAnimal(dog);
Console.WriteLine(dog.name);
Console.WriteLine(dog.health);
dog.makeNoise();
class Animal
{
    public string food;
    public string location;
    public Animal()
    {
        food = "еда";
        location = "локация";
    }
    public virtual void makeNoise()
    {
        Console.WriteLine("издает звуки");
    }
    public virtual void eat()
    {
        Console.WriteLine("есть");
    }
    public virtual void sleep()
    {
        Console.WriteLine("спит");
    }
}
class Dog : Animal
{
    public string name = "Максим";
    public int age = 4;
    public string health = "болен";
    public Dog()
    {
        food = "вареное мясо";
        location = "вольер №1";
    }
    public override void makeNoise()
    {
        Console.WriteLine($"Максим храпит");
    }
    public override void eat()
    {
        Console.WriteLine($"Максим ест");
    }
    public override void sleep()
    {
        Console.WriteLine($"Максим спит");
    }
}
class Cat : Animal
{
    public string name = "Башмак";
    public int age = 2;
    public string health = "возможно глисты";
    public Cat()
    {
        food = "красная рыба";
        location = "вольер №2";
    }
    public override void makeNoise()
    {
        Console.WriteLine($"Башмак орет");
    }
    public override void eat()
    {
        Console.WriteLine($"Башмак ест");
    }
    public override void sleep()
    {
        Console.WriteLine($"Башмак спит");
    }
}
class Horse : Animal
{
    public string name = "Ишак";
    public int age = 5;
    public string health = "отличное";
    public Horse()
    {
        food = "сено и яблоки";
        location = "вольер №3";
    }
    public override void makeNoise()
    {
        Console.WriteLine($"Ишак пыхтит");
    }
    public override void eat()
    {
        Console.WriteLine($"Ишак ест");
    }
    public override void sleep()
    {
        Console.WriteLine($"Ишак спит");
    }
}
class Veterinar
{
    public void treatAnimal(Animal animal)
    {
        Console.WriteLine($"Животное питается: {animal.food}");
        Console.WriteLine($"Место проживания: {animal.location}");
    }
}