using Diplom.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diplom.Models
{
    public class AcceptsModel : BaseModel
    {
        public override Guid Id { get; set; }
        public string Accepts { get; set; }
        public DateTime Date { get; set; }
    }
}
