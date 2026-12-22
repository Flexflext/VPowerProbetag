using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace VPowerProbetag.Components.Shared
{
    /// <summary>
    /// Verbindet ein Formular mit dem <see cref="IValidator{T}"/> seines Modells.
    /// Die Meldungen zeigt &lt;ValidationMessage&gt; am jeweiligen Feld an.
    /// </summary>
    public class ModelValidator<TModel> : ComponentBase, IDisposable where TModel : class
    {
        [CascadingParameter] private EditContext EditContext { get; set; } = default!;
        [Inject] private IValidator<TModel> Validator { get; set; } = default!;

        private readonly HashSet<string> _fieldsWithErrors = [];
        private ValidationMessageStore _messages = default!;

        protected override void OnInitialized()
        {
            _messages = new ValidationMessageStore(EditContext);
            EditContext.OnValidationRequested += OnValidationRequested;
            EditContext.OnFieldChanged += OnFieldChanged;
        }

        /// <summary>Zeigt Fehler an, die erst der Service beim Speichern gefunden hat.</summary>
        public void ShowErrors(IEnumerable<ValidationFailure> errors)
        {
            _messages.Clear();
            _fieldsWithErrors.Clear();

            foreach (var error in errors)
            {
                _messages.Add(EditContext.Field(error.PropertyName), error.ErrorMessage);
                _fieldsWithErrors.Add(error.PropertyName);
            }

            EditContext.NotifyValidationStateChanged();
        }

        private void OnValidationRequested(object? sender, ValidationRequestedEventArgs args) =>
            ShowErrors(Validate());

        // Nur das geänderte Feld und bereits markierte Felder prüfen,
        // damit nicht sofort alle leeren Pflichtfelder rot werden.
        private void OnFieldChanged(object? sender, FieldChangedEventArgs args)
        {
            var fields = _fieldsWithErrors.Append(args.FieldIdentifier.FieldName).ToHashSet();
            ShowErrors(Validate().Where(e => fields.Contains(e.PropertyName)).ToList());
        }

        private List<ValidationFailure> Validate() => Validator.Validate((TModel)EditContext.Model).Errors;

        public void Dispose()
        {
            if (EditContext is null)
                return;

            EditContext.OnValidationRequested -= OnValidationRequested;
            EditContext.OnFieldChanged -= OnFieldChanged;
        }
    }
}
