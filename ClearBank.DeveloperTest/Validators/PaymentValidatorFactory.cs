using ClearBank.DeveloperTest.Types;

namespace ClearBank.DeveloperTest.Validators
{
    public class PaymentValidatorFactory
    {
        public IPaymentValidator CreateValidator(PaymentScheme scheme)
        {
            return scheme switch
            {
                PaymentScheme.Bacs => new BacsValidator(),
                PaymentScheme.FasterPayments => new FasterPaymentsValidator(),
                PaymentScheme.Chaps => new ChapsValidator(),
                _ => null
            };
        }
    }
}