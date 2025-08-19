using Application.Abstractions.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;
// UserRepository class implements IUserRepository interface
public class UserRepository(AppDbContext ctx) : IUserRepository
{
    // Method to find a user by their email address asynchronously
    public Task<User?> FindByEmailAsync(string email, CancellationToken ct = default) =>
        ctx.Users.SingleOrDefaultAsync(x => x.Email == email, ct);

    // Method to add a new user to the database asynchronously
    public Task AddAsync(User user, CancellationToken ct = default) =>
        ctx.Users.AddAsync(user, ct).AsTask();
}
