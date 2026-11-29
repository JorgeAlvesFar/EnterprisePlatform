using EnterprisePlatform.Application.Abstractions.Repositories;
using EnterprisePlatform.Application.Abstractions.Services;
using EnterprisePlatform.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EnterprisePlatform.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository repository, ILogger<UserService> logger)
    {
        _userRepository = repository;
        _logger = logger;
    }

    public User? GetById(long id)
    {
        _logger.LogDebug("[User.GetById] id={Id}", id);
        return _userRepository.GetById(id);
    }
}
