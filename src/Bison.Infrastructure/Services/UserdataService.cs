namespace Bison.Infrastructure.Services;

using Bison.Core.IServices;
using Bison.Core.DTOs;
using Microsoft.AspNetCore.Hosting;
using Bison.Core.IRepositories;
using Bison.Core.Entities;
using Microsoft.Extensions.Logging;

public class UserdataService : IUserDataService
    
{
    private readonly IUserDataRepository _repo;
    private readonly IUnitOfWork unitOfWork;
    readonly IWebHostEnvironment environment;
    readonly ILogger<UserdataService> logger;

    public UserdataService(IUserDataRepository repo, IUnitOfWork unitOfWork, IWebHostEnvironment environment, ILogger<UserdataService> logger)
    {
        _repo = repo;
        this.unitOfWork = unitOfWork;
        this.environment = environment;
        this.logger = logger;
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
        List<Observation> authorObservations = null;
        
        if (deleteAll)
        {
            authorObservations = await unitOfWork.observationRepo.GetAllObservationsByAuthor(authorId);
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
        
        // Deletes images after a successfull full deletion is complete
        // It is only done after sucessfull deletion so we don't end up deleting the image, but not the observation.
        if (deleteAll && authorObservations != null)
        {
            var imagePaths = authorObservations.Select(o => o.ImageFile).Where(f => f != null);
            foreach (var path in imagePaths)
            {
                var fullPath = Path.Combine(environment.WebRootPath, "images", path);
                try
                {
                    System.IO.File.Delete(fullPath); // If file does not exit, it does nothing
                }
                catch (IOException ex)
                {
                    logger.LogError(ex, "Account was deleted, but image deletion failed for {ImageFile}", fullPath);
                }
                catch (UnauthorizedAccessException ex)
                {
                    logger.LogError(ex, "Account was deleted, but access was denied while removing image {ImageFile}", fullPath);
                }
            }
        }
    }
}