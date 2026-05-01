delegate string Transform(string input);

static void Main()
{
Transform transform = (s) => s.ToUpper();

Console.WriteLine(transform("hello"));
}

delegate double Operation(double a, double b);