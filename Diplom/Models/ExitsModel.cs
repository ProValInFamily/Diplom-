using Diplom.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diplom.Models
{
    public class ExitsModel : BaseModel
    {
        public override Guid Id { get; set; }
        public string BrigadeId { get; set; }
        public string ApplicationId { get; set; }
        public string Date { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Description { get; set; }

    }
}
