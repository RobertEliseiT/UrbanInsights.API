using Moq;
using Microsoft.Extensions.Logging;
using UrbanInsights.API.Services;
using UrbanInsights.API.Interfaces;
using UrbanInsights.API.Models;
using FluentValidation;
using UrbanInsights.API.DTOs;

namespace UrbanInsights.API.Tests.ServicesTests
{
    [TestFixture]
    public class CityServiceTests
    {
        private Mock<ICityRepository> _mockRepository = null!;
        private Mock<IValidator<CreateCityDto>> _mockCreateValidator = null!;
        private Mock<IValidator<UpdateCityDto>> _mockUpdateValidator = null!;
        private Mock<IExternalApiService> _mockExternalApi = null!;
        private Mock<ILogger<CityService>> _mockLogger = null!;
        private CityService _cityService = null!;

        [SetUp]
        public void Setup()
        {
            _mockRepository = new Mock<ICityRepository>();
            _mockCreateValidator = new Mock<IValidator<CreateCityDto>>();
            _mockUpdateValidator = new Mock<IValidator<UpdateCityDto>>();
            _mockExternalApi = new Mock<IExternalApiService>();
            _mockLogger = new Mock<ILogger<CityService>>();

            _cityService = new CityService(
                _mockRepository.Object,
                _mockCreateValidator.Object,
                _mockUpdateValidator.Object,
                _mockExternalApi.Object,
                _mockLogger.Object
            );
        }

        [Test]
        public async Task DeleteCityAsync_WhenCityExists_ShouldDeleteAndReturnTrue()
        {
            // Arrange
            var cityId = 1;
            var existingCity = new City
            {
                Id = cityId,
                Name = "Bucharest",
                Country = "Romania"
            };

            _mockRepository
                .Setup(r => r.GetByIdAsync(cityId))
                .ReturnsAsync(existingCity);

            _mockRepository
                .Setup(r => r.DeleteAsync(cityId))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _cityService.DeleteCityAsync(cityId);

            // Assert
            Assert.That(result, Is.True);
            _mockRepository.Verify(r => r.GetByIdAsync(cityId), Times.Once);
            _mockRepository.Verify(r => r.DeleteAsync(cityId), Times.Once);
        }

        [Test]
        public async Task DeleteCityAsync_WhenCityDoesNotExist_ShouldReturnFalse()
        {
            // Arrange
            var cityId = 999;

            _mockRepository
                .Setup(r => r.GetByIdAsync(cityId))
                .ReturnsAsync((City?)null);

            // Act
            var result = await _cityService.DeleteCityAsync(cityId);

            // Assert
            Assert.That(result, Is.False);
            _mockRepository.Verify(r => r.GetByIdAsync(cityId), Times.Once);
            _mockRepository.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
        }

        [Test]
        public void DeleteCityAsync_WhenRepositoryThrowsException_ShouldPropagateException()
        {
            // Arrange
            var cityId = 1;
            var existingCity = new City
            {
                Id = cityId,
                Name = "TestCity"
            };

            _mockRepository
                .Setup(r => r.GetByIdAsync(cityId))
                .ReturnsAsync(existingCity);

            _mockRepository
                .Setup(r => r.DeleteAsync(cityId))
                .ThrowsAsync(new Exception("Database error"));

            // Act & Assert
            var ex = Assert.ThrowsAsync<Exception>(
                async () => await _cityService.DeleteCityAsync(cityId)
            );

            Assert.That(ex.Message, Is.EqualTo("Database error"));

            _mockRepository.Verify(r => r.GetByIdAsync(cityId), Times.Once);
            _mockRepository.Verify(r => r.DeleteAsync(cityId), Times.Once);
        }
    }
}