using BookHub.Shared.DTOs;
using BookHub.UserService.Domain.Entities;
using BookHub.UserService.Domain.Ports;

namespace BookHub.UserService.Application.Services;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllUsersAsync(CancellationToken cancellationToken = default);
    Task<UserDto?> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<UserDto?> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<UserDto> RegisterAsync(CreateUserDto dto, CancellationToken cancellationToken = default);
    Task<LoginResponseDto?> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default);
    Task<UserDto?> UpdateUserAsync(Guid id, UpdateUserDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteUserAsync(Guid id, CancellationToken cancellationToken = default);
}

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public UserService(
        IUserRepository repository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await _repository.GetAllAsync(cancellationToken);
        return users.Select(MapToDto);
    }

    public async Task<UserDto?> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _repository.GetByIdAsync(id, cancellationToken);
        return user == null ? null : MapToDto(user);
    }

    public async Task<UserDto?> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var user = await _repository.GetByEmailAsync(email, cancellationToken);
        return user == null ? null : MapToDto(user);
    }

    public async Task<UserDto> RegisterAsync(CreateUserDto dto, CancellationToken cancellationToken = default)
    {
        if (await _repository.ExistsAsync(dto.Email, cancellationToken))
        {
            throw new InvalidOperationException("A user with this email already exists");
        }

        var passwordHash = _passwordHasher.Hash(dto.Password);
        var user = User.Create(dto.Email, passwordHash, dto.FirstName, dto.LastName);

        var created = await _repository.AddAsync(user, cancellationToken);
        return MapToDto(created);
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _repository.GetByEmailAsync(dto.Email, cancellationToken);

        if (user == null || !user.IsActive)
        {
            return null;
        }

        if (!user.VerifyPassword(dto.Password, _passwordHasher.Verify))
        {
            return null;
        }

        user.RecordLogin();
        await _repository.UpdateAsync(user, cancellationToken);

        var (token, expiresAt) = _tokenService.GenerateToken(user);

        return new LoginResponseDto(token, MapToDto(user), expiresAt);
    }

    public async Task<UserDto?> UpdateUserAsync(Guid id, UpdateUserDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _repository.GetByIdAsync(id, cancellationToken);
        if (user == null) return null;

        user.Update(dto.FirstName, dto.LastName, dto.IsActive);

        var updated = await _repository.UpdateAsync(user, cancellationToken);
        return MapToDto(updated);
    }

    public async Task<bool> DeleteUserAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _repository.DeleteAsync(id, cancellationToken);
        return result;
    }

    private static UserDto MapToDto(User user) => new(
        user.Id,
        user.Email,
        user.FirstName,
        user.LastName,
        user.Role.ToString(),
        user.CreatedAt,
        user.IsActive
    );
}
