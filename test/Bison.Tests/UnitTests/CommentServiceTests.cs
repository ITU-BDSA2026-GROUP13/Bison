namespace Bison.Tests.UnitTests;

using Bison.Tests.Mocks;
using Bison.Core.DTOs.Form;
using Bison.Core.Services;
using Bison.Core.IRepositories;
using Bison.Core.Entities;
using Bison.Core.DTOs;

using Moq;

public class CommentServiceTests
{
    CommentCreateDTO commentDTO = new CommentCreateDTO(){Text = "test"};
    
    [Fact]
    public async Task canReturnCommentsFromObsId()
    {
        // Arrange
        var unitOfWork = MockIUnitOfWork.GetMock();
        var service = new CommentService(unitOfWork.Object);
        long obsId = 6;
        
        // Act
        var result = service.GetCommentsByObsId(obsId);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal("Der var virkelig en fugl", result.Result.First().Text);
    }
    
    [Fact]
    public async Task returnsEmptyOnNonExistingObsID()
    {
        // Arrange
        var unitOfWork = MockIUnitOfWork.GetMock();
        var service = new CommentService(unitOfWork.Object);
        long obsId = 68;
        
        // Act
        var result = await service.GetCommentsByObsId(obsId);
        
        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task AddComment_successfully()
    {
        //Arrange
        var observationRepo = MockIObservationRepository.GetMock();
        var authorRepo = MockIAuthorRepository.GetMock();
        var commentRepo = MockICommentRepository.GetMock();

        //Skal gøre det sådan her da jeg skal have direkte adgang til repos.
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.observationRepo).Returns(observationRepo.Object);
        unitOfWork.Setup(u => u.authorRepo).Returns(authorRepo.Object);
        unitOfWork.Setup(u => u.commentRepo).Returns(commentRepo.Object);
        var service = new CommentService(unitOfWork.Object);
        
        long observationId = 67;
        string authorId = "1";

        // Act
        await service.AddComment(observationId, authorId, commentDTO);

        //Assert (er vores comment faktisk blevet gemt??)
        commentRepo.Verify(r => r.CreateComment(It.Is<Comment>(c =>
            c.Text == commentDTO.Text &&
            c.Observation.PostId == 67 &&
            c.Author.Id == "1")), Times.Once);

    }

    [Fact]
    public async Task AddComment_testTimestampCorrect()
    {
        //Arrange
        var observationRepo = MockIObservationRepository.GetMock();
        var authorRepo = MockIAuthorRepository.GetMock();
        var commentRepo = MockICommentRepository.GetMock();

        //Skal gøre det sådan her da jeg skal have direkte adgang til repos.
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.observationRepo).Returns(observationRepo.Object);
        unitOfWork.Setup(u => u.authorRepo).Returns(authorRepo.Object);
        unitOfWork.Setup(u => u.commentRepo).Returns(commentRepo.Object);
        var service = new CommentService(unitOfWork.Object);
        
        long observationId = 67;
        string authorId = "1";

        // Act
        var beforeTime = DateTime.Now;
        await service.AddComment(observationId, authorId, commentDTO);
        var afterTime = DateTime.Now;

        //Assert (er vores comment faktisk blevet gemt??)
        commentRepo.Verify(r => r.CreateComment(It.Is<Comment>(c =>
            c.TimeStamp > beforeTime 
            && c.TimeStamp < afterTime )), Times.Once);
    }

    //Denne test (ja den tester en null observation, men viser også at vi kan håndterer både negative OG max værdier i vores service parametre)
    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(long.MaxValue)]
    public async Task AddComment_nonExistingObservation(long observationId) 
    {
        //Arrange
        var unitOfWork = MockIUnitOfWork.GetMock();
        var service = new CommentService(unitOfWork.Object);
        string authorId = "1";

        // Act/Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.AddComment(observationId, authorId, commentDTO));
    }
    
    [Fact]
    public async Task GetCommentsByAuthor()
    {
        //Arrange
        var unitOfWork = MockIUnitOfWork.GetMock();
        var service = new CommentService(unitOfWork.Object);
        string authorId = "3";
        //Act
        List<CommentDTO> result = await service.GetCommentsByAuthor(authorId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("For my Amaricans Crazy bird", result[1].Text);
    }
}