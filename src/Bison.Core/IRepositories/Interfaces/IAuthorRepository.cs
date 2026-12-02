namespace Bison;

public interface IAuthorRepository
{ 
    public Task<Author> GetAuthorById(string? authorId);

    public Task DeleteUserData(string authorId, bool allData);

}