namespace Bison.Core.Services;

using Bison.Core.IServices;
using Bison.Core.Entities;
using Bison.Core.IRepositories;

public class AuthorService : IAuthorService
{
    readonly IUnitOfWork unitOfWork;

    public AuthorService(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }
    
    public async Task<Author> GetAuthorById(string? authorId)
    {
        return await unitOfWork.authorRepo.GetAuthorById(authorId);
    }

}