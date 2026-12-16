using Diplom.Infrastructure;
using System;

namespace Diplom.Model
{
    public class FileModel : BaseModel
    {
        public override Guid Id { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        //надо ещё понять чё там
    }
}
