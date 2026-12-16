using Diplom.Infrastructure;
using System;

namespace Diplom.Model
{
    public class CustomersModel : BaseModel
    {
        public override Guid Id { get; set; }
        public string Surname { get; set; }
        public string Name { get; set; }
        public string Patronymic { get; set; }
        public string Phone { get; set; }
        public string Adress { get; set; }
    }
}
