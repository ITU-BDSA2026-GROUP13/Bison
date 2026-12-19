namespace Bison.Infrastructure.Repositories;

using Bison.Core.IRepositories;
using Bison.Core.Entities;

using Microsoft.AspNetCore.Identity;

public class UserDataRepository : IUserDataRepository
{
    private readonly UserManager<Author> _userManager;

    public UserDataRepository(UserManager<Author> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Author?> GetByIdAsync(string userId)
    {
        return await _userManager.FindByIdAsync(userId);
    }

    public async Task<IdentityResult> DeleteUserByAuthorIdAsync(Author user)
    {
        return await _userManager.DeleteAsync(user);
    }
}

