using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Types;
using ClearBank.DeveloperTest.Validators;
using System.Configuration;

namespace ClearBank.DeveloperTest.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IAccountDataStore _dataStore;
        private readonly PaymentValidatorFactory _validatorFactory;

        // Constructor for dependency injection
        public PaymentService(IAccountDataStore dataStore, PaymentValidatorFactory validatorFactory)
        {
            _dataStore = dataStore;
            _validatorFactory = validatorFactory;
        }

        public MakePaymentResult MakePayment(MakePaymentRequest request)
        {
            var account = _dataStore.GetAccount(request.DebtorAccountNumber);

            // Validate the account
            if (account == null)
            {
                return new MakePaymentResult { Success = false };
            }

            // Get correct payment scheme using factory
            var validator = _validatorFactory.CreateValidator(request.PaymentScheme);
            
            if (validator == null)
            {
                return new MakePaymentResult { Success = false };
            }

            bool success = validator.IsValid(account, request);

            // Deduct amount and update account if valid
            if (success)
            {
                account.Balance -= request.Amount;
                _dataStore.UpdateAccount(account);
            }

            return new MakePaymentResult { Success = success };
        }
    }
}
