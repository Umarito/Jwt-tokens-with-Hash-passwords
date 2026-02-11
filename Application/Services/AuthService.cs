using AutoMapper;
using BCrypt.Net;
using Microsoft.IdentityModel.Tokens;
using WebApi.DTOs;

public class AuthService(IUserRepository userRepository, IMapper mapper, IPasswordHasher passwordHasher,IJwtTokenService jwtTokenService) : IAuthService
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IMapper _mapper = mapper;
    private readonly IPasswordHasher _passwordHasher = passwordHasher;
    private readonly IJwtTokenService _jwtService = jwtTokenService;

    public async Task<string> RegisterAsync(RegisterDto dto)
    {
        var e = await _userRepository.GetByEmailAsync(dto.Email);

        if (e != null)
            throw new Exception("User already exists");

        var user = _mapper.Map<User>(dto);
        user.PasswordHash = _passwordHasher.Hash(dto.Password);

        await _userRepository.AddAsync(user);

        return _jwtService.CreateToken(user);
    }
    public async Task<string> LoginAsync(LoginDto dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email);

        if (user == null)
            throw new Exception("Invalid credentials");

        var isValid = _passwordHasher.Verify(dto.Password, user.PasswordHash);

        if (!isValid)
            throw new Exception("Invalid credentials");

        return _jwtService.CreateToken(user);
    }

}
