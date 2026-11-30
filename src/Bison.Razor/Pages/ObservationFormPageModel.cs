namespace Bison.Razor.Pages;

using Bison.DTOs;
using Bison.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Claims;

public abstract class ObservationFormPageModel : PageModel
{
    private readonly IObservationService observationService;
    private readonly ITaxonService taxonService;

    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };
    private const long MaxImageBytes = 15 * 1024 * 1024;

    protected ObservationFormPageModel(IObservationService observationService, ITaxonService taxonService)
    {
        this.observationService = observationService;
        this.taxonService = taxonService;
    }

    [BindProperty] 
    public ObservationCreateDTO NewObservation { get; set; } = new();

    protected abstract Task LoadPageDataAsync();

    protected async Task LoadTaxonOptionsAsync()
    {
        var options = await taxonService.GetTaxonOptions();
        NewObservation.TaxonOptions = options
            .Select(o => new SelectListItem(o.VernacularName, o.dwc_TaxonId));
    }

    public static bool IsValidImage(string fileName, long length)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        return AllowedExtensions.Contains(ext) && length <= MaxImageBytes;
    }

    // Saves the picture under a generated name and returns that name
    private async Task<string> SaveImageAsync(IFormFile image)
    {
        var ext = Path.GetExtension(image.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid()}{ext}";   // never reuse the client's file name

        var env = HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();
        var dir = Path.Combine(env.WebRootPath, "images");
        Directory.CreateDirectory(dir);

        await using var stream = System.IO.File.Create(Path.Combine(dir, fileName));
        await image.CopyToAsync(stream);
        return fileName;
    }

    public static bool IsValidImage(string fileName, long length)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        return AllowedExtensions.Contains(ext) && length <= MaxImageBytes;
    }

    // Saves the picture under a generated name and returns that name
    private async Task<string> SaveImageAsync(IFormFile image)
    {
        var ext = Path.GetExtension(image.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid()}{ext}";   // never reuse the client's file name

        var env = HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();
        var dir = Path.Combine(env.WebRootPath, "images");
        Directory.CreateDirectory(dir);

        await using var stream = System.IO.File.Create(Path.Combine(dir, fileName));
        await image.CopyToAsync(stream);
        return fileName;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!(User.Identity?.IsAuthenticated ?? false))
        {
            return Forbid();
        }
    {
        if (!(User.Identity?.IsAuthenticated ?? false))
        {
            return Forbid();
        }

        //Validate
        if (NewObservation.Image is { Length: > 0 } image
            && !IsValidImage(image.FileName, image.Length))
        //Validate
        if (NewObservation.Image is { Length: > 0 } image
            && !IsValidImage(image.FileName, image.Length))
        {
            ModelState.AddModelError("NewObservation.Image", "Only jpg or png, max 15 MB.");
        }

        if (!ModelState.IsValid)
        {
            await LoadTaxonOptionsAsync();
            await LoadPageDataAsync();
            return Page();
        }

        //Save the file only when everything else is valid
        if (NewObservation.Image is { Length: > 0 } validImage)

        //Save the file only when everything else is valid
        if (NewObservation.Image is { Length: > 0 } validImage)
        {
            NewObservation.ImageFile = await SaveImageAsync(validImage);
        }

        var authorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        await observationService.CreateObservation(NewObservation, authorId);
        return RedirectToPage();
    }
}
