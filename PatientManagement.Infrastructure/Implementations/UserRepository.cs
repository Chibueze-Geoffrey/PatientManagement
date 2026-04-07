using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PatientManagement.Domain.Models;
using PatientManagement.Infrastructure.Data;
using PatientManagement.Infrastructure.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientManagement.Infrastructure.Implementations
{
    public class UserRepository :Repository<User>, IUserRepository
    {
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _context;

        public UserRepository(IMapper mapper, ApplicationDbContext context): base(context) 
        {
            _mapper = mapper;
            _context = context;
        }

        public Task<IEnumerable<User>> GetAllActiveUsersAsync()
        {
            throw new NotImplementedException();
        }
        public Task<User> GetUsersIncludingDeletedAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task RestoreUserAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task SoftDeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
