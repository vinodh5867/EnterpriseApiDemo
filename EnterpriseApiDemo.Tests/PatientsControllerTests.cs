using EnterpriseApiDemo.Controllers;
using EnterpriseApiDemo.Models;
using EnterpriseApiDemo.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace EnterpriseApiDemo.Tests;

public class PatientsControllerTests
{
    private readonly Mock<IPatientService> _mockPatientService;
    private readonly PatientsController _controller;

    public PatientsControllerTests()
    {
        _mockPatientService = new Mock<IPatientService>();
        _controller = new PatientsController(_mockPatientService.Object);
    }

    [Fact]
    public async Task CreatePatient_WithValidRequest_ReturnsCreatedAtAction()
    {
        // Arrange
        var request = new CreatePatientRequest
        {
            FullName = "Arun Kumar",
            DiagnosisCode = "E11.9"
        };
        var expectedResponse = new PatientResponse(1, "Arun Kumar", "E11.9");

        _mockPatientService
            .Setup(s => s.CreateAsync(request))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.CreatePatient(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var actualPatient = Assert.IsType<PatientResponse>(createdResult.Value);
        Assert.Equal(1, actualPatient.Id);
        Assert.Equal("Arun Kumar", actualPatient.FullName);
    }
}
