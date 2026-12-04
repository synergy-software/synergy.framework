using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Synergy.Contracts.Requirements;
using Xunit;

namespace Synergy.Contracts.Test.Docs
{
    /// <summary>
    /// Examples quoted in README.md - keep them in sync with Docs/README.tt.
    /// </summary>
    public class ReadmeExamples
    {
        // ---------------------------------------------------------------- Design by Contract

        public class Customer
        {
            public string FirstName { get; }
            public string LastName { get; }
            public string? Email { get; }
            public bool IsDeleted { get; set; }

            public Customer(string firstName, string lastName, string? email = null)
            {
                Fail.IfArgumentWhiteSpace(firstName);
                Fail.IfArgumentWhiteSpace(lastName);
                Fail.IfTooLong(lastName, 100);

                this.FirstName = firstName;
                this.LastName = lastName;
                this.Email = email;
            }
        }

        [Fact]
        public void PreconditionsAtTheBeginningOfTheMethod()
        {
            var exception = Assert.Throws<DesignByContractViolationException>(() => new Customer("John", " "));

            Assert.Equal("Argument 'lastName' is whitespace.", exception.Message);
        }

        public class Order
        {
            public Order(Customer customer, IReadOnlyCollection<string> lines)
            {
                this.Customer = customer.OrFail();
                this.Lines = lines.OrFailIfCollectionEmpty();
                this.Number = "ORD-" + customer.LastName.OrFailIfWhiteSpace().ToUpperInvariant();
            }

            public Customer Customer { get; }
            public IReadOnlyCollection<string> Lines { get; }
            public string Number { get; }
        }

        [Fact]
        public void FluentChecksReturnTheCheckedValue()
        {
            var exception = Assert.Throws<DesignByContractViolationException>(() => new Order(null!, new[] { "line" }));

            Assert.Equal("'customer' is null; and it shouldn't be;", exception.Message);
        }

        private static decimal Discount(decimal amount, decimal percent)
        {
            Fail.IfTrue(amount < 0, Violation.Of("Amount ({0}) cannot be negative", amount));
            Fail.IfFalse(percent is >= 0 and <= 100, Violation.Of("Percent ({0}) must be between 0 and 100", percent));

            return amount * percent / 100;
        }

        [Fact]
        public void BooleanChecksWithViolationMessage()
        {
            var exception = Assert.Throws<DesignByContractViolationException>(() => Discount(100, 120));

            Assert.Equal("Percent (120) must be between 0 and 100", exception.Message);
        }

        public enum PaymentMethod
        {
            Card,
            Transfer
        }

        private static string Describe(PaymentMethod method)
        {
            switch (method)
            {
                case PaymentMethod.Card:
                    return "card";
                case PaymentMethod.Transfer:
                    return "bank transfer";
                default:
                    throw Fail.BecauseEnumOutOfRange(method);
            }
        }

        [Fact]
        public void UnreachableCode()
        {
            Assert.Throws<DesignByContractViolationException>(() => Describe((PaymentMethod)7));
        }

        private static void Collections(IReadOnlyCollection<string> emails, IReadOnlyCollection<Guid> ids)
        {
            Fail.IfCollectionEmpty(emails);
            Fail.IfCollectionContainsNull(emails);
            Fail.IfCollectionContainsDuplicate(ids);
            Fail.IfCollectionContains(emails, email => !email.Contains('@'), Violation.Of("Every email must contain '@'"));
        }

        [Fact]
        public void CollectionChecks()
        {
            var exception = Assert.Throws<DesignByContractViolationException>(() => Collections(new[] { "john.example.com" }, new[] { Guid.NewGuid() }));

            Assert.Equal("Every email must contain '@'", exception.Message);
        }

        private static void OtherChecks(Guid orderId, DateTime deliveryDate, object payment, PaymentMethod method)
        {
            Fail.IfEmpty(orderId);
            Fail.IfNotDate(deliveryDate);
            Fail.IfNotEqual(PaymentMethod.Card, method);
            Fail.IfEnumNotDefined(method);

            var card = payment.CastOrFail<string>();
            Fail.IfWhitespace(card);
        }

        [Fact]
        public void GuidDateEqualityEnumAndCastChecks()
        {
            var exception = Assert.Throws<DesignByContractViolationException>(
                () => OtherChecks(Guid.NewGuid(), new DateTime(2026, 12, 3, 10, 30, 0), "4111", PaymentMethod.Card));

            Assert.Contains("deliveryDate", exception.Message);
        }

        // ---------------------------------------------------------------- Requirements as Code

        public static class AccountRules
        {
            public static readonly Business.Principle BalanceCannotBeNegative = Business
                .Rule("Account balance cannot be negative")
                .Details("A withdrawal is rejected when it would bring the balance below zero.");

