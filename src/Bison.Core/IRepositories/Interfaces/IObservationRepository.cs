namespace Bison;

public interface IObservationRepository
{
    Task CreateObservation(Observation observation);
    
    Task<Observation?> ReadObservation(long observationId);

    Task<List<Observation>> GetObservationsByPage(int page);
    
    Task<List<Observation>> GetObservationsByAuthorAndPage(string authorId, int page);
    Task<List<Observation>> GetObservationsByAuthor(string authorId);

    
    Task<List<Observation>> GetAllObservations();
    Task<List<Observation>> GetAllObservationsByAuthor(string authorId);

    Task<Author?> GetAuthorById(string authorId);
    
    Task UpdateObservation(Observation observation);
    public void Add(Observation observation);
    Task<Dictionary<string, int>> GetSightingCountsByTaxon();
    
    public Task DeleteAuthoredAsync(string authorId);
    
    public Task AnonymizeAuthoredAsync(string authorId);

}