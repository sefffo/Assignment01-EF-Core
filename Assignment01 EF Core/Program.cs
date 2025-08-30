using Assignment01_EF_Core.Context;
using Microsoft.EntityFrameworkCore;

namespace Assignment01_EF_Core
{
    internal class Program 
    {
        static void Main(string[] args)
        {
            using ITIDbContext iTIDbContext = new ITIDbContext(); //unmanged Code
            //iTIDbContext.Database.GetPendingMigrations();//in production

        }
    }
}
