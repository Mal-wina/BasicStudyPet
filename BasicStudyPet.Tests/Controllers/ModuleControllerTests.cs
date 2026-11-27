using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NSubstitute;
using BasicStudyPet.Controllers;
using BasicStudyPet.DAL.Repositories;
using BasicStudyPet.Models;


namespace BasicStudyPet.Tests.Controllers;

public class ModuleControllerTests
{


    [Fact]
    public async Task Details_WhenModuleExists_ReturnsViewResultWithModule()
    {

        //Arrange
        var mockModuleRepository = Substitute.For<IModuleRepository>();
        var mockLogger = Substitute.For<ILogger<ModuleController>>();
        var mockTaskAttemptLogRepository = Substitute.For<ITaskAttemptLogRepository>();

        var testModule = new Module
        {
            Id = 1,
            Name = "React",
            Description = "Learn react"
        };

        mockModuleRepository.GetModuleWithTasksByIdAsync(1).Returns(testModule);
        var moduleController = new ModuleController(mockModuleRepository, mockTaskAttemptLogRepository, mockLogger);

        //Act
        var result = await moduleController.Details(1);


        //Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<Module>(viewResult.ViewData.Model);
        Assert.Equal(testModule, model);

    }

    [Fact]
    public async Task Details_WhenModuleNotFound_ReturnsNotFound()
    {

        //Arrange
        var mockModuleRepository = Substitute.For<IModuleRepository>();
        var mockLogger = Substitute.For<ILogger<ModuleController>>();
        var mockTaskAttemptLogRepository = Substitute.For<ITaskAttemptLogRepository>();

        mockModuleRepository.GetModuleWithTasksByIdAsync(50).Returns((Module?)null);
        var moduleController = new ModuleController(mockModuleRepository, mockTaskAttemptLogRepository, mockLogger);

        //Act
        var result = await moduleController.Details(50);


        //Assert
        Assert.IsType<NotFoundResult>(result);
    }


    [Fact]
    public async Task Create_WhenModuleIsValid_RedirectsToDetails()
    {

        //Arrange
        var testModule = new Module
        {
            Id = 1,
            Name = "React",
            Description = "Learn react"
        };
        var mockModuleRepository = Substitute.For<IModuleRepository>();
        var mockLogger = Substitute.For<ILogger<ModuleController>>();
        var mockTaskAttemptLogRepository = Substitute.For<ITaskAttemptLogRepository>();

        mockModuleRepository.CountAsync().Returns(3);
        mockModuleRepository.CreateAsync(testModule).Returns(true);

        var moduleController = new ModuleController(mockModuleRepository, mockTaskAttemptLogRepository, mockLogger);

        //Act
        var result = await moduleController.Create(testModule);


        //Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirectResult.ActionName);
        Assert.Equal(1, redirectResult.RouteValues!["id"]);
        await mockModuleRepository.Received(1).CreateAsync(testModule);
    }


    [Fact]
    public async Task Create_WhenCreationFailed_ReturnsViewResultWithModule()
    {

        //Arrange
        var testModule = new Module
        {
            Id = 1,
            Name = "React",
            Description = "Learn react"
        };
        var mockModuleRepository = Substitute.For<IModuleRepository>();
        var mockLogger = Substitute.For<ILogger<ModuleController>>();
        var mockTaskAttemptLogRepository = Substitute.For<ITaskAttemptLogRepository>();

        mockModuleRepository.CountAsync().Returns(3);
        mockModuleRepository.CreateAsync(testModule).Returns(false);

        var moduleController = new ModuleController(mockModuleRepository, mockTaskAttemptLogRepository, mockLogger);

        //Act
        var result = await moduleController.Create(testModule);


        //Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<Module>(viewResult.ViewData.Model);
        Assert.Equal(testModule, model);
        Assert.False(moduleController.ModelState.IsValid);
    }

    [Fact]
    public async Task Create_WhenMaxModulesReached_ReturnsViewWithModelError()
    {

        //Arrange
        var testModule = new Module
        {
            Id = 1,
            Name = "React",
            Description = "Learn react"
        };
        var mockModuleRepository = Substitute.For<IModuleRepository>();
        var mockLogger = Substitute.For<ILogger<ModuleController>>();
        var mockTaskAttemptLogRepository = Substitute.For<ITaskAttemptLogRepository>();

        mockModuleRepository.CountAsync().Returns(12);

        var moduleController = new ModuleController(mockModuleRepository, mockTaskAttemptLogRepository, mockLogger);

        //Act
        var result = await moduleController.Create(testModule);


        //Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<Module>(viewResult.ViewData.Model);
        Assert.Equal(testModule, model);
        Assert.False(moduleController.ModelState.IsValid);
        await mockModuleRepository.DidNotReceive().CreateAsync(Arg.Any<Module>());
    }

