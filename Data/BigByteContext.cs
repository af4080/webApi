using hmWevAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.IO;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace hmWevAPI.Data
{
    public class BigByteContext:DbContext
    {
        public BigByteContext(DbContextOptions<BigByteContext> options) : base(options) { }
        public DbSet<User> User => Set<User>();
        public DbSet<Category> Category => Set<Category>();
        public DbSet<Proudct> Proudct => Set<Proudct>();

        public DbSet<CategoryEnum> categoryEnums => Set<CategoryEnum>();

        public DbSet<Basket> Basket => Set<Basket>();
    }
}
