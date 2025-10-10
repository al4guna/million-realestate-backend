using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Million.RealEstate.Domain.Entities;
using Million.RealEstate.Application.Interfaces;
using Million.RealEstate.Application.DTOs;
using Million.RealEstate.WebApi.Controllers;

namespace Million.RealEstate.Tests.Controllers
{
    [TestFixture]
    public class PropertiesControllerTests
    {
        private Mock<IPropertyRepository> _mockRepo;
        private PropertiesController _controller;

        [SetUp]
        public void Setup()
        {
            _mockRepo = new Mock<IPropertyRepository>();
            _controller = new PropertiesController(_mockRepo.Object);
        }

        [Test]
        public async Task GetProperties_ShouldReturnOk_WhenPropertiesExist()
        {
            // Arrange
            var properties = new List<PropertyListDto>
            {
                new PropertyListDto { IdProperty = Guid.NewGuid(), Name = "Villa Test", Price = 2500000m }
            };
            _mockRepo.Setup(r => r.GetFilteredAsync(null, null, null, null))
                     .ReturnsAsync(properties);

            // Act
            var result = await _controller.GetProperties(null, null, null, null);

            // Assert
            var ok = result.Result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.StatusCode, Is.EqualTo(200));
        }

        [Test]
        public async Task GetPropertyById_ShouldReturnNotFound_WhenPropertyDoesNotExist()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((PropertyDetailsDto?)null);

            // Act
            var result = await _controller.GetPropertyById(Guid.NewGuid());

            // Assert
            Assert.That(result.Result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task CreateProperty_ShouldReturnCreatedAt_WhenValidProperty()
        {
            // Arrange
            var newProperty = new PropertyDetailsDto
            {
                Name = "New Villa",
                Address = "Miami Beach",
                Price = 5000000m,
                IdOwner = Guid.NewGuid(),
                OwnerName = "Test Owner"
            };
            _mockRepo.Setup(r => r.CreateAsync(It.IsAny<Property>())).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.CreateProperty(newProperty);

            // Assert
            var created = result.Result as CreatedAtActionResult;
            Assert.That(created, Is.Not.Null);
            Assert.That(created!.StatusCode, Is.EqualTo(201));
        }
    }
}
