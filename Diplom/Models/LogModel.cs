using Diplom.Infrastructure;
using System;

namespace Diplom.Model
{
    public class LogModel : BaseModel
    {
        public override Guid Id { get; set; }
        public string nameAction { get; set; }
        public string Des { get; set; }
        public DateTime Date { get; set; }
        public string User { get; set; }
        public string Result { get; set; }
    }
}
