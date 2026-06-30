using HelpDeskSystem.Application.Auth;
using HelpDeskSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskSystem.Infrastructure.Auth;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly JwtTokenFactory _tokenFactory;

    public AuthService(AppDbContext db, JwtTokenFactory tokenFactory)
    {
        _db = db;
        _tokenFactory = tokenFactory;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        // Ищем пользователя в базе
        var user = await _db.Users
            .Include(x => x.Role)
            .FirstOrDefaultAsync(x => x.UserName == request.UserName && x.IsActive, ct);

        if (user is null)
            return null;

        // Проверяем пароль
        if (user.PasswordHash != request.Password)
            return null;

        // Генерируем токен
        var token = _tokenFactory.Create(user);

        return new LoginResponse(token, user.UserName, user.Role.Name);
    }
}