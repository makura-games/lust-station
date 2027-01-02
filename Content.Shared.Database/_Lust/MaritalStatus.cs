namespace Content.Shared.Database;

/// <summary>
/// Семейное положение персонажа. Хранится как enum в PortfolioProfile.MaritalStatusValue.
/// </summary>
public enum MaritalStatus : byte
{
    Single,
    Married,
    Divorced,
}
