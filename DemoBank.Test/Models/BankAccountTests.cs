using DemoBank.Core.Models;

namespace DemoBank.Test.Models
{
    public class BankAccountTests
    {
        [Fact]
        public void Deposit_ValidAmount_IncreasesBalance()
        {
            //Arrange
            BankAccount account = new BankAccount();

            //Act
            account.Deposit(100);

            //Assert
            Assert.Equal(100, account.Balance);
        }

        [Fact]
        public void Deposit_NegativeAmount_ThrowsException()
        {
            //Arrange
            BankAccount account = new BankAccount();

            //Act
            Action act = () => account.Deposit(-50);

            //Assert
            Assert.Throws<ArgumentOutOfRangeException>(act);

        }

        [Theory]
        [InlineData(100,40,60)]
        [InlineData(100,100,0)]
        [InlineData(500,150,350)]
        public void Withdraw_ValidAmount_DecreasesBalance(
            decimal initial, decimal withdraw, decimal expected)
        {
            //Arrange
            BankAccount account = new BankAccount();
            account.Deposit(initial);

            //Act
            account.Withdraw(withdraw);

            //Assert
            Assert.Equal(expected, account.Balance);
        }
    }
}