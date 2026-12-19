namespace Bison.Core.IServices;

using Bison.Core.Entities;

public interface IAuthorService
{
    public Task<Author> GetAuthorById(string? authorId);
}