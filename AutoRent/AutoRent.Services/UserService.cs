using AutoRent.Common.Services.CryptoService;
using AutoRent.Model.Access;
using AutoRent.Model.Exceptions;
using AutoRent.Model.Requests;
using AutoRent.Model.Responses;
using AutoRent.Model.SearchObjects;
using AutoRent.Services.Database;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AutoRent.Services
{
    public class UserService : BaseCRUDService<User, UserResponse, UserSearch, UserInsertRequest, UserUpdateRequest>, IUserService
    {
        private readonly ICryptoService _cryptoService;
        private readonly IAuthenticatedUserAccessor _userAccessor;
        private readonly IValidator<ProfileUpdateRequest> _profileValidator;
        private readonly IValidator<UserPasswordChangeRequest> _passwordChangeValidator;
        private readonly IValidator<ForgotPasswordRequest> _forgotPasswordValidator;
        private readonly IValidator<ResetPasswordRequest> _resetPasswordValidator;
        private readonly IEmailDispatcher _emailDispatcher;

        public UserService(
            AutoRentDbContext dbContext,
            MapsterMapper.IMapper mapper,
            IValidator<UserInsertRequest> insertValidator,
            IValidator<UserUpdateRequest> updateValidator,
            IValidator<ProfileUpdateRequest> profileValidator,
            IValidator<UserPasswordChangeRequest> passwordChangeValidator,
            IValidator<ForgotPasswordRequest> forgotPasswordValidator,
            IValidator<ResetPasswordRequest> resetPasswordValidator,
            ICryptoService cryptoService,
            IAuthenticatedUserAccessor userAccessor,
            IEmailDispatcher emailDispatcher)
            : base(dbContext, mapper, insertValidator, updateValidator)
        {
            _cryptoService = cryptoService;
            _userAccessor = userAccessor;
            _profileValidator = profileValidator;
            _passwordChangeValidator = passwordChangeValidator;
            _forgotPasswordValidator = forgotPasswordValidator;
            _resetPasswordValidator = resetPasswordValidator;
            _emailDispatcher = emailDispatcher;
        }


        protected override IEnumerable<User> ApplyFilters(IEnumerable<User> query, UserSearch? search)
        {
            if (search != null)
            {
                if (!string.IsNullOrWhiteSpace(search.Email))
                {
                    query = query.Where(u => u.Email.Contains(search.Email, StringComparison.OrdinalIgnoreCase));
                }

                if (!string.IsNullOrWhiteSpace(search.Username))
                {
                    query = query.Where(u => u.Username.Contains(search.Username, StringComparison.OrdinalIgnoreCase));
                }

                if (!string.IsNullOrWhiteSpace(search.Name))
                {
                    query = query.Where(u => u.FirstName.Contains(search.Name, StringComparison.OrdinalIgnoreCase)
                                          || u.LastName.Contains(search.Name, StringComparison.OrdinalIgnoreCase));
                }

                if (search.IsActive.HasValue)
                {
                    query = query.Where(u => u.IsActive == search.IsActive.Value);
                }
            }

            return query;
        }

        protected override User MapInsertRequestToEntity(UserInsertRequest request)
        {
            var entity = base.MapInsertRequestToEntity(request);

            // Handle password hashing for User entity
            var salt = _cryptoService.GenerateSlat();
            entity.PasswordSalt = salt;
            entity.PasswordHash = _cryptoService.GenerateHash(request.Password, salt);

            return entity;
        }

        public override async Task<UserResponse> InsertAsync(UserInsertRequest request)
        {
            // let FluentValidation throw if the request isn't valid; the exception filter will
            // convert the resulting ValidationException into the standard error format.
            await _insertValidator.ValidateAndThrowAsync(request);

            // Check if email or username already exists
            if (await _dbContext.Users.AnyAsync(u => u.Email == request.Email))
            {
                throw new InvalidOperationException($"Email '{request.Email}' is already in use.");
            }

            if (await _dbContext.Users.AnyAsync(u => u.Username == request.Username))
            {
                throw new InvalidOperationException($"Username '{request.Username}' is already in use.");
            }

            var entity = MapInsertRequestToEntity(request);
            entity.CreatedAt = DateTime.UtcNow;

            _dbContext.Users.Add(entity);
            await _dbContext.SaveChangesAsync();

            var customerRole = await _dbContext.Roles.FirstOrDefaultAsync(r => r.Name == "Customer");
            if (customerRole == null)
            {
                throw new ClinetException("Customer role is not configured.");
            }

            _dbContext.UserRoles.Add(new UserRole
            {
                UserId = entity.Id,
                RoleId = customerRole.Id
            });
            await _dbContext.SaveChangesAsync();

            var response = _mapper.Map<UserResponse>(entity);
            response.Role = customerRole.Name;
            return response;
        }


        public override async Task<UserResponse> UpdateAsync(int id, UserUpdateRequest request)
        {
            await _updateValidator.ValidateAndThrowAsync(request);

            var entity = await _dbContext.Users.FindAsync(id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"User with id {id} not found.");
            }

            // Check if email or username already exists
            if (await _dbContext.Users.AnyAsync(u => u.Email == request.Email && u.Id != id))
            {
                throw new InvalidOperationException($"Email '{request.Email}' is already in use.");
            }

            if (await _dbContext.Users.AnyAsync(u => u.Username == request.Username && u.Id != id))
            {
                throw new InvalidOperationException($"Username '{request.Username}' is already in use.");
            }

            await EnsureCityExistsAsync(request.CityId);

            MapUpdateRequestToEntity(request, entity);

            _dbContext.Users.Update(entity);
            await _dbContext.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        public override async Task DeleteAsync(int id)
        {
            var entity = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (entity == null)
            {
                throw new KeyNotFoundException($"User with id {id} not found.");
            }

            _dbContext.Users.Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<UserSensitveResponse?> GetByUsernameAsync(string username)
        {
            var user = await _dbContext.Users
                .AsNoTracking()
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Username == username);

            UserSensitveResponse? response = null;

            if (user != null)
            {
                response = _mapper.Map<UserSensitveResponse>(user);
                response.Role = user.UserRoles.FirstOrDefault()?.Role.Name;
            }

            return response;
        }

        public async Task<UserResponse?> GetWithRoleByIdAsync(int id)
        {
            var user = await _dbContext.Users
               .AsNoTracking()
               .Include(u => u.UserRoles)
               .ThenInclude(ur => ur.Role)
               .FirstOrDefaultAsync(u => u.Id == id);

            UserResponse? response = null;

            if (user != null)
            {
                response = _mapper.Map<UserResponse>(user);
                response.Role = user.UserRoles.First().Role.Name;
            }

            return response;
        }

        public override async Task<PageResult<UserResponse>> GetAllAsync(UserSearch? search = null)
        {
            IEnumerable<User> query = await _dbContext.Users
                .AsNoTracking()
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .Include(u => u.City)
                .ToListAsync();

            query = ApplyFilters(query, search);

            int? totalCount = null;
            if (search?.IncludeTotalCount ?? false)
            {
                totalCount = query.Count();
            }

            if (search?.Page.HasValue == true)
            {
                query = query.Skip((search.Page.Value - 1) * (search.PageSize ?? 10));
            }

            if (search?.PageSize.HasValue == true)
            {
                query = query.Take(search.PageSize.Value);
            }

            return new PageResult<UserResponse>
            {
                Items = query.Select(MapUser).ToList(),
                TotalCount = totalCount
            };
        }

        public override async Task<UserResponse> GetByIdAsync(int id)
        {
            var user = await LoadUserAsync(id);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with id {id} not found.");
            }

            return MapUser(user);
        }

        public async Task<UserResponse> GetProfileAsync()
        {
            var user = await LoadUserAsync(RequireUserId());
            if (user == null)
            {
                throw new ClinetException("User was not found.");
            }

            return MapUser(user);
        }

        public async Task<UserResponse> UpdateProfileAsync(ProfileUpdateRequest request)
        {
            await _profileValidator.ValidateAndThrowAsync(request);

            var userId = RequireUserId();
            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                throw new ClinetException("User was not found.");
            }

            var email = request.Email.Trim();
            if (await _dbContext.Users.AnyAsync(u => u.Email == email && u.Id != userId))
            {
                throw new ClinetException("That email is already registered.");
            }

            await EnsureCityExistsAsync(request.CityId);

            user.FirstName = request.FirstName.Trim();
            user.LastName = request.LastName.Trim();
            user.Email = email;
            user.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim();
            user.CityId = request.CityId;
            if (request.ProfileImageBase64 != null)
            {
                user.ProfileImageBase64 = string.IsNullOrWhiteSpace(request.ProfileImageBase64)
                    ? null
                    : request.ProfileImageBase64;
            }

            await _dbContext.SaveChangesAsync();
            return await GetProfileAsync();
        }

        public async Task ChangePasswordAsync(UserPasswordChangeRequest request)
        {
            await _passwordChangeValidator.ValidateAndThrowAsync(request);

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == RequireUserId());
            if (user == null)
            {
                throw new ClinetException("User was not found.");
            }

            if (!_cryptoService.Verify(user.PasswordHash, user.PasswordSalt, request.Password))
            {
                throw new ClinetException("Current password is incorrect.");
            }

            await SetPasswordAsync(user, request.NewPassword);
        }

        public async Task<PasswordResetRequestResponse> RequestPasswordResetAsync(ForgotPasswordRequest request)
        {
            await _forgotPasswordValidator.ValidateAndThrowAsync(request);

            var response = new PasswordResetRequestResponse
            {
                Message = "If the email is registered, a reset email was sent."
            };

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email.Trim());
            if (user == null || !user.IsActive)
            {
                return response;
            }

            var unusedTokens = await _dbContext.PasswordResetTokens
                .Where(t => t.UserId == user.Id && t.UsedAt == null)
                .ToListAsync();
            foreach (var unusedToken in unusedTokens)
            {
                unusedToken.UsedAt = DateTime.UtcNow;
            }

            var resetToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            _dbContext.PasswordResetTokens.Add(new PasswordResetToken
            {
                UserId = user.Id,
                TokenHash = HashResetToken(resetToken),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(30)
            });
            await _dbContext.SaveChangesAsync();

            await _emailDispatcher.SendAsync(
                user.Email,
                "AutoRent password reset",
                $"Hello {user.FirstName},{Environment.NewLine}{Environment.NewLine}Use this reset token to set a new password:{Environment.NewLine}{resetToken}{Environment.NewLine}{Environment.NewLine}The token expires in 30 minutes.");

            return response;
        }

        public async Task ResetPasswordAsync(ResetPasswordRequest request)
        {
            await _resetPasswordValidator.ValidateAndThrowAsync(request);

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email.Trim());
            var tokenHash = HashResetToken(request.ResetToken.Trim());
            var token = user == null
                ? null
                : await _dbContext.PasswordResetTokens
                    .Where(t => t.UserId == user.Id && t.TokenHash == tokenHash && t.UsedAt == null)
                    .OrderByDescending(t => t.CreatedAt)
                    .FirstOrDefaultAsync();

            if (user == null || token == null || token.ExpiresAt < DateTime.UtcNow)
            {
                throw new ClinetException("The reset token is invalid or has expired.");
            }

            token.UsedAt = DateTime.UtcNow;
            await SetPasswordAsync(user, request.NewPassword);
        }

        private async Task SetPasswordAsync(User user, string newPassword)
        {
            user.PasswordSalt = _cryptoService.GenerateSlat();
            user.PasswordHash = _cryptoService.GenerateHash(newPassword, user.PasswordSalt);
            user.TokenVersion++;

            var refreshTokens = await _dbContext.RefreshTokens
                .Where(t => t.UserId == user.Id)
                .ToListAsync();
            _dbContext.RefreshTokens.RemoveRange(refreshTokens);

            await _dbContext.SaveChangesAsync();
        }

        private async Task EnsureCityExistsAsync(int? cityId)
        {
            if (!cityId.HasValue)
            {
                return;
            }

            var cityExists = await _dbContext.Cities.AnyAsync(c => c.Id == cityId.Value && c.IsActive);
            if (!cityExists)
            {
                throw new ClinetException("Select a city from the list.");
            }
        }

        private int RequireUserId()
        {
            var userId = _userAccessor.GetUserId();
            if (!userId.HasValue)
            {
                throw new ClinetException("User is not authenticated.");
            }

            return userId.Value;
        }

        private async Task<User?> LoadUserAsync(int id)
        {
            return await _dbContext.Users
                .AsNoTracking()
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .Include(u => u.City)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        private static UserResponse MapUser(User user)
        {
            return new UserResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Username = user.Username,
                Role = user.UserRoles.FirstOrDefault()?.Role.Name ?? string.Empty,
                TokenVersion = user.TokenVersion,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt,
                PhoneNumber = user.PhoneNumber,
                CityId = user.CityId,
                CityName = user.City?.Name,
                ProfileImageBase64 = user.ProfileImageBase64
            };
        }

        private static string HashResetToken(string token)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
            return Convert.ToBase64String(bytes);
        }
    }
}
