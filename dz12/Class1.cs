using System;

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
    private string accountHolder = "";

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
        if (amount > 0)
            balance += amount;
    }

    public override string ToString()
    {
        return $"Счёт №{AccountNumber}, владелец: {AccountHolder}, " +
               $"тип: {Type}, баланс: {Balance:F2} руб.";
    }
}

class Program
{
    static void Main()
    {
        BankAccount account =
            new BankAccount("Иван Иванов", AccountType.Текущий);

        account.Deposit(5000);

        BankTransaction transaction = new BankTransaction(5000);

        Console.WriteLine(account);
        Console.WriteLine("Операция: " + transaction);
    }
}