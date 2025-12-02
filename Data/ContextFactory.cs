using Microsoft.EntityFrameworkCore;

namespace hmWevAPI.Data
{
    public class ContextFactory
    {
        private const string ConnectionString= "Server=DESKTOP-SVITPH4;DataBase=329228977_bigByte;Integrated Security=SSPI;" +
            "Persist Security Info=False;TrustServerCertificate=True";

        public static BigByteContext CreateContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<BigByteContext>();
            optionsBuilder.UseSqlServer(ConnectionString);
            return new BigByteContext(optionsBuilder.Options);
        }

    }
}
