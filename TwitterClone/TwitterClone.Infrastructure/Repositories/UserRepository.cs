using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwitterClone.Application.Interfaces;
using TwitterClone.Domain.Entities;
using TwitterClone.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace TwitterClone.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {

        private readonly TwitterCloneDbContext? _context;


        public UserRepository(TwitterCloneDbContext? context)
        {
            _context = context;
        }

        private readonly List<User> _users = new List<User>();
        public User AddUser(User user)
        {
            //_users.Add(user);
            //return user;


            _context?.Users.Add(user);
            _context?.SaveChanges();

            return user;
        }


        public User UpdateUser(User user)
        {
            //_users.RemoveAll(u => u.Id == user.Id);
            //_users.Add(user);

            _context?.Users.Update(user);
            _context?.SaveChanges();
            return user;
        }

        public bool DeleteUser(User user)
        {
            //return _users.Remove(user);

            _context?.Users.Remove(user);
            _context?.SaveChanges();
            return true;
        }

        public User? GetUserById(Guid id)
        {
            var userQueryable = _context?.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                .Where(u => u.Id == id);

            var queryString = userQueryable?.ToQueryString(); // Get the SQL query string

            return userQueryable?.SingleOrDefault();

        }

        public List<User> GetUsers()
        {
            //return _users;
            return _context?.Users.ToList() ?? new List<User>();
        }

        public User? GetUserByEmail(string email)
        {
            var userQueryable = _context?.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                .Where(u => u.Email == email);

                var queryString = userQueryable?.ToQueryString(); // Get the SQL query string

            return userQueryable?.SingleOrDefault();
        }

        public void AddUserRole(UserRole userRole)
        {
            _context?.UserRoles.Add(userRole);
            _context?.SaveChanges();
        }

        public void RemoveUserRole(UserRole userRole)
        {
            _context?.UserRoles.Remove(userRole);
            _context?.SaveChanges();
        }
    }
}
