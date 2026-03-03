using DemoBank.Core.Services;

namespace DemoBank.Core.Models
{
    public class BankAccount
    {
        private readonly IAlertService _alert;
        public decimal Balance { get; private set; }

        public BankAccount()
        {
            
        }

        public BankAccount(IAlertService alert)
        {
            _alert = alert;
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
            if(amount > 500 && _alert is not null)
            {
                _alert.NotifySuspiciousActivity($"Attention, montant élevé retiré : {amount}");
            }
        }
    }
}
