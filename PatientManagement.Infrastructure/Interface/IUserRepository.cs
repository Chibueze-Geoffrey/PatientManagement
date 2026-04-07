using PatientManagement.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientManagement.Infrastructure.Interface
{
    public interface IUserRepository:IRepository<User>
    {
        Task<IEnumerable<User>> GetAllActiveUsersAsync();
        Task SoftDeleteAsync(int id);
        Task<User> GetUsersIncludingDeletedAsync(int id);
        Task RestoreUserAsync(int id);
    }
}
