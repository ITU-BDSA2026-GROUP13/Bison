namespace Bison.Tests.UnitTests;

using Bison.Tests.Mocks;
using Bison.Core.DTOs.Form;
using Bison.Core.DTOs;
using Bison.Core.Services;
using Bison.Core.Entities;
using Bison.Core.IRepositories;
using Moq;

public class ProposalServiceTests
{
    ProposalCreateDTO proposalDTO = new ProposalCreateDTO(){TaxonId = "Anders"};

    [Fact]
    public async Task GetProposalsByObsId()
    {
        // Arrange
        var unitOfWork = MockIUnitOfWork.GetMock();
        var service = new ProposalService(unitOfWork.Object);
        long id = 1;
        // Act
        List<ProposalDTO> result = await service.GetProposalsByObsId(id);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result[0].PostId);
        Assert.Equal(3, result[1].PostId);
    }

    [Fact]
    public async Task GetProposalsByAuthor()
    {
        //Arrange
        var unitOfWork = MockIUnitOfWork.GetMock();
        var service = new ProposalService(unitOfWork.Object);
        string authorId = "69";
        //Act
        List<ProposalDTO> result = await service.GetProposalsByAuthor(authorId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("Det har jeg også proposal id3", result[1].Text);
    }

    [Fact]
    public async Task nonExistingObservationIDReturnsEmpty()
    {
        // Arrange
        var unitOfWork = MockIUnitOfWork.GetMock();
        var service = new ProposalService(unitOfWork.Object);
        long id = 99999;
        
        //Act 
        List<ProposalDTO> result = await service.GetProposalsByObsId(id);
        
        //Assert
        Assert.True(result.Count == 0);
        Assert.Throws< ArgumentOutOfRangeException>(() => result[0]);
    }


    [Fact]
    public async Task AddProposal_successfully()
    {
        //Arrange
        var observationRepo = MockIObservationRepository.GetMock();
        var authorRepo = MockIAuthorRepository.GetMock();
        var taxonRepo = MockITaxonRepository.GetMock();
        var proposalRepo = MockIProposalRepository.GetMock();

        //Skal gøre det sådan her da jeg skal have direkte adgang til repos.
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.observationRepo).Returns(observationRepo.Object);
        unitOfWork.Setup(u => u.authorRepo).Returns(authorRepo.Object);
        unitOfWork.Setup(u => u.taxonRepo).Returns(taxonRepo.Object);
        unitOfWork.Setup(u => u.proposalRepo).Returns(proposalRepo.Object);
        var service = new ProposalService(unitOfWork.Object);
        
        long observationId = 67;
        string authorId = "1";

        // Act
        await service.AddProposal(observationId, authorId, proposalDTO);

        //Assert (er vores comment faktisk blevet gemt??)
        proposalRepo.Verify(r => r.CreateProposal(It.Is<Proposal>(c =>
            c.Taxon.dwc_TaxonID == proposalDTO.TaxonId &&
            c.Observation.PostId == 67 &&
            c.Author.Id == "1")), Times.Once);

    }

    [Fact]
    public async Task AddProposal_testTimestampCorrect()
    {
        //Arrange
        var observationRepo = MockIObservationRepository.GetMock();
        var authorRepo = MockIAuthorRepository.GetMock();
        var taxonRepo = MockITaxonRepository.GetMock();
        var proposalRepo = MockIProposalRepository.GetMock();

        //Skal gøre det sådan her da jeg skal have direkte adgang til repos.
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.observationRepo).Returns(observationRepo.Object);
        unitOfWork.Setup(u => u.authorRepo).Returns(authorRepo.Object);
        unitOfWork.Setup(u => u.taxonRepo).Returns(taxonRepo.Object);
        unitOfWork.Setup(u => u.proposalRepo).Returns(proposalRepo.Object);
        var service = new ProposalService(unitOfWork.Object);
        
        long observationId = 67;
        string authorId = "1";

        // Act
        var beforeTime = DateTime.Now;
        await service.AddProposal(observationId, authorId, proposalDTO);
        var afterTime = DateTime.Now;

        //Assert
        proposalRepo.Verify(r => r.CreateProposal(It.Is<Proposal>(c =>
            c.TimeStamp > beforeTime
            && c.TimeStamp < afterTime)), Times.Once);
    }

    //Denne test (ja den tester en null observation, men viser også at vi kan håndterer både negative, max OG tomme værdier i vores service parametre)
    [Theory]
    [InlineData(-1, "Anders")]
    [InlineData(0, "Anders")]
    [InlineData(long.MaxValue, "Anders")]
    [InlineData(67, "")]
    [InlineData(67, " ")]
    [InlineData(67, "lars")]
    public async Task AddProposal_nonExistingObservation(long observationId, string taxonId) 
    {
        //Arrange
        var unitOfWork = MockIUnitOfWork.GetMock();
        var service = new ProposalService(unitOfWork.Object);
        string authorId = "1";
        ProposalCreateDTO dto = new ProposalCreateDTO(){TaxonId = taxonId};

        // Act/Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.AddProposal(observationId, authorId, dto));
    }
}