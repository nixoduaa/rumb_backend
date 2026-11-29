using System.ComponentModel.DataAnnotations;

namespace Shared.Validators
{
    public class MayorQueCeroAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null)
                return false;

            return Convert.ToDecimal(value) > 0;
        }
    }
}
