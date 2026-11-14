using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NSubstitute;
using BasicStudyPet.Controllers;
using BasicStudyPet.DAL.Repositories;
using BasicStudyPet.Models;
using BasicStudyPet.ViewModels;
using BasicStudyPet.Enums;

namespace BasicStudyPet.Tests.Controllers;

public class LeaderboardControllerTests
{

    [Fact]
    public async Task Index_WhenPetsExist_ReturnsViewWithPets()
    {

        //Arrange
        var mockLeaderboardRepository = Substitute.For<ILeaderboardRepository>();
        var mockLogger = Substitute.For<ILogger<LeaderboardController>>();

        var petList = new List<Pet>
        {
            new Pet { Id = 1, Name = "Hedwig", WeightGrams = 500, PetType = PetType.Owl },
            new Pet { Id = 2, Name = "Fluffy", WeightGrams = 300, PetType = PetType.Bunny }
        };

        mockLeaderboardRepository.CountStudentPetsAsync().Returns(2);
        mockLeaderboardRepository.GetStudentPetsPageAsync(1, 8).Returns(petList);

        var leaderboardController = new LeaderboardController(mockLeaderboardRepository, mockLogger);

        //Act
        var result = await leaderboardController.Index(1);


        //Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<LeaderboardViewModel>(viewResult.ViewData.Model);
        Assert.Equal(2, model.Pets.Count);
        Assert.Equal(petList, model.Pets);
        Assert.Equal(1, model.CurrentPage);
        Assert.False(model.HasNextPage);
        Assert.Equal(1, model.TotalPages);
    }

    [Fact]
    public async Task Index_WhenMorePetsThanPageSize_SetsHasNextPage()
    {

        //Arrange
        var mockLeaderboardRepository = Substitute.For<ILeaderboardRepository>();
        var mockLogger = Substitute.For<ILogger<LeaderboardController>>();

        var petList = new List<Pet>
        {
            new Pet { Id = 1, Name = "Hedwig", WeightGrams = 500, PetType = PetType.Owl },
            new Pet { Id = 2, Name = "Fluffy", WeightGrams = 300, PetType = PetType.Bunny }
        };

        mockLeaderboardRepository.CountStudentPetsAsync().Returns(10);
        mockLeaderboardRepository.GetStudentPetsPageAsync(1, 8).Returns(petList);

        var leaderboardController = new LeaderboardController(mockLeaderboardRepository, mockLogger);

        //Act
        var result = await leaderboardController.Index(1);


        //Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<LeaderboardViewModel>(viewResult.ViewData.Model);
        Assert.True(model.HasNextPage);
        Assert.Equal(2, model.TotalPages);
    }


    [Fact]
    public async Task Index_WhenRepositoryFails_ReturnsViewWithEmptyList()
    {

        //Arrange
        var mockLeaderboardRepository = Substitute.For<ILeaderboardRepository>();
        var mockLogger = Substitute.For<ILogger<LeaderboardController>>();

        mockLeaderboardRepository.CountStudentPetsAsync().Returns((int?)null);
        mockLeaderboardRepository.GetStudentPetsPageAsync(1, 8).Returns((List<Pet>?)null);

        var leaderboardController = new LeaderboardController(mockLeaderboardRepository, mockLogger);

        //Act
        var result = await leaderboardController.Index(1);


        //Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<LeaderboardViewModel>(viewResult.ViewData.Model);
        Assert.Empty(model.Pets);
        Assert.False(model.HasNextPage);
        Assert.Equal(0, model.TotalPages);
    }

}