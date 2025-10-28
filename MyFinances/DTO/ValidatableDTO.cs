using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinances.DTO
{
    public class ValidatableDTO : INotifyDataErrorInfo
    {
        protected Dictionary<string, List<string?>> _errors = new();
        public bool HasErrors => _errors.Any();
        public bool IsValid => !_errors.Any();

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        protected void ValidateProperty(object value,string propertyName)
        {
            List<ValidationResult> results = new();
            ValidationContext context = new(this) { MemberName = propertyName };
            Validator.TryValidateProperty(value, context, results);
            if (results.Any())
            {
                _errors.Add(propertyName, results.Select(x => x.ErrorMessage).ToList());
            }
            else
            {
                _errors.Remove(propertyName);
            }
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }

        public IEnumerable GetErrors(string? propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
            {
                return _errors.Values.SelectMany(e => e);
            }
            else
            {
                return _errors.TryGetValue(propertyName, out var errors) ? errors : null;
            }
        }
    }
}
