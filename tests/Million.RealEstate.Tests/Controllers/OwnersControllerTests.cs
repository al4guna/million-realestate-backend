using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using Million.RealEstate.Domain.Entities;
using Million.RealEstate.Application.Interfaces;
using Million.RealEstate.WebApi.Controllers;

namespace Million.RealEstate.Tests.Controllers
{
    [TestFixture]
    public class OwnersControllerTests
    {
        private Mock<IOwnerRepository> _mockRepo;
        private OwnersController _controller;

        [SetUp]
        public void Setup()
        {
            _mockRepo = new Mock<IOwnerRepository>();
            _controller = new OwnersController(_mockRepo.Object);
        }

        [Test]
        public async Task GetAll_ShouldReturnOk_WhenOwnersExist()
        {
            // Arrange
            var owners = new List<Owner>
            {
                new Owner { IdOwner = Guid.NewGuid(), Name = "Test Owner", Address = "123 Street" }
            };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(owners);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = result.Result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult!.StatusCode, Is.EqualTo(200));
        }

        [Test]
        public async Task GetById_ShouldReturnNotFound_WhenOwnerDoesNotExist()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Owner?)null);

            // Act
            var result = await _controller.GetById(Guid.NewGuid());

            // Assert
            Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
        }

        [Test]
        public async Task Create_ShouldReturnCreatedAt_WhenValidOwner()
        {
            // Arrange
            var newOwner = new Owner { Name = "John", Address = "Miami" };
            _mockRepo.Setup(r => r.AddAsync(It.IsAny<Owner>())).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Create(newOwner);

            // Assert
            var created = result as CreatedAtActionResult;
            Assert.That(created, Is.Not.Null);
            Assert.That(created!.StatusCode, Is.EqualTo(201));
        }
    }
}
