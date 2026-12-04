using System;
using System.Linq;
using System.Reflection;
using Synergy.Contracts.Requirements;
using Xunit;

namespace Synergy.Contracts.Test.Requirements
{
    public class TechnicalTest
    {
        private static readonly Technical.Principle DatesAreStoredInUtc = Technical
            .Rule("Dates are stored in UTC")
            .Details("Every DateTime persisted in the database has DateTimeKind.Utc.");

        private static readonly Business.Principle BalanceIsNeverNegative = Business
            .Rule("Account balance cannot be less than 0");

        [Fact]
        public void Rule()
        {
            Assert.Equal("Dates are stored in UTC", DatesAreStoredInUtc.Title);
            Assert.Equal("Every DateTime persisted in the database has DateTimeKind.Utc.", DatesAreStoredInUtc.Description);
            Assert.Equal("Dates are stored in UTC", DatesAreStoredInUtc.ToString());
        }

        [Fact]
        public void RuleThrows()
        {
            var exception = Assert.Throws<NotImplementedException>(() =>
                Technical.Rule("Dates are stored in UTC")
                         .Throws(new NotImplementedException("NOT IMPLEMENTED")));

            Assert.Equal("NOT IMPLEMENTED", exception.Message);
        }

        [Fact]
        public void DetailsCannotBeWhiteSpace()
        {
            Assert.ThrowsAny<Exception>(() => Technical.Rule("Dates are stored in UTC").Details(" "));
        }

        [Theory]
        [InlineData(DateTimeKind.Local, true)]
        [InlineData(DateTimeKind.Utc, false)]
        public void RequiresThrowsTechnicalRuleViolation(DateTimeKind kind, bool expectedException)
        {
            var exception = Record.Exception(() =>
                DatesAreStoredInUtc
                    .Requires(kind == DateTimeKind.Utc)["Date must be in UTC"]
                    .Throws($"Date kind is {kind}, expected Utc"));

            if (expectedException == false)
            {
                Assert.Null(exception);
                return;
            }

            var violation = Assert.IsType<TechnicalRuleViolationException>(exception);
            Assert.Equal("Date kind is Local, expected Utc", violation.Message);
            Assert.Equal("Date must be in UTC", violation.Requirement.ToString());
            Assert.False(violation.Requirement.Met);
        }

        [Theory]
        [InlineData(true, DateTimeKind.Local, true)]
        [InlineData(true, DateTimeKind.Utc, false)]
        [InlineData(false, DateTimeKind.Local, false)]
        public void WhenAndRequires_Documented(bool persisted, DateTimeKind kind, bool expectedException)
        {
            var exception = Record.Exception(() =>
                Technical.When(persisted)["Date is persisted"]
                         .And(kind != DateTimeKind.Unspecified)["Date kind is specified"]
                         .Requires(kind == DateTimeKind.Utc)["Date must be in UTC"]
                         .Throws($"Date kind is {kind}, expected Utc"));

            if (expectedException == false)
            {
                Assert.Null(exception);
                return;
            }

            var violation = Assert.IsType<TechnicalRuleViolationException>(exception);
            Assert.Equal("WHEN Date is persisted AND Date kind is specified THEN Date must be in UTC", violation.Requirement.ToString());
        }

        [Fact]
        public void LazyRequirementIsNotEvaluatedWhenPreconditionIsNotMet()
        {
            var evaluated = false;

            Technical.When(false)
                     .Requires(() => evaluated = true)
                     .Throws("never thrown");

            Assert.False(evaluated);
        }

        [Fact]
        public void RequiresWithoutPreconditionThrowsTechnicalRuleViolation()
        {
            Assert.Throws<TechnicalRuleViolationException>(() => Technical.Requires(false).Throws("broken"));
        }

        [Fact]
        public void BothRuleKindsShareTheBaseViolationException()
        {
            var technical = Record.Exception(() => Technical.Requires(false)["technical"].Throws("technical rule broken"));
            var business = Record.Exception(() => Business.Requires(false)["business"].Throws("business rule broken"));

            var technicalViolation = Assert.IsAssignableFrom<RuleViolationException>(technical);
            var businessViolation = Assert.IsAssignableFrom<RuleViolationException>(business);
            Assert.IsNotType<BusinessRuleViolationException>(technical);
            Assert.IsNotType<TechnicalRuleViolationException>(business);
            Assert.Equal("technical", technicalViolation.Requirement.ToString());
            Assert.Equal("business", businessViolation.Requirement.ToString());
        }

        [Fact]
        public void SatisfiesReturnsTheSourceForBothRuleKinds()
        {
            var date = new DateTime(2026, 12, 3, 0, 0, 0, DateTimeKind.Utc);

            Assert.Equal(date, date.Satisfies(DatesAreStoredInUtc));
            Assert.Equal(10, 10.Satisfies(BalanceIsNeverNegative));
        }

        [Fact]
        public void RulesOfBothKindsCanBeFoundAsPrinciples()
        {
            var rules = typeof(TechnicalTest)
                        .GetFields(BindingFlags.Static | BindingFlags.NonPublic)
                        .Where(field => typeof(IPrinciple).IsAssignableFrom(field.FieldType))
                        .Select(field => ((IPrinciple)field.GetValue(null)!).Title)
                        .OrderBy(title => title)
                        .ToArray();

            Assert.Equal(new[] { "Account balance cannot be less than 0", "Dates are stored in UTC" }, rules);
        }
    }
}
