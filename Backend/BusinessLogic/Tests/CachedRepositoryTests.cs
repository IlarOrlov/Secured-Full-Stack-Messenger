using Moq;
using Xunit;
using BusinessLogic.Caching;
using BusinessLogic.Interfaces;
using DataAccess.Repositories;

namespace BusinessLogic.Tests
{
    public class CachedRepositoryTests
    {
        public class DummyEntity
        {
            public int Id { get; set; }
            public string? Name { get; set; }
        }

        private readonly Mock<IRepository<DummyEntity>> innerRepoMock = new();
        private readonly Mock<ICacheService> cacheMock = new();

        private readonly CachedRepository<DummyEntity> sut;

        public CachedRepositoryTests()
        {
            sut = new CachedRepository<DummyEntity>(innerRepoMock.Object, cacheMock.Object);
        }

        [Fact]
        public async Task GetAsync_Returns_FromCache_WhenPresent()
        {
            var cachedEntity = new DummyEntity { Id = 1, Name = "Cached" };
            cacheMock.Setup(c => c.Get<DummyEntity>("DummyEntity_Get_1"))
                      .Returns(cachedEntity);

            var result = await sut.GetAsync(1);

            Assert.Equal("Cached", result?.Name);
            innerRepoMock.Verify(r => r.GetAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetAsync_CallsInnerRepo_AndCaches_WhenNotInCache()
        {
            var dbEntity = new DummyEntity { Id = 1, Name = "FromDb" };
            cacheMock.Setup(c => c.Get<DummyEntity>("DummyEntity_Get_1"))
                      .Returns((DummyEntity?)null);
            innerRepoMock.Setup(r => r.GetAsync(1)).ReturnsAsync(dbEntity);

            var result = await sut.GetAsync(1);

            Assert.Equal("FromDb", result?.Name);
            cacheMock.Verify(c => c.Set("DummyEntity_Get_1", dbEntity, null), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsFromCache_WhenPresent()
        {
            var cachedList = new List<DummyEntity> { new() { Id = 1 } };
            cacheMock.Setup(c => c.Get<IEnumerable<DummyEntity>>("DummyEntity_GetAll"))
                      .Returns(cachedList);

            var result = await sut.GetAllAsync();

            Assert.Single(result);
            innerRepoMock.Verify(r => r.GetAllAsync(), Times.Never);
        }

        [Fact]
        public async Task AddAsync_DelegatesToInnerRepo_AndInvalidatesCache()
        {
            var entity = new DummyEntity { Id = 5 };

            await sut.AddAsync(entity);

            innerRepoMock.Verify(r => r.AddAsync(entity), Times.Once);
            cacheMock.Verify(c => c.Remove("DummyEntity_GetAll"), Times.Once);
        }

        [Fact]
        public void Remove_RemovesEntityFromCacheAndInnerRepo()
        {
            var entity = new DummyEntity { Id = 10 };

            sut.Remove(entity);

            cacheMock.Verify(c => c.Remove("DummyEntity_Get_10"), Times.Once);
            cacheMock.Verify(c => c.Remove("DummyEntity_GetAll"), Times.Once);
            innerRepoMock.Verify(r => r.Remove(entity), Times.Once);
        }

        [Fact]
        public void Update_RemovesEntityFromCacheAndCallsUpdate()
        {
            var entity = new DummyEntity { Id = 42 };

            sut.Update(entity);

            cacheMock.Verify(c => c.Remove("DummyEntity_Get_42"), Times.Once);
            innerRepoMock.Verify(r => r.Update(entity), Times.Once);
        }
    }
}