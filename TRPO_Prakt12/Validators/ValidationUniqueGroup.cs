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
    public class ValidationUniqueGroup : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string title = value as string;

            if (string.IsNullOrEmpty(title)) return new ValidationResult(false, "Обязательное поле!");
            InterestGroupService _interestGroupService = new();

            if (_interestGroupService.InterestGroups.Where(t => t.Title.ToLower() == title.ToLower()).Count() > 0) return new ValidationResult(false, "Такая группа существует!");

            return ValidationResult.ValidResult;
        }
    }
}
