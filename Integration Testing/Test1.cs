using GOTG_ST10361648.Controllers;
using GOTG_ST10361648.Data;
using GOTG_ST10361648.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Integration_Testing
{
    [TestClass]
    public class DonationsController_Delete_Tests
    {
        private AppDbContext _context;
        private DonationsController _controller;

        [TestInitialize]
        public void Setup()
        {
            // Setup in-memory database
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);

            // Initialize controller
            _controller = new DonationsController(_context);
        }

        [TestMethod]
        public async Task Delete_IdIsNull_ReturnsNotFound()
        {
            // Act
            var result = await _controller.Delete(null);

            // Assert
            Assert.IsInstanceOfType(result, typeof(NotFoundResult), "Expected NotFound when id is null.");
        }

        [TestMethod]
        public async Task Delete_DonationNotFound_ReturnsNotFound()
        {
            // Act
            var result = await _controller.Delete(999); // ID not in DB

            // Assert
            Assert.IsInstanceOfType(result, typeof(NotFoundResult), "Expected NotFound when donation does not exist.");
        }

        
    }
}
