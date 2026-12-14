using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace trpo_11.ValidationRules
{
    public class IsCountRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "")?.ToString()?.Trim();

            if (!int.TryParse(input, out int n))
            {
                return new ValidationResult(false, "Неверный ввод");
            }

            if (n <= 0)
            {
                return new ValidationResult(false, "Число не может быть меньше 1");
            }

            return ValidationResult.ValidResult;
        }
    }
}
