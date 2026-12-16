using System;
using Diplom.Infrastructure;

namespace Diplom.Models
{
    public class EmployeesModel : BaseModel
    {
        public override Guid Id { get; set; }
        public string FIO { get; set; }
        public string Division { get; set; }
        public string DateOfEmployment { get; set; }
        public string WorkExperience { get; set; }
        public string Phone { get; set; }
        public string Salary { get; set; }
    }
}
