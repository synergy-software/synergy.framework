namespace Synergy.Contracts.Requirements
{
    /// <summary>
    /// Exception thrown when a business rule is violated - an expected user error (e.g. HTTP 409).
    /// </summary>
    public class BusinessRuleViolationException : RuleViolationException
    {
        /// <summary>
        /// Gets the violated business requirement.
        /// </summary>
        public new Business.Requirement Requirement { get; }

        /// <summary>
        /// Initializes the exception.
        /// </summary>
        /// <param name="message">Exception message.</param>
        /// <param name="requirement">The violated business requirement.</param>
        public BusinessRuleViolationException(string message, Business.Requirement requirement) : base(message, requirement)
        {
            this.Requirement = requirement;
        }
    }
}
