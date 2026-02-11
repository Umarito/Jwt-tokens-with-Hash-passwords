using WebApi.DTOs;

public interface IUserService
{
    Task<Response<string>> AddUserAsync(UserInsertDto UserInsertDto);
    Task<Response<UserGetDto>> GetUserByIdAsync(int UserId);
    Task<Response<UserGetDto>> GetUserByEmailAsync(string Email);
    Task<PagedResult<UserGetDto>> GetAllUsersAsync(UserFilter filter, PagedQuery query);
    Task<Response<string>> DeleteAsync(int UserId);
    Task<Response<string>> UpdateAsync(int UserId,UserUpdateDto UserUpdateDto);
    Task<List<UserGetAsWaiterDto>> GetAllOrdersOfWaiterByIdAsync(int WaiterId);
}