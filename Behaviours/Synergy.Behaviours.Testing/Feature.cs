namespace Synergy.Behaviours.Testing;

public abstract class Feature<TFeature> : IFeature
{
    public virtual TFeature Background() => Self;
    public virtual TFeature Given() => Self;
    public virtual TFeature When() => Self;
    public virtual TFeature Then() => Self;
    public virtual TFeature And() => Self;
    public virtual TFeature But() => Self;
    public virtual TFeature Moreover() => Self;

    /// <summary>
    /// Links the scenario to the requirement it verifies, e.g. a business rule. Generated from a <c>@satisfies:Rules.Rule</c> tag.
    /// The call does nothing at run time; it lets the compiler check the requirement exists and "Find Usages" list its scenarios.
    /// </summary>
    /// <param name="requirement">The requirement verified by the scenario.</param>
    protected TFeature Satisfies(object requirement) => Self;
    protected virtual TFeature Self => (TFeature)(object)this;
}