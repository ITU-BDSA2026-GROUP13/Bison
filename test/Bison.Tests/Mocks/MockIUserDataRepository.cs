namespace Bison.Tests.Mocks;

using Bison.Core.Entities;
using Bison.Core.IRepositories;
using Moq;

public class MockIUserDataRepository
{
    public static Mock<IUserDataRepository> GetMock()
    {
        var authors = new List<Author>
        {
            new Author()
            {
                Id = "1",
                UserName = "User1",
                NormalizedUserName = "USER1",
                Email = "User1@fakemail.com",
                NormalizedEmail = "USER1@FAKEMAIL.COM",
                EmailConfirmed = true,
                PasswordHash = "1",
                SecurityStamp = "security-stamp-1",
                ConcurrencyStamp = "concurrency-stamp-1",
                PhoneNumber = "12345678",
                PhoneNumberConfirmed = true,
                TwoFactorEnabled = true,
                LockoutEnabled = true,
                AccessFailedCount = 2

            },
            new Author()
            {
                Id = "2",
                UserName = "User2",
                Email = "User2@fakemail.com",
                PasswordHash = "2"

            },
            new Author()
            {
                Id = "3",
                UserName = "User3",
                Email = "User3@fakemail.com",
                PasswordHash = "3"

            }
        };

        var mock = new Mock<IUserDataRepository>();
        mock.Setup(m => m.GetByIdAsync(It.IsAny<string>()))
            .ReturnsAsync((string? id) => authors.FirstOrDefault(a => a.Id == id));

        return mock;
    }
}