using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOS.Identity;

namespace ECommerce.Application.Services
{
    internal class AuthenticationService : IAuthenticationService
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;

        public AuthenticationService(IIdentityService identityService, ITokenService tokenService)
        {
            _identityService = identityService;
            _tokenService = tokenService;
        }

        public async Task<Result<bool>> CheckEmailExsistsAsync(string email, CancellationToken ct = default)
        {
            return await _identityService.EmailExistAsync(email, ct);
        }

        public async Task<Result<UserDto>> GetCurrentUserAsync(string email, CancellationToken ct = default)
        {
            var userRes = await _identityService.FindUserByEmailAsync(email, ct);
            var user = userRes.Data;


            return new UserDto()
            {
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = await GetToken(user.Id, user.Email, user.UserName)
            };

        }



        public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default)
        {
            //get user by email
            var userRes = await _identityService.FindUserByEmailAsync(loginDto.Email);
            if (!userRes.IsSuccess) return Result<UserDto>.Fail(userRes.Errors);
            //check password

            var passwordRes = await _identityService.CheckPasswordAsync(loginDto.Email, loginDto.Password);
            if (!passwordRes.IsSuccess) return Result<UserDto>.Fail(passwordRes.Errors);
            if (!passwordRes.Data) return Result<UserDto>.Fail(Error.Unauthorized("Invalid Email OR Password"));



            var user = userRes.Data;


            return new UserDto()
            {
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = await GetToken(user.Id, user.Email, user.UserName)
            };
        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default)
        {
            var userRes = await _identityService.CreateUserAsync(registerDto);
            if (!userRes.IsSuccess) return Result<UserDto>.Fail(userRes.Errors);


            var user = userRes.Data;
            return Result<UserDto>.Ok(new UserDto()
            {

                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = await GetToken(user.Id, user.Email, user.UserName)
            });


        }

        private async Task<string> GetToken(string userId, string email, string userName)
        {
            var roles = await _identityService.GetUserRolesAsync(email);
            var token = _tokenService.CreateToken(userId, email, userName, roles.Data);
            return token;
        }



        public async Task<Result<AddressDto>> GetUserAddressAsync(string email, CancellationToken ct = default)
        {
            return await _identityService.GetUserAddressByEmailAsync(email, ct);
        }

        public async Task<Result<AddressDto>> UpSertAddressAsync(string email, AddressDto addressDto, CancellationToken ct = default)
        {

            return await _identityService.UpdateOrInsertAddressAsync(email, addressDto, ct);
        }
    }
}
