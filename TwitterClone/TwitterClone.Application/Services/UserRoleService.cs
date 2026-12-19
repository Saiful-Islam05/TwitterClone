using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Mappings;
using TwitterClone.Domain.Constants;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Application.Services
{
    public class UserRoleService : IUserRoleService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;

        public UserRoleService(IUserRepository userRepository, IRoleRepository roleRepository)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
        }

        public SetRolesResult SetRoles(Guid actorId, bool actorIsSuperAdmin, Guid userId, List<string> roleNames)
        {
            
            if (actorId == userId)
            {
                return SetRolesResult.NotAllowed("Users cannot change their own roles.");
            }

            var user = _userRepository.GetUserById(userId);

            if (user is null)
            {
                return SetRolesResult.NotFound();
            }

            var current = user.UserRoles.Select(ur => ur.Role.Name).ToHashSet();

            
            if (current.Contains(RoleNames.SuperAdmin))
            {
                return SetRolesResult.NotAllowed("The super admin's roles are set in configuration.");
            }

            
            if (current.Contains(RoleNames.Admin) && !actorIsSuperAdmin)
            {
                return SetRolesResult.NotAllowed("Only the super admin can change an admin's roles.");
            }

            
            var rolesByName = _roleRepository.GetRoles().ToDictionary(r => r.Name, StringComparer.OrdinalIgnoreCase);

            var requested = roleNames
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim())
                .Append(RoleNames.User) // Rule 5
                .ToList();

            var unknown = requested.FirstOrDefault(name => !rolesByName.ContainsKey(name));
            if (unknown is not null)
            {
                return SetRolesResult.Invalid($"Unknown role '{unknown}'.");
            }

            var wanted = requested.Select(name => rolesByName[name].Name).ToHashSet();

         
            if (wanted.Contains(RoleNames.SuperAdmin))
            {
                return SetRolesResult.NotAllowed("The SuperAdmin role is set in configuration only.");
            }

            
            if (wanted.Contains(RoleNames.Admin) && !actorIsSuperAdmin)
            {
                return SetRolesResult.NotAllowed("Only the super admin can grant the Admin role.");
            }

            foreach (var userRole in user.UserRoles.Where(ur => !wanted.Contains(ur.Role.Name)).ToList())
            {
                _userRepository.RemoveUserRole(userRole);
            }

            foreach (var name in wanted.Where(name => !current.Contains(name)))
            {
                _userRepository.AddUserRole(new UserRole(Guid.NewGuid()) { UserId = user.Id, RoleId = rolesByName[name].Id });
            }

            
            return SetRolesResult.Ok(_userRepository.GetUserById(userId)!.ToDto());
        }
    }
}