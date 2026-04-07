using PatientManagement.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientManagement.Domain.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email {  get; set; }
        public string PasswordHash { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Status { get; set; }
        public int Age { get; set; }
        public Role Role { get; set; }
    }
}
