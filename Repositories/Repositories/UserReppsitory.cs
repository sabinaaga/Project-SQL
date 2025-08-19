using Domain.Models;
using Repositories.Repositories.Interfeices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Repositories
{
    public class UserReppsitory:BaseRepository<User>, IUserRepository
    {
    }
}
