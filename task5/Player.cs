class Program
{
    static void Main()
    {
        Player player = new Player();
        player.Movement = () => Console.WriteLine("Player moved");
        player.Shooting = () => Console.WriteLine("Player shoots");
        player.Jumping = () => Console.WriteLine("Player jumped");
        player.Movement();
        player.Shooting();
        player.Jumping();

    }
}