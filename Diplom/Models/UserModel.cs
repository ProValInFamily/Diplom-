using Diplom.Infrastructure;
using System;


namespace Diplom.Model
{
    public class UserModel : BaseModel
    {
        public override Guid Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Position { get; set; }     

    }
}
