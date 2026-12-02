namespace Bison.Core.IServices;

using DTOs;
using Microsoft.AspNetCore.Identity;

public interface IUserDataService
{
    Task<UserDataDTO?> GetUserByIdAsync(string userId);
    
    public Task DeleteUserData(string authorId, bool deleteAllPosts);

}