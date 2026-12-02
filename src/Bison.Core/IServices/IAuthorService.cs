namespace Bison.Razor.Services.Interfaces;

public interface IAuthorService
{
    public Task<Author> GetAuthorById(string? authorId);

    public Task DeleteUserData(string authorId, bool deleteAllPosts);
}