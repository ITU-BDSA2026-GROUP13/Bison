namespace Bison.Core.DTOs;


public record ObservationDTO
    (
        long ObservationId,
        string AuthorId,
        string dwc_TaxonId,
        string AuthorName, 
        string TaxonName,
        string Text,
        string TimeStamp,
        string? ImageFileString,
        string? ImageLicense
    ); 