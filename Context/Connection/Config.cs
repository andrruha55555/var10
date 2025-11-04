using Microsoft.EntityFrameworkCore;
namespace ekz.Context.Connection 
{
    public class Config
    {
        public static readonly string connect = "server=localhost; database=ekz; port=3306; uid=root";
        public static MySqlServerVersion version = new MySqlServerVersion(new Version(8, 0, 11));
    }
}
