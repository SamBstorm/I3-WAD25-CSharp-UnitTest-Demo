namespace DemoBank.Core.Models
{
    public class BankAccount
    {
        public decimal Balance { get; private set; }

        public BankAccount()
        {
            
        }
    
        public void Deposit(decimal amount)
        {
            if(amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Le montant doit être supérieur à 0.");
            }
            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Le montant doit être supérieur à 0.");
            }
            if(amount > Balance)
            {
                throw new InvalidOperationException("Solde insuffisant");
            }
            Balance -= amount;
        }
    }
}
