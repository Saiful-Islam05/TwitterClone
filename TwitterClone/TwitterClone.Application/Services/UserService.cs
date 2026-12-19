using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Mappings;
using TwitterClone.Domain.Constants;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IRoleRepository _roleRepository;

        public UserService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IRoleRepository roleRepository)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _roleRepository = roleRepository;
        }

        public UserDto? CreateUser(CreateUserDto createUserDto)
        {
            if (string.IsNullOrWhiteSpace(createUserDto.FirstName) ||
               string.IsNullOrWhiteSpace(createUserDto.LastName) ||
               string.IsNullOrWhiteSpace(createUserDto.Email))
            {
                return null;
            }

            var existingUser = _userRepository.GetUserByEmail(createUserDto.Email);

            if (existingUser != null)
            {
                return null;
            }

            var user = new User()
            {
                FirstName = createUserDto.FirstName.Trim(),
                LastName = createUserDto.LastName.Trim(),
                Username = createUserDto.Username.Trim(),
                Email = createUserDto.Email.Trim(),
                PasswordHash = _passwordHasher.Hash(createUserDto.ToDto(), createUserDto.Password),
               
            };

            // Every new account starts as a normal user. Nobody picks their own role at sign-up.
            var userRole = _roleRepository.GetRoleByName(RoleNames.User)
                ?? throw new InvalidOperationException($"The '{RoleNames.User}' role is missing. Did you run the migration?");

            user.UserRoles.Add(new UserRole(Guid.NewGuid()) { Role = userRole });

            var createdUser = _userRepository.AddUser(user);
           
            return createdUser.ToDto();
        }

     

        public UserDto? GetUserById(Guid id)
        {
            var user = _userRepository.GetUserById(id);

            return user?.ToDto();
        }

        public List<UserDto> GetUsers()
        {
            return _userRepository.GetUsers()
                .OrderBy(u => u.CreatedAt)
                .Select(u => u.ToDto())
                .ToList();
        }

        public UserDto? UpdateUser(Guid id, UpdateUserDto updateUserDto)
        {
            var user = _userRepository.GetUserById(id);

            if (user == null)
            {
                return null;
            }

            user.FirstName = updateUserDto.FirstName.Trim();
            user.LastName = updateUserDto.LastName.Trim();
            user.Username = updateUserDto.Username.Trim();
            user.Bio = updateUserDto.Bio.Trim();
            user.AvatarUrl = updateUserDto.AvatarUrl?.Trim();
            user.MarkAsModified();

            _userRepository.UpdateUser(user);

            return user.ToDto();
        }

        public UserDto? UpdateUserPhoneNumber(Guid id, string phoneNumber)
        {
            var user = _userRepository.GetUserById(id);

            if (user == null)
            {
                return null;
            }

            user.PhoneNumber = phoneNumber.Trim();
            user.MarkAsModified();

            _userRepository.UpdateUser(user);

            return user.ToDto();
        }
    }
}