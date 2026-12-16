using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Diplom.Infrastructure;

namespace Diplom.Models
{
    public class ClientsModel : BaseModel
    {
        public override Guid Id { get; set; }
        public string FIO { get; set; }
        public string Phone { get; set; }
        public string Adress { get; set; }
    }
}
