using Diplom.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diplom.Model
{
    public class ApplicationModel : BaseModel
    {
        public override Guid Id { get; set; }
        public string FIO { get; set; }
        public string Email { get; set; }
        public string Date { get; set; }
        public string Phone { get; set; }
        public string Info { get; set; }
    }
}
