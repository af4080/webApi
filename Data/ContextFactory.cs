using Microsoft.EntityFrameworkCore;

namespace hmWevAPI.Data
{
    public class ContextFactory
    {
        private const string ConnectionString= "Server=srv2\\pupils;DataBase=329228977_bigByte1;Integrated Security=SSPI;" +
            "Persist Security Info=False;TrustServerCertificate=True";

        public static BigByteContext CreateContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<BigByteContext>();
            optionsBuilder.UseSqlServer(ConnectionString);
            return new BigByteContext(optionsBuilder.Options);
        }

    }
}
