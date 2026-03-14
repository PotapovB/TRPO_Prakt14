using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using TRPO_Prakt12.Service;

namespace TRPO_Prakt12.Validators
{
    public class ValidationForNull : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string text = value as string;

            if (string.IsNullOrEmpty(text)) return new ValidationResult(false, "Обязательное поле!");
            InterestGroupService _interestGroupService = new();

            return ValidationResult.ValidResult;
        }
    }
}
