class Player
{
    public Action Movement;
    public Action Shooting;
    public Action Jumping;
}

delegate string Reverses(string input);

static void Main()
{
Reverses reverses = (s) => new string(s.Reverse().ToArray());
Console.WriteLine(reverses("Hello"));
}

delegate string Transform(string input);
