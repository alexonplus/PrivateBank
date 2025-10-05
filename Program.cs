namespace PrivateBank
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount();

            Console.WriteLine("How much money do you want to transfer?");

            double amount = Convert.ToDouble(Console.ReadLine());

            account.Balance += amount;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"You send : {account.Balance} USD ");
        }
    }
}
