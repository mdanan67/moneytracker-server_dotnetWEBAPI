using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using pocker_server.model;

namespace pocker_server.Reposotory.Interfaces
{
    public interface IUser
    {
        public List<User> getAllusers();
    }
}