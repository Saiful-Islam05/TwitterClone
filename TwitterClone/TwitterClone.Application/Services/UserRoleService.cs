using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

        public SetRolesResult SetRoles(Guid userId, IEnumerable<string> roleNames, Guid? actorId = null)
        {
            var user = _userRepository.GetUserById(userId);
            if (user == null)
            {
                return SetRolesResult.NotFound();
            }

            var requested = roleNames
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Select(n => n.Trim())
                .Distinct()
                .ToList();

            if (requested.Count == 0)
            {
                return SetRolesResult.Invalid("At least one role is required.");
            }

            if (user.UserRoles.Any(ur => ur.Role?.Name == RoleNames.SuperAdmin))
            {
                return SetRolesResult.NotAllowed("A SuperAdmin's roles cannot be changed.");
            }

            var roles = new List<Role>();
            foreach (var name in requested)
            {
                if (name == RoleNames.SuperAdmin)
                {
                    return SetRolesResult.NotAllowed("SuperAdmin cannot be assigned.");
                }

                var role = _roleRepository.GetRoleByName(name);
                if (role == null)
                {
                    return SetRolesResult.Invalid($"Role '{name}' does not exist.");
                }

                roles.Add(role);
            }

            var toRemove = user.UserRoles
                .Where(ur => roles.All(r => r.Id != ur.RoleId))
                .ToList();

            var toAdd = roles
                .Where(r => user.UserRoles.All(ur => ur.RoleId != r.Id))
                .ToList();

            foreach (var userRole in toRemove)
            {
                _userRepository.RemoveUserRole(userRole);
            }

            foreach (var role in toAdd)
            {
                _userRepository.AddUserRole(new UserRole(actorId ?? user.Id)
                {
                    UserId = user.Id,
                    RoleId = role.Id
                });
            }

            var updated = _userRepository.GetUserById(userId)!;
            return SetRolesResult.Ok(updated.ToDto());
        }
    }
}
