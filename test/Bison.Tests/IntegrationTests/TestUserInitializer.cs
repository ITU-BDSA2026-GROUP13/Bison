namespace Bison.Tests.IntegrationTests;

using Bison.Core.Entities;
using Bison.Infrastructure.EFCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

public static class TestUserInitializer
{
    public static UserManager<Author> Create(BisonDBContext context) => new(
        new UserStore<Author>(context),
        null,
        new PasswordHasher<Author>(),
        new List<IUserValidator<Author>>(),
        new List<IPasswordValidator<Author>>(),
        new UpperInvariantLookupNormalizer(),
        new IdentityErrorDescriber(),
        null,
        NullLogger<UserManager<Author>>.Instance);
}