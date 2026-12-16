using Diplom.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diplom.Models
{
    public class ProfileModel : BaseModel
    {
        public override Guid Id { get; set; }
        public string Name { get; set; }
        public string FirstName { get; set; }
        public string Email { get; set; }
        public int Experience { get; set; }
        public int Salary { get; set; }
        public string Division { get; set; }
        public string NumberPhone { get; set; }
        public Guid UserId { get; set; }
        public DateTime DateOfEmployment { get; set; }

    }
}
