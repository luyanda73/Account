using System;

// Base Class
class Account
{
    protected int accountNumber;
    protected double balance;

    // Constructor
    public Account(int accountNumber, double balance)
    {
        this.accountNumber = accountNumber;
        this.balance = balance;
    }

    // Deposit Method
    public void Deposit(double amount)
    {
        balance += amount;
        Console.WriteLine("Deposited: " + amount);
    }

    // Withdraw Method (Virtual for overriding)
    public virtual void Withdraw(double amount)
    {
        if (amount <= balance)
        {
            balance -= amount;
            Console.WriteLine("Withdrawn: " + amount);
        }
        else
        {
            Console.WriteLine("Insufficient balance");
        }
    }

    public void Display()
    {
        Console.WriteLine("Account No: " + accountNumber);
        Console.WriteLine("Balance: " + balance);
    }
}

// Derived Class: SavingsAccount
class SavingsAccount : Account
{
    private double interestRate;

    public SavingsAccount(int accountNumber, double balance, double interestRate)
        : base(accountNumber, balance)
    {
        this.interestRate = interestRate;
    }

    public void AddInterest()
    {
        double interest = balance * interestRate / 100;
        balance += interest;
        Console.WriteLine("Interest added: " + interest);
    }

    // Override Withdraw
    public override void Withdraw(double amount)
    {
        if (amount <= balance)
        {
            base.Withdraw(amount);
        }
        else
        {
            Console.WriteLine("Cannot withdraw: insufficient funds in Savings Account");
        }
    }
}

// Derived Class: CurrentAccount
class CurrentAccount : Account
{
    private double overdraftLimit;

    public CurrentAccount(int accountNumber, double balance, double overdraftLimit)
        : base(accountNumber, balance)
    {
        this.overdraftLimit = overdraftLimit;
    }

    // Override Withdraw (allows overdraft)
    public override void Withdraw(double amount)
    {
        if (amount <= (balance + overdraftLimit))
        {
            balance -= amount;
            Console.WriteLine("Withdrawn with overdraft: " + amount);
        }
        else
        {
            Console.WriteLine("Overdraft limit exceeded");
        }
    }
}

// Main Program
class Program
{
    static void Main(string[] args)
    {
        SavingsAccount sa = new SavingsAccount(101, 1000, 5);
        sa.Deposit(500);
        sa.Withdraw(300);
        sa.AddInterest();
        sa.Display();

        Console.WriteLine();

        CurrentAccount ca = new CurrentAccount(102, 1000, 2000);
        ca.Deposit(500);
        ca.Withdraw(2500);
        ca.Display();

        Console.ReadLine(); // keeps console open
    }
}