            public static readonly Business.Principle WithdrawalCannotExceedLimit = Business
                .Rule("Withdrawal cannot exceed the limit")
                .Details("When a withdrawal limit is set, the withdrawn amount must be less than or equal to the limit.");
        }

        public static class DateTimeRules
        {
            public static readonly Technical.Principle DatesAreStoredInUtc = Technical
                .Rule("Dates are stored in UTC")
                .Details("ADR 021: every DateTime persisted in the database has DateTimeKind.Utc.");
        }

        public class Account
        {
            public decimal Balance { get; private set; }
            public decimal? WithdrawalLimit { get; set; }
            public DateTime LastWithdrawal { get; private set; }

            public void Withdraw(decimal amount, DateTime now)
            {
                AccountRules.WithdrawalCannotExceedLimit
                            .When(this.WithdrawalLimit != null)["Withdrawal limit is set"]
                            .Requires(amount <= this.WithdrawalLimit)["Amount must be <= Withdrawal limit"]
                            .Throws($"Amount ({amount}) exceeds the withdrawal limit ({this.WithdrawalLimit})");

                AccountRules.BalanceCannotBeNegative
                            .Requires(this.Balance - amount >= 0)["Balance after withdrawal must be >= 0"]
                            .Throws($"Amount ({amount}) exceeds the balance ({this.Balance})");

                DateTimeRules.DatesAreStoredInUtc
                             .Requires(now.Kind == DateTimeKind.Utc)["Date must be in UTC"]
                             .Throws($"Withdrawal date kind is {now.Kind}, expected Utc");

                this.Balance -= amount;
                this.LastWithdrawal = now;
            }

            public void Deposit(decimal amount)
                => this.Balance += amount;
        }

        [Fact]
        public void BusinessRuleViolation()
        {
            var account = new Account { WithdrawalLimit = 100 };
            account.Deposit(500);

            var exception = Assert.Throws<BusinessRuleViolationException>(() => account.Withdraw(150, DateTime.UtcNow));

            Assert.Equal("Amount (150) exceeds the withdrawal limit (100)", exception.Message);
            Assert.Equal("WHEN Withdrawal limit is set THEN Amount must be <= Withdrawal limit", exception.Requirement.ToString());
        }

        [Fact]
        public void TechnicalRuleViolation()
        {
            var account = new Account();
            account.Deposit(500);

            var exception = Assert.Throws<TechnicalRuleViolationException>(() => account.Withdraw(50, new DateTime(2026, 12, 3, 10, 0, 0, DateTimeKind.Local)));

            Assert.Equal("Withdrawal date kind is Local, expected Utc", exception.Message);
            Assert.Equal("Date must be in UTC", exception.Requirement.ToString());
        }

        private static int StatusCodeFor(Exception exception)
            => exception switch
            {
                BusinessRuleViolationException => 409, // expected user error - show the message to the user
                TechnicalRuleViolationException => 500, // programmer or configuration error - fail fast and log
                DesignByContractViolationException => 500,
                _ => 500
            };

        [Fact]
        public void HandleRuleKindsDifferently()
        {
            var account = new Account();

            var exception = Record.Exception(() => account.Withdraw(10, DateTime.UtcNow))!;

            Assert.Equal(409, StatusCodeFor(exception));
            Assert.IsAssignableFrom<RuleViolationException>(exception);
        }

        [Fact]
        public void MarkTheCodeThatSatisfiesTheRule()
        {
            var customers = new[] { new Customer("John", "Smith"), new Customer("Anna", "Nowak") { IsDeleted = true } };

            var active = customers.Where(customer => (!customer.IsDeleted).Satisfies(CustomerRules.DeletedCustomersAreHidden))
                                  .Select(customer => customer.LastName)
                                  .ToArray();

            Assert.Equal(new[] { "Smith" }, active);
        }

        public static class CustomerRules
        {
            public static readonly Business.Principle DeletedCustomersAreHidden = Business
                .Rule("Deleted customers are hidden")
                .Details("A deleted customer is kept for history but never listed.");
        }

        [Fact]
        public void FindAllRules()
        {
            var rules = new[] { typeof(AccountRules), typeof(DateTimeRules), typeof(CustomerRules) }
                        .SelectMany(catalog => catalog.GetFields(BindingFlags.Public | BindingFlags.Static))
                        .Where(field => typeof(IPrinciple).IsAssignableFrom(field.FieldType))
                        .Select(field => (IPrinciple)field.GetValue(null)!)
                        .Select(rule => rule.Title)
                        .ToArray();

            Assert.Equal(4, rules.Length);
        }
    }
}
