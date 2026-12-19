namespace Bison.Tests.Mocks;

using Bison.Core.IRepositories;
using Bison.Core.Entities; 

using Moq;

public class MockICommentRepository
{

    public static Mock<ICommentRepository> GetMock()
    {

        
        var observation = new Observation // For referencing the same comment.
        {
            PostId = 6,
            Author = new Author { Id = "1", UserName = "Mikkel", Email = "msyj@itu.dk" },
            Taxon = new Taxon
            {
                TaxonId = 29, dwc_TaxonID = "MSTSNM:Arter:c68811f4-f785-ea11-aa77-501ac539d1ea", VernacularName = "Tophejre", Parent = null
            },
            Text = "Der en fugl",
            Location = "Der hjemme",
            TimeStamp = DateTime.Now
        };

        var comments = new List<Comment>
        {
            new Comment
            {
                PostId = 67,
                Author = new Author { Id = "2", UserName = "Lasse", Email = "LassesGoofyMail@itu.dk" },
                Text = "Der var virkelig en fugl",
                TimeStamp = DateTime.Now,
                Observation = observation
            },
            new Comment
            {
                PostId = 69,
                Author = new Author {Id = "3", UserName = "Lars", Email = "Lars@Lars.dk"},
                Text = "Bro. Crazy fugl",
                TimeStamp = DateTime.Now,
                Observation = observation
            },
            new Comment
            {
                PostId = 70,
                Author = new Author {Id = "3", UserName = "Lars", Email = "Lars@Lars.dk"},
                Text = "For my Amaricans Crazy bird",
                TimeStamp = DateTime.Now,
                Observation = observation
            }
        };
        var mock = new Mock<ICommentRepository>();
        mock.Setup(m => m.GetCommentsByObsId(It.IsAny<long>()))
            .ReturnsAsync((long id) => comments.Where(c => c.Observation.PostId == id).ToList());

        mock.Setup(m => m.GetCommentsByAuthor(It.IsAny<string>()))
        .ReturnsAsync((string authorId) =>
            comments.Where(c => c.Author != null && c.Author.Id == authorId).ToList());

        mock.Setup(m => m.CreateComment(It.IsAny<Comment>())).Returns(Task.CompletedTask);
        return mock;
    }
}