    [Fact]
    public async Task Create_WhenModelStateInvalid_ReturnsViewResult()
    {

        //Arrange
        var testModule = new Module
        {
            Id = 1,
            Name = "",
            Description = "Learn react"
        };
        var mockModuleRepository = Substitute.For<IModuleRepository>();
        var mockLogger = Substitute.For<ILogger<ModuleController>>();
        var mockTaskAttemptLogRepository = Substitute.For<ITaskAttemptLogRepository>();

        mockModuleRepository.CountAsync().Returns(3);

        var moduleController = new ModuleController(mockModuleRepository, mockTaskAttemptLogRepository, mockLogger);
        moduleController.ModelState.AddModelError("Name", "The module name is required");

        //Act
        var result = await moduleController.Create(testModule);


        //Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<Module>(viewResult.ViewData.Model);
        Assert.Equal(testModule, model);
        Assert.False(moduleController.ModelState.IsValid);
        await mockModuleRepository.DidNotReceive().CreateAsync(Arg.Any<Module>());
    }


    [Fact]
    public async Task Edit_WhenUpdateSucceeds_UpdatesNameAndKeepsDescription()
    {

        //Arrange
        var existingModule = new Module
        {
            Id = 1,
            Name = "React",
            Description = "Learn react"
        };

        var formModule = new Module
        {
            Id = 1,
            Name = "React Basics",
            Description = null
        };


        var mockModuleRepository = Substitute.For<IModuleRepository>();
        var mockLogger = Substitute.For<ILogger<ModuleController>>();
        var mockTaskAttemptLogRepository = Substitute.For<ITaskAttemptLogRepository>();

        mockModuleRepository.GetModuleByIdAsync(1).Returns(existingModule);
        mockModuleRepository.UpdateAsync(existingModule).Returns(true);

        var moduleController = new ModuleController(mockModuleRepository, mockTaskAttemptLogRepository, mockLogger);


        //Act
        var result = await moduleController.Edit(formModule);


        //Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirectResult.ActionName);
        Assert.Equal(1, redirectResult.RouteValues!["id"]);

        //Only name updated
        Assert.Equal("React Basics", existingModule.Name);
        Assert.Equal("Learn react", existingModule.Description);

        await mockModuleRepository.Received(1).UpdateAsync(existingModule);
    }


    [Fact]
    public async Task DeleteConfirmed_WhenDeleteSucceeds_RedirectsToHome()
    {

        //Arrange
        var testModule = new Module
        {
            Id = 1,
            Name = "React",
            Description = "Learn react"
        };


        var mockModuleRepository = Substitute.For<IModuleRepository>();
        var mockLogger = Substitute.For<ILogger<ModuleController>>();
        var mockTaskAttemptLogRepository = Substitute.For<ITaskAttemptLogRepository>();

        mockModuleRepository.GetModuleByIdAsync(1).Returns(testModule);
        mockModuleRepository.DeleteAsync(1).Returns(true);

        var moduleController = new ModuleController(mockModuleRepository, mockTaskAttemptLogRepository, mockLogger);


        //Act
        var result = await moduleController.DeleteConfirmed(1);


        //Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);
        Assert.Equal("Home", redirectResult.ControllerName);
        await mockModuleRepository.Received(1).DeleteAsync(1);
    }

    [Fact]
    public async Task DeleteConfirmed_WhenDeleteFails_ReturnsBadRequest()
    {

        //Arrange
        var testModule = new Module
        {
            Id = 1,
            Name = "React",
            Description = "Learn react"
        };


        var mockModuleRepository = Substitute.For<IModuleRepository>();
        var mockLogger = Substitute.For<ILogger<ModuleController>>();
        var mockTaskAttemptLogRepository = Substitute.For<ITaskAttemptLogRepository>();

        mockModuleRepository.GetModuleByIdAsync(1).Returns(testModule);
        mockModuleRepository.DeleteAsync(1).Returns(false);

        var moduleController = new ModuleController(mockModuleRepository, mockTaskAttemptLogRepository, mockLogger);


        //Act
        var result = await moduleController.DeleteConfirmed(1);


        //Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Module deletion failed", badRequestResult.Value);
    }





}