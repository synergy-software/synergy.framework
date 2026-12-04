namespace Synergy.Contracts.Requirements
{
    /// <summary>
    /// Represents precondition state of a rule of any kind.
    /// </summary>
    public interface IPrecondition
    {
        /// <summary>
        /// Gets a value indicating whether precondition is met.
        /// </summary>
        bool Met { get; }
    }
}
