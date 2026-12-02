namespace Bison.Services;

using Core.IServices;
using DTOs;
using Microsoft.AspNetCore.Identity;

public class UserdataService : IUserDataService
    
{
    private readonly IUserDataRepository _repo;
    private readonly IUnitOfWork unitOfWork;

    public UserdataService(IUserDataRepository repo, IUnitOfWork unitOfWork)
    {
        _repo = repo;
        this.unitOfWork = unitOfWork;
    }

    public async Task<UserDataDTO?> GetUserByIdAsync(string userId)
    {
        var user = await _repo.GetByIdAsync(userId);
        if (user == null)
        {
            return null;
        }

        return new UserDataDTO(
            Id: user.Id,
            Username: user.UserName,
            NormalizedUsername: user.NormalizedUserName,
            Email: user.Email,
            NormalizedEmail: user.NormalizedEmail,
            EmailConfirmed: user.EmailConfirmed,
            PasswordHash: user.PasswordHash,
            SecurityStamp: user.SecurityStamp,
            ConcurrencyStamp: user.ConcurrencyStamp,
            PhoneNumber: user.PhoneNumber,
            PhoneNumberConfirmed: user.PhoneNumberConfirmed,
            TwoFactorEnabled: user.TwoFactorEnabled,
            LockoutEnabled: user.LockoutEnabled,
            AccessFailedCount: user.AccessFailedCount
        );
    }
    
    
    // The bool represents either anonymization or full deletion.
    public async Task DeleteUserData(string authorId, bool deleteAll)
    {
        var user = await _repo.GetByIdAsync(authorId);
        if (user == null) throw new KeyNotFoundException($"User '{authorId}' was not found");
        
        if (deleteAll)
        {
            await unitOfWork.commentRepo.DeleteAuthoredAsync(authorId);
            await unitOfWork.proposalRepo.DeleteAuthoredAsync(authorId);
            await unitOfWork.observationRepo.DeleteAuthoredAsync(authorId);
        }
        else
        {
            await unitOfWork.commentRepo.AnonymizeAuthoredAsync(authorId);
            await unitOfWork.proposalRepo.AnonymizeAuthoredAsync(authorId);
            await unitOfWork.observationRepo.AnonymizeAuthoredAsync(authorId);
        }

        var result = await _repo.DeleteUserByAuthorIdAsync(user);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Could not delete user: {errors}");
        }
        // unit of works save is not needed after, since the operation in above method saves changes.
    }
}