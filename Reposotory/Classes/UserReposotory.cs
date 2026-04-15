using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using pocker_server.model;
using pocker_server.Reposotory.Interfaces;

namespace pocker_server.Reposotory.Classes
{
    public class UserReposotory : IUser
    {
        private readonly AppDbContext _context;


        public UserReposotory(AppDbContext context)
        {
            _context = context;
        }
        public List<User> getAllusers()
        {
            var userData = _context.User.ToList();

            return userData;
        }
    }
}