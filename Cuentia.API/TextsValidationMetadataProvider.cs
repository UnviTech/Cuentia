using System.ComponentModel.DataAnnotations;

using Cuentia.Shared.Resources;

using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace Cuentia.API;

/// <summary>
/// Da a las validaciones de los DTOs su mensaje de <see cref="Texts"/>, sin repetirlo en cada propiedad.
/// </summary>
public class TextsValidationMetadataProvider : IValidationMetadataProvider
{
    #region Public Methods
    public void CreateValidationMetadata(ValidationMetadataProviderContext context)
    {
        foreach (var attribute in context.ValidationMetadata.ValidatorMetadata.OfType<ValidationAttribute>())
        {
            var name = attribute switch
            {
                RequiredAttribute => nameof(Texts.ValidationRequired),
                StringLengthAttribute { MinimumLength: > 0 } => nameof(Texts.ValidationLengthBetween),
                StringLengthAttribute => nameof(Texts.ValidationLength),
                EmailAddressAttribute => nameof(Texts.ValidationEmail),
                RangeAttribute => nameof(Texts.ValidationRange),
                _ => null
            };
            if (name is null || attribute.ErrorMessageResourceName is not null)
                continue;

            attribute.ErrorMessageResourceType = typeof(Texts);
            attribute.ErrorMessageResourceName = name;
        }
    }
    #endregion
}
