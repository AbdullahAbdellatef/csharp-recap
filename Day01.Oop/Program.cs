using Day01.Oop;
using System.Runtime.CompilerServices;
//using static Day01.Oop.Client;

public class Program
{
    public static void Main(string[] args)
    {
        Client client1 = new Client("Sara Mansour", "sara.mansour@example.com");
        Client client2 = new Client("Sara Mansour", "sara.mansour@example.com");

        TryRun(() => client1.Deposit(0));
        Console.WriteLine(client1.AccountBalance);

        TryRun(() => client1.Deposit(-199));
        Console.WriteLine(client1.AccountBalance);

        TryRun(() => client1.Deposit(50000));
        Console.WriteLine(client1.AccountBalance);

        TryRun(() => client1.Withdraw(-2));
        Console.WriteLine(client1.AccountBalance);

        TryRun(() => client1.Withdraw(19041.87m));
        Console.WriteLine(client1.AccountBalance);
        Console.WriteLine(client1.FullName);
        TryRun(() => client1.Withdraw(33000));
        Console.WriteLine(client1.AccountBalance);

        
        Console.WriteLine();

        TryRun(() => new Client("hassan", "   "));

        TryRun(() => new Client("    ", "test@example.com"));

        TryRun(() => new Client("    ","   " ));


        var a = new ClientSummary("Medo", "Medo@yahoo.com");
        var b = new ClientSummary("Medo", "Medo@yahoo.com");

        Console.WriteLine(a == b);
        Console.WriteLine(a);
        Console.WriteLine(client1 == client2);
        Console.WriteLine(client1);
    }

    public static void TryRun(Action operation)
    {
        try
        {
            operation();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}