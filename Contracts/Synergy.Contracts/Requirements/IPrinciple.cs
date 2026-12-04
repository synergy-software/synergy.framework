namespace Synergy.Contracts.Requirements
{
    /// <summary>
    /// Represents a rule of any kind (e.g. <see cref="Business.Principle"/> or <see cref="Technical.Principle"/>).
    /// </summary>
    /// <remarks>
    /// Lets tools (e.g. a requirements report) find rule fields regardless of the rule kind.
    /// </remarks>
    public interface IPrinciple
    {
        /// <summary>
        /// Gets rule title.
        /// </summary>
        string Title { get; }

        /// <summary>
        /// Gets optional rule description.
        /// </summary>
        string? Description { get; }
    }
}
