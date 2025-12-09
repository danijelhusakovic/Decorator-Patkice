public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("NORMALNO PAČE");
        Duck pajo = new Duck(new RocketMovement(), new SpaceQuack());
        pajo.Talk();
        pajo.Move();

        Console.WriteLine("Smrtno pače");
        MortalDuck suicidalniPajo = new MortalDuck(pajo, new NormalDie());
        suicidalniPajo.Talk();
        suicidalniPajo.Move();
        suicidalniPajo.Die();
    }
}