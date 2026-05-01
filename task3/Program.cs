static void Main()
{
Operation add = (a, b) => a + b;
Operation subtract = (a, b) => a - b;
Operation multiply = (a, b) => a * b;
Operation divide = (a, b) => b != 0 ? a / b : 0;

Console.WriteLine(add(1, 2));
Console.WriteLine(subtract(1, 5));
Console.WriteLine(multiply(1, 2));
Console.WriteLine(divide(5, 2));
}
