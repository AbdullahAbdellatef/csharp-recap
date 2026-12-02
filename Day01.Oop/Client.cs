namespace Day01.Oop
{
    public class Client
    {
        public string FullName { get; }
        public string Email { get; }
        public decimal AccountBalance { get; private set; }
        
        public Client(string fullName, string email)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            FullName = fullName;
            Email = email;
        }
        


        public void Deposit(decimal amount) 
        {

            if (amount <= 0)
            {
                throw new ArgumentException("Amount of deposit must be positive");
            }
            else
            {
                AccountBalance += amount;
            }
        }
        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must of withdraw be positive");
            }
            else if (amount > AccountBalance)
            {
                throw new InvalidOperationException("Insufficient funds, cannot withdraw more than available balance.");
            }
            else
            {
                AccountBalance -= amount;
            }
        }
    }
}
