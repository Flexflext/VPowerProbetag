using FluentValidation;

namespace VPowerProbetag.Validation
{
    public static class ValidationExtensions
    {
        /// <summary>
        /// Regeln, die die Datenbank abfragen. Sie laufen nur beim Speichern im Service,
        /// die übrigen Regeln zusätzlich direkt bei der Eingabe im Dialog.
        /// </summary>
        public const string DatabaseRules = "Database";

        public static Task EnsureValidAsync<T>(this IValidator<T> validator, T model, CancellationToken ct = default)
        {
            return validator.ValidateAsync(model, options => options.IncludeAllRuleSets().ThrowOnFailures(), ct);
        }
    }
}
