namespace Bison.Core.IServices;

using Bison.Core.Entities;
using Bison.Core.DTOs;
using Bison.Core.DTOs.Form;

public interface ITaxonService
{
    public Task<Taxon?> GetTaxonById(string taxonId);
    
    public Task<Taxon?> GetTaxonByVernacularName(string vernacularName);
    
    public Task<List<Taxon>> GetAllTaxons();

    public Task<List<Taxon>> GetAllTaxonsWithVernacularName();

    public Task<List<TaxonOptionDTO>> GetTaxonOptions();

    public Task<List<TaxonStatDTO>> GetTaxonStats();
}