// Erica Cristina Silva Chagas
using AcademiaDoZe.Infrastructure.Repositories;

namespace AcademiaDoZe.Infrastructure.Tests
{
    public class LogradouroInfrastructureTests : TestBase
    {
        [Fact]
        public async Task Logradouro_ObterPorId_Existente()
        {
            var repo = new LogradouroRepository(ConnectionString, DatabaseType);
            var logradouro = await repo.ObterPorId(1); // assumindo seed
            Assert.NotNull(logradouro);
        }

        [Fact]
        public async Task Logradouro_ObterTodos()
        {
            var repo = new LogradouroRepository(ConnectionString, DatabaseType);
            var lista = await repo.ObterTodos();
            Assert.NotNull(lista);
        }
    }
}
