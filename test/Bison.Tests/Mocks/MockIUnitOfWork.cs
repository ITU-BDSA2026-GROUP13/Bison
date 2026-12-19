namespace Bison.Tests.Mocks;

using Bison.Core.IRepositories;

using Moq;

public class MockIUnitOfWork
{
    public static Mock<IUnitOfWork> GetMock()
    {
        var mock = new Mock<IUnitOfWork>();

        var observationRepo = MockIObservationRepository.GetMock();
        var proposalRepo = MockIProposalRepository.GetMock();
        var commentRepo = MockICommentRepository.GetMock();
        var authorRepo = MockIAuthorRepository.GetMock();
        var taxonRepo = MockITaxonRepository.GetMock();

        mock.Setup(m => m.observationRepo).Returns(observationRepo.Object);
        mock.Setup(m => m.proposalRepo).Returns(proposalRepo.Object);
        mock.Setup(m => m.commentRepo).Returns(commentRepo.Object);
        mock.Setup(m => m.authorRepo).Returns(authorRepo.Object);
        mock.Setup(m => m.taxonRepo).Returns(taxonRepo.Object);

        return mock;
    }
}