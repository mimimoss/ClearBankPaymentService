using ClearBank.DeveloperTest.Services;
using ClearBank.DeveloperTest.Types;
using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Validators;
using Moq;
using Xunit;

namespace ClearBank.DeveloperTest.Tests
{
    public class PaymentServiceTests
    {
        // Account does not exist
        [Fact]
        public void MakePayment_ShouldFail_WhenAccountDoesNotExist()
        {
            // Arrange
            var mockDataStore = new Mock<IAccountDataStore>();
            mockDataStore.Setup(ds => ds.GetAccount("12345")).Returns((Account)null);

            var validatorFactory = new PaymentValidatorFactory();

            var service = new PaymentService(mockDataStore.Object, validatorFactory);

            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "12345",
                Amount = 100,
                PaymentScheme = PaymentScheme.Bacs
            };

            // Act
            var result = service.MakePayment(request);

            // Assert
            Assert.False(result.Success);
        }

        // Payment scheme not allowed
        [Fact]
        public void MakePayment_ShouldFail_WhenSchemeNotAllowed()
        {
            // Arrange
            var mockDataStore = new Mock<IAccountDataStore>();
            var account = new Account
            {
                AccountNumber = "12345",
                Balance = 500,
                AllowedPaymentSchemes = AllowedPaymentSchemes.Bacs
            };
            mockDataStore.Setup(ds => ds.GetAccount("12345")).Returns(account);

            var validatorFactory = new PaymentValidatorFactory();

            var service = new PaymentService(mockDataStore.Object, validatorFactory);

            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "12345",
                Amount = 100,
                PaymentScheme = PaymentScheme.FasterPayments
            };

            // Act
            var result = service.MakePayment(request);

            // Assert
            Assert.False(result.Success);
            Assert.Equal(500, account.Balance);
            mockDataStore.Verify(ds => ds.UpdateAccount(It.IsAny<Account>()), Times.Never);
        }

        // FasterPayments - insufficient funds
        [Fact]
        public void MakePayment_FasterPayments_ShouldFail_WhenInsufficientFunds()
        {
            // Arrange
            var mockDataStore = new Mock<IAccountDataStore>();
            var account = new Account
            {
                AccountNumber = "12345",
                Balance = 50,
                AllowedPaymentSchemes = AllowedPaymentSchemes.FasterPayments
            };
            mockDataStore.Setup(ds => ds.GetAccount("12345")).Returns(account);

            var validatorFactory = new PaymentValidatorFactory();

            var service = new PaymentService(mockDataStore.Object, validatorFactory);

            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "12345",
                Amount = 100,
                PaymentScheme = PaymentScheme.FasterPayments
            };

            var result = service.MakePayment(request);

            Assert.False(result.Success);
            Assert.Equal(50, account.Balance);
            mockDataStore.Verify(ds => ds.UpdateAccount(It.IsAny<Account>()), Times.Never);
        }

        // Chaps - account not live
        [Fact]
        public void MakePayment_Chaps_ShouldFail_WhenAccountNotLive()
        {
            var mockDataStore = new Mock<IAccountDataStore>();
            var account = new Account
            {
                AccountNumber = "12345",
                Balance = 500,
                AllowedPaymentSchemes = AllowedPaymentSchemes.Chaps,
                Status = AccountStatus.Disabled
            };
            mockDataStore.Setup(ds => ds.GetAccount("12345")).Returns(account);

            var validatorFactory = new PaymentValidatorFactory();

            var service = new PaymentService(mockDataStore.Object, validatorFactory);

            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "12345",
                Amount = 100,
                PaymentScheme = PaymentScheme.Chaps
            };

            var result = service.MakePayment(request);

            Assert.False(result.Success);
            Assert.Equal(500, account.Balance);
            mockDataStore.Verify(ds => ds.UpdateAccount(It.IsAny<Account>()), Times.Never);
        }

        // Succesful payment
        [Fact]
        public void MakePayment_ShouldSucceed_WhenAllConditionsMet()
        {
            var mockDataStore = new Mock<IAccountDataStore>();
            var account = new Account
            {
                AccountNumber = "12345",
                Balance = 500,
                AllowedPaymentSchemes = AllowedPaymentSchemes.Bacs
            };
            mockDataStore.Setup(ds => ds.GetAccount("12345")).Returns(account);

            var validatorFactory = new PaymentValidatorFactory();

            var service = new PaymentService(mockDataStore.Object, validatorFactory);

            var request = new MakePaymentRequest
            {
                DebtorAccountNumber = "12345",
                Amount = 100,
                PaymentScheme = PaymentScheme.Bacs
            };

            var result = service.MakePayment(request);

            Assert.True(result.Success);
            Assert.Equal(400, account.Balance);
            mockDataStore.Verify(ds => ds.UpdateAccount(account), Times.Once);
        }
    }
}