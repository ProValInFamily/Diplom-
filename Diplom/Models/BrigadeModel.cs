using Diplom.Base;
using Diplom.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diplom.Models
{
    public class BrigadeModel : BaseModel
    {
        public override Guid Id { get; set; }
        public string FirstFIO { get; set; }
        public int IsEmployees1 { get; set; }
        public string SecondFIO { get; set; }
        public int IsEmployees2 { get; set; }
        public string ThirdFIO { get; set; }
        public int IsEmployees3 { get; set; }
        public string FourthFIO { get; set; }
        public int IsEmployees4 { get; set; }
        public string FifthFIO { get; set; }
        public int IsEmployees5 { get; set; }
        public string SixhFIO { get; set; }
        public int IsEmployees6 { get; set; }
        public string SeventhFIO { get; set; }
        public int IsEmployees7 { get; set; }
        public string EigthFIO { get; set; }
        public int IsEmployees8 { get; set; }
        public string NinthFIO { get; set; }
        public int IsEmployees9 { get; set; }
        public string TenthFIO { get; set; }
        public int IsEmployees10 { get; set; }
    }
}
