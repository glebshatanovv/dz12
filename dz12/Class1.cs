using System;
using System.Collections.Generic;

enum AccountType
{
    Текущий,
    Сберегательный
}

class BankTransaction
{
    public decimal Amount { get; }
    public DateTime Date { get; }

    public BankTransaction(decimal amount)
    {
        Amount = amount;
        Date = DateTime.Now;
    }

    public override string ToString()
    {
        return $"{Date:G}: {Amount:F2} руб.";
    }
}

class BankAccount
{
    private static int lastNumber = 1000;
    private readonly int accountNumber;
    private decimal balance;
    private readonly AccountType type;
    private string accountHolder;

    private readonly List<BankTransaction> transactions =
        new List<BankTransaction>();

    // Индексатор для доступа к операции по её позиции
    public BankTransaction this[int index]
    {
        get { return transactions[index]; }
    }

    public int AccountNumber
    {
        get { return accountNumber; }
    }

    public AccountType Type
    {
        get { return type; }
    }

    public string AccountHolder
    {
        get { return accountHolder; }
        set { accountHolder = value; }
    }

    public decimal Balance
    {
        get { return balance; }
    }

    public BankAccount(string holder, AccountType accountType)
    {
        lastNumber++;
        accountNumber = lastNumber;
        accountHolder = holder;
        type = accountType;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Сумма должна быть больше нуля.");
            return;
        }

        balance += amount;
        transactions.Add(new BankTransaction(amount));
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > balance)
        {
            Console.WriteLine("Некорректная сумма или недостаточно средств.");
            return false;
        }

        balance -= amount;
        transactions.Add(new BankTransaction(-amount));
        return true;
    }
}

class Program
{
    static void Main()
    {
        BankAccount account =
            new BankAccount("Иван Иванов", AccountType.Текущий);

        account.Deposit(5000);
        account.Withdraw(1200);

        Console.WriteLine("Первая операция: " + account[0]);
        Console.WriteLine("Вторая операция: " + account[1]);
    }
}