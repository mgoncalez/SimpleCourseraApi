using SimpleCourseraApi.Models;

namespace SimpleCourseraApi.Services
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task<User> CreateUserAsync(CreateUserDto createUserDto);
        Task<User?> UpdateUserAsync(int id, UpdateUserDto updateUserDto);
        Task<bool> DeleteUserAsync(int id);
    }

    public class UserService : IUserService
    {
        private readonly List<User> _users;
        private int _nextId = 1;

        public UserService()
        {
            // Initialize with some sample data
            _users = new List<User>
            {
                new User
                {
                    Id = _nextId++,
                    Name = "John Doe",
                    Email = "john.doe@example.com",
                    Age = 30,
                    CreatedAt = DateTime.UtcNow.AddDays(-10),
                    UpdatedAt = DateTime.UtcNow.AddDays(-10)
                },
                new User
                {
                    Id = _nextId++,
                    Name = "Jane Smith",
                    Email = "jane.smith@example.com",
                    Age = 25,
                    CreatedAt = DateTime.UtcNow.AddDays(-5),
                    UpdatedAt = DateTime.UtcNow.AddDays(-5)
                }
            };
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await Task.FromResult(_users.ToList());
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            return await Task.FromResult(user);
        }

        public async Task<User> CreateUserAsync(CreateUserDto createUserDto)
        {
            // Check if email already exists
            if (_users.Any(u => u.Email.Equals(createUserDto.Email, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException("A user with this email already exists");
            }

            var user = new User
            {
                Id = _nextId++,
                Name = createUserDto.Name,
                Email = createUserDto.Email,
                Age = createUserDto.Age,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _users.Add(user);
            return await Task.FromResult(user);
        }

        public async Task<User?> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return await Task.FromResult<User?>(null);
            }

            // Check if email already exists for another user
            if (_users.Any(u => u.Id != id && u.Email.Equals(updateUserDto.Email, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException("A user with this email already exists");
            }

            user.Name = updateUserDto.Name;
            user.Email = updateUserDto.Email;
            user.Age = updateUserDto.Age;
            user.UpdatedAt = DateTime.UtcNow;

            return await Task.FromResult(user);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return await Task.FromResult(false);
            }

            _users.Remove(user);
            return await Task.FromResult(true);
        }
    }
}