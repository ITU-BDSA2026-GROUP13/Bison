namespace Bison.Core.DTOs.Form;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

public class ObservationCreateDTO : IValidatableObject
{
    [Required(ErrorMessage = "Choose a taxon")]
    public string TaxonId { get; set; } = "";

    [Required(ErrorMessage = "Write a message")]
    public string ObservationText { get; set; } = "";    
    public IFormFile? Image { get; set; }
    public string? LicenseText { get; set; }

    [BindNever, ValidateNever]
    public string? ImageFile { get; set; }


    [BindNever, ValidateNever] public IEnumerable<SelectListItem> TaxonOptions { get; set; } = new List<SelectListItem>();
    [BindNever, ValidateNever] public IEnumerable<SelectListItem> LicenseOptions { get; set; } = new List<SelectListItem>();
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Image is not null && string.IsNullOrWhiteSpace(LicenseText))
        {
            yield return new ValidationResult(
                "Select a license for the image.",
                new[] { nameof(LicenseText) });
        }
    }

    /*
   public record ObservationDTO(
       long ObservationId,
       string AuthorId,
       string dwc_TaxonId,
       string AuthorName,
       string TaxonName,
       string Text,
       string TimeStamp,
       IFormFile? mageUrl

   );
   */
}