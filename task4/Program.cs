 class Bank
{
public delegate void TransactionHandler(double amount);
public event TransactionHandler OnDeposit;
public event TransactionHandler OnWithDraw;
public double Balance { get; private set; }

public void Deposit(double amount)
{
Balance += amount;
OnDeposit.Invoke(amount);
}

public void Withdraw(double amount)
{
if (amount <= Balance)
{
Balance -= amount;
OnWithDraw.Invoke(amount);
}
}
}

 class Program
{
static void Main()
{
Bank bank = new Bank();

bank.OnDeposit += amount => Console.WriteLine($"Deposit Successfull {amount}");
bank.OnWithDraw += amount => Console.WriteLine($"Withdraw Successfull {amount}");

bank.Deposit(5000);
bank.Withdraw(1000);

Console.WriteLine(bank.Balance);
}
}