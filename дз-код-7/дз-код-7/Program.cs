Car car = new Car() { Model = "машина" };
car.Accelerate(120);
car.ShowInfo();
car.Move();

Bicycle m1 = new Bicycle() { Model = "велосипед" };
m1.Pedal();
m1.ShowInfo();
m1.Move();

Marrior b1 = new Marrior() { Name = "Артур" };
b1.Attack();

Mage b2 = new Mage() { Name = "Бакильдн"};
b2.Attack();

Archer b3 = new Archer() { Name = "Тенген"};
b3.Attack();

#region транспорт
class Transport
{
    public string Model { get; set; }
    public int Speed = 0;
   
    public void ShowInfo()
    {
        Console.WriteLine($"model: {Model} speed max: {Speed} км/ч.");
    }
    public virtual void Move()
    {
        Console.WriteLine("транспорт движеться");
    }
}
class Car : Transport
{
    public void Accelerate(int value)
    {
        if (value < 0)
        {
            Console.WriteLine("скорость не может быть меньше нуля");
            value = 0;
            Speed += value;
        }
        else if (value > 200)
        {
            Console.WriteLine("слишклм большая скорость!");
            value = 200;
            Speed += value;
        }
        else
        {
            Speed += value;
        }

    }
    public override void Move()
    {
        Console.WriteLine("машина едет по дороге");
    }
}
class Bicycle : Transport
{
    public void Pedal()
    {
        Speed += 5;
    }
    public override void Move()
    {
        Console.WriteLine("велосипед крутит педали");
    }
}
#endregion
#region войны маги и лучники
public abstract class Character
{
    public string Name { get; set; }
    public abstract void Attack();
}
class Marrior : Character
{
    public override void Attack()
    {
        Console.WriteLine($"{Name} воин атакует мечом");
    }
}
class Mage : Character
{
    public override void Attack()
    {
        Console.WriteLine($"{Name} маг атакует огненым шаром");
    }
}
class Archer : Character
{
    public override void Attack()
    {
        Console.WriteLine($"{Name} лучник стреляет из лука");
    }
}
#endregion