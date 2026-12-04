namespace Synergy.Contracts.Requirements
{
    /// <summary>
    /// Exception thrown when a technical rule is violated - a programmer or configuration error (fail fast, e.g. HTTP 500).
    /// </summary>
    public class TechnicalRuleViolationException : RuleViolationException
    {
        /// <summary>
        /// Gets the violated technical requirement.
        /// </summary>
        public new Technical.Requirement Requirement { get; }

        /// <summary>
        /// Initializes the exception.
        /// </summary>
        /// <param name="message">Exception message.</param>
        /// <param name="requirement">The violated technical requirement.</param>
        public TechnicalRuleViolationException(string message, Technical.Requirement requirement) : base(message, requirement)
        {
            this.Requirement = requirement;
        }
    }
}
