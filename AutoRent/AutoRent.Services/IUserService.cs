using AutoRent.Model.Access;
using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;

namespace AutoRent.Services
{
    public interface IUserService : IBaseCRUDService<UserResponse, UserSearch, UserInsertRequest, UserUpdateRequest>
    {
        Task<UserSensitveResponse?> GetByUsernameAsync(string username);
        Task<UserResponse?> GetWithRoleByIdAsync(int id);
        Task<UserResponse> GetProfileAsync();
        Task<UserResponse> UpdateProfileAsync(ProfileUpdateRequest request);
        Task ChangePasswordAsync(UserPasswordChangeRequest request);
        Task<PasswordResetRequestResponse> RequestPasswordResetAsync(ForgotPasswordRequest request, bool includeResetToken);
        Task ResetPasswordAsync(ResetPasswordRequest request);
    }
}
