using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace trpo_11.ValidationRules
{
    public class IsStringRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "")?.ToString()?.Trim();

            if (input == string.Empty)
            {
                return new ValidationResult(false, "Поле не заполнено");
            }

            return ValidationResult.ValidResult;
        }
    }
}
