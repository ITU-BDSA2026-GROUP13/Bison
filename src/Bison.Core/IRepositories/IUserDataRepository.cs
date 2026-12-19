namespace Bison.Core.IRepositories;

using Microsoft.AspNetCore.Identity;
using Bison.Core.Entities;

public interface IUserDataRepository
{
    Task<Author?> GetByIdAsync(string userId);
    public Task<IdentityResult> DeleteUserByAuthorIdAsync(Author user);
}