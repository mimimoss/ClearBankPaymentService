## Payment Service Refactor
### Overview
I refactored the PaymentService to improve testability, maintainability, and readability, while keeping the core flow intact: get account → validate → update.
### What I Changed and Why
#### Before refactoring, the code had several issues:
- One large method doing too much.
- Hardcoded configuration for the data store type.
- Repeated logic for creating and checking accounts.
- Switch statement for payment validation would grow with new payment types.
- Not easily testable without a real database.
#### To address these, I applied SOLID principles:
**S** (Single Responsibility): Validation logic was moved into separate classes (BacsValidator, FasterPaymentsValidator, ChapsValidator) so each class handles only one responsibility.

**O** (Open/Closed): Introduced a PaymentValidatorFactory to replace the switch statement, making it easy to add new payment schemes without modifying PaymentService.

**L** (Liskov Substitution): Validators implement the IPaymentValidator interface, so they can be used interchangeably.

**I** (Interface Segregation): PaymentService depends on the IAccountDataStore interface rather than a concrete database implementation, allowing flexibility and easy mocking in tests.

**D** (Dependency Inversion): PaymentService receives its dependencies (IAccountDataStore and PaymentValidatorFactory) through the constructor, so it relies on abstractions rather than concrete classes.
#### I also:
- Centralized data store creation through dependency injection instead of hardcoded configuration.
- Wrote unit tests for key scenarios: account does not exist, scheme not allowed, insufficient funds, account not live, and successful payment.
### Future Improvements
- Add more comprehensive unit tests (zero/negative amounts, unusual account states)
- Enhance Open/Closed logic excluding switch statement for when a new payment scheme is added
- Improve error handling and logging
