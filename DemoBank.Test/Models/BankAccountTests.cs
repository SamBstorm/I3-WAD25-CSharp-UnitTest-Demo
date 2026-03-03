using DemoBank.Core.Models;
using DemoBank.Core.Services;
using NSubstitute;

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

        [Fact]
        public void Withdraw_MoreThan500_SendsAlert()
        {
            //Arrange
            IAlertService mockAlert = Substitute.For<IAlertService>();
            BankAccount account = new BankAccount(mockAlert);
            account.Deposit(1000);

            //Act
            account.Withdraw(600);

            //Assert
            Assert.Equal(400, account.Balance);
            mockAlert.Received(1).NotifySuspiciousActivity(Arg.Is<string>(message => message.Contains("600")));
        }
    }
}