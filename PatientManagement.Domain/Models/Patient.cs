using Microsoft.AspNetCore.Identity;
using PatientManagement.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatientManagement.Domain.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
        public int? UserId {  get; set; }
        public User? User { get; set; }  
        public PatientStatus Status { get; set; }

    }
}
