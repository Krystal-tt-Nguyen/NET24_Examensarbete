using AutoMapper;
using examensarbete_km.application.Helpers;
using examensarbete_km.application.Interfaces;
using examensarbete_km.domain.Entities;
using examensarbete_km.shared.DTOs;

namespace examensarbete_km.application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUserValidator _userValidator;
    private readonly IMapper _mapper;

    public UserService(IUserRepository userRepository, IUserValidator userValidator, IMapper mapper)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _userValidator = userValidator ?? throw new ArgumentNullException(nameof(userValidator));
        this._mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    public ServiceResult<UserDto> RegisterNewUser(UserToCreateDto userToCreate)
    {
        var emailResult = _userValidator.DoesEmailExist(userToCreate.Email);

        if (!emailResult.Valid)
        {
            return ServiceResult<UserDto>.Fail(ServiceError.Conflict, emailResult.ErrorMessage);
        }

        var usernameResult = _userValidator.DoesUsernameExist(userToCreate.Username);

        if (!usernameResult.Valid)
        {
            return ServiceResult<UserDto>.Fail(ServiceError.Conflict, usernameResult.ErrorMessage);
        }

        var userEntity = _mapper.Map<User>(userToCreate);

        var createdUser = _userRepository.RegisterNewUser(userEntity);

        return ServiceResult<UserDto>.Ok(_mapper.Map<UserDto>(createdUser));

    }
}
