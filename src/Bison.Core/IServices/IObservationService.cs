namespace Bison.Services.Interfaces;

using Bison.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IObservationService
{
    public Task<List<ObservationDTO>> GetObservations(int page);
    public Task<List<ObservationDTO>> GetObservationsFromAuthorAndPage(string authorId, int page = 1);
    
    public Task<ObservationDTO?> GetObservationById(long id);
    public Task<List<ObservationDTO>> GetObservationByAuthor(string authorId);
    
    public Task<List<ObservationDTO>> GetObservationByTaxonAndPage(string? taxon, int page = 1);

    public Task<List<ObservationDTO>> GetObservationByTaxonAndAuthorAndPage(string? taxonId, string authorId, int page);
    

    public Task CreateObservation(ObservationCreateDTO NewObservation, string authorId);

    public Task<List<TaxonStatDTO>> GetTaxonStats();
}