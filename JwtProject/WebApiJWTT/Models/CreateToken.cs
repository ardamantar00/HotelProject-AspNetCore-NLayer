using System.Text;

namespace WebApiJWTT.Models
{
    public class CreateToken
    {
        public void TokenCreate()
        {
            var bytes = Encoding.UTF8.GetBytes("aspnetcoreapi");
        }
    }
}
