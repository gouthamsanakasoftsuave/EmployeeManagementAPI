
using EmployeeManagementAPI.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementAPI.Tests.Helpers
{
    public class TestDbContextFactory : IDisposable
    {
        private readonly SqliteConnection _connection;

        public TestDbContextFactory()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            _connection.Open();
        }

        public ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_connection)
                .Options;

            var context = new ApplicationDbContext(options);

            context.Database.EnsureCreated();

            return context;
        }

        public void Dispose()
        {
            _connection.Dispose();
        }
    }
}
