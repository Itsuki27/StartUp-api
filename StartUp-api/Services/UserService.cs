using StartUp_api.Services.Interfaces;
using StartUp_api.DTOs.Users;
using StartUp_api.Repositories.Interfaces;
using StartUp_api.Models;

namespace StartUp_api.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // Get all users
        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(x => MapToDto(x));
        }

        // Get user by ID
        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return null;
            }

            return MapToDto(user);
        }

        // Register new user
        public async Task<UserDto> RegisterAsync(RegisterDto dto)
        {
            // Check if email already exists
            var exists = await _userRepository.UserExistsAsync(dto.EmailAddress);

            if (exists)
                throw new Exception("Email Address already exists");

            // Hash the password
            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                EmailAddress = dto.EmailAddress,
                PhoneNumber = dto.PhoneNumber,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepository.CreateAsync(user);
            return MapToDto(createdUser);
        }

        // Login user
        public async Task<string> LoginAsync(LoginDto dto)
        {
            // Check if user exists
            var user = await _userRepository.GetByEmailAsync(dto.EmailAddress);
            if (user == null)
                throw new Exception("Invalid email or password");

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new Exception("Invalid email or password");

            // Return success (JWT token will be added later)
            return "Login successful";
        }

        // Update user
        public async Task<UserDto> UpdateAsync(int id, UpdateUserDto dto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new Exception("User not found");

            // Only update fields that are provided
            if (dto.FirstName != null) user.FirstName = dto.FirstName;
            if (dto.LastName != null) user.LastName = dto.LastName;
            if (dto.PhoneNumber != null) user.PhoneNumber = dto.PhoneNumber;

            var updated = await _userRepository.UpdateAsync(user);
            return MapToDto(updated);
        }

        // Delete user
        public async Task<bool> DeleteAsync(int id)
        {
            var exists = await _userRepository.GetByIdAsync(id);
            if (exists == null)
                throw new Exception("User not found");

            return await _userRepository.DeleteAsync(id);
        }

        // Change password
        public async Task<bool> ChangePasswordAsync(int id, ChangePasswordDto dto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                throw new Exception("User not found");

            // Verify current password
            if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
                throw new Exception("Current password is incorrect");

            // Hash new password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _userRepository.UpdateAsync(user);
            return true;
        }


        // Map User to UserDto
        private UserDto MapToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                EmailAddress = user.EmailAddress,
                PhoneNumber = user.PhoneNumber,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };
        }
    }
}
