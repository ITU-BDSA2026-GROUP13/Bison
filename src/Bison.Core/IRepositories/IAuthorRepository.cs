namespace Bison.Core.IRepositories;

using Bison.Core.Entities;

public interface IAuthorRepository
{ 
    public Task<Author> GetAuthorById(string? authorId);

}