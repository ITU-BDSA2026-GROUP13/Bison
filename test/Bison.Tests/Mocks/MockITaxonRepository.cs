namespace Bison.Tests.Mocks;

using Bison.Core.IRepositories;
using Bison.Core.Entities;
using Bison.Core.DTOs.Form;

using Moq;

public class MockITaxonRepository
{
    public static Mock<ITaxonRepository> GetMock()
    {
        var taxon1 = new Taxon
        {
            TaxonId = 29,
            dwc_TaxonID = "MSTSNM:Arter:c68811f4-f785-ea11-aa77-501ac539d1ea",
            VernacularName = "Tophejre"
        };
        var taxon2 = new Taxon
        {
            TaxonId = 420,
            dwc_TaxonID = "Anders",
            VernacularName = null
        };
        var taxon3 = new Taxon
        {
            TaxonId = 67,
            dwc_TaxonID = "FakeTaxonId1",
            VernacularName = "Alice"
        };
        var taxon4 = new Taxon
        {
            TaxonId = 68,
            dwc_TaxonID = "FakeTaxonId2",
            VernacularName = "Bob"
        };



        var taxon1Dto = new TaxonOptionDTO(taxon1.dwc_TaxonID, taxon1.VernacularName);
        var taxon3Dto = new TaxonOptionDTO(taxon3.dwc_TaxonID, taxon3.VernacularName);
        var taxon4Dto = new TaxonOptionDTO(taxon4.dwc_TaxonID, taxon4.VernacularName);

        var taxons = new List<Taxon> { taxon1, taxon2, taxon3, taxon4 };
        var taxonsWithVerName = new List<Taxon> { taxon1, taxon3, taxon4 };
        var taxonDTOS = new List<TaxonOptionDTO> { taxon1Dto, taxon3Dto, taxon4Dto };
        var mock = new Mock<ITaxonRepository>();
        
        mock.Setup(m => m.GetTaxonById(It.IsAny<string>()))
            .ReturnsAsync((string taxonId) => taxons.FirstOrDefault(t => t.dwc_TaxonID == taxonId));

        mock.Setup(m => m.GetTaxonByVernacularName(It.IsAny<string>()))
            .ReturnsAsync((string vernacularName) => taxons.FirstOrDefault(t => t.VernacularName == vernacularName));
        
        mock.Setup(m => m.GetAllTaxons()).ReturnsAsync(taxons);

        mock.Setup(m => m.GetAllTaxonsWithVernacularName()).ReturnsAsync(taxonsWithVerName);

        mock.Setup(m => m.GetTaxonOptions()).ReturnsAsync(taxonDTOS);


        return mock;
    }
    
}