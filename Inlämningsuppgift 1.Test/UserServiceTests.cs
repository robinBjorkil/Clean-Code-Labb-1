using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using Inlämningsuppgift_1.Core.Services;
using Inlämningsuppgift_1.Data.Interfaces;
using Inlämningsuppgift_1.Data.Models;
using Inlämningsuppgift_1.Shared.Responses;

namespace Inlämningsuppgift_1.Test;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repoMock = new Mock<IUserRepository>();
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _userService = new UserService(_repoMock.Object);
    }

    [Fact]
    public void Register_ReturnsTrue_WhenUserIsNew()
    {
        // Arrange
        _repoMock.Setup(r => r.Register("alice", "p@ss", "a@example.com")).Returns(true);

        // Act
        var result = _userService.Register("alice", "p@ss", "a@example.com");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Register_ReturnsFalse_WhenUsernameExists()
    {
        // Arrange
        _repoMock.Setup(r => r.Register("alice", "p@ss", "a@example.com")).Returns(false);

        // Act
        var result = _userService.Register("alice", "p@ss", "a@example.com");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Login_ReturnsToken_WhenCredentialsAreValid()
    {
        // Arrange
        _repoMock.Setup(r => r.Login("alice", "p@ss")).Returns("token-123");

        // Act
        var token = _userService.Login("alice", "p@ss");

        // Assert
        Assert.Equal("token-123", token);
    }

    [Fact]
    public void Login_ReturnsNull_WhenCredentialsAreInvalid()
    {
        // Arrange
        _repoMock.Setup(r => r.Login("alice", "wrong")).Returns((string?)null);

        // Act
        var token = _userService.Login("alice", "wrong");

        // Assert
        Assert.Null(token);
    }

    [Fact]
    public void GetUserByToken_ReturnsMappedUser_WhenFound()
    {
        // Arrange
        _repoMock.Setup(r => r.GetUserByToken("token-123")).Returns(new User
        {
            Id = 1,
            Username = "alice",
            Email = "a@example.com",
            Password = "p@ss"
        });

        // Act
        var result = _userService.GetUserByToken("token-123");

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result!.Id);
        Assert.Equal("alice", result.Username);
        Assert.Equal("a@example.com", result.Email);
    }

    [Fact]
    public void GetUserByToken_ReturnsNull_WhenNotFound()
    {
        // Arrange
        _repoMock.Setup(r => r.GetUserByToken("bad-token")).Returns((User?)null);

        // Act
        var result = _userService.GetUserByToken("bad-token");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void GetById_ReturnsMappedUser_WhenFound()
    {
        // Arrange
        _repoMock.Setup(r => r.GetById(1)).Returns(new User
        {
            Id = 1,
            Username = "alice",
            Email = "a@example.com",
            Password = "p@ss"
        });

        // Act
        var result = _userService.GetById(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result!.Id);
        Assert.Equal("alice", result.Username);
        Assert.Equal("a@example.com", result.Email);
    }

    [Fact]
    public void GetById_ReturnsNull_WhenNotFound()
    {
        // Arrange
        _repoMock.Setup(r => r.GetById(99)).Returns((User?)null);

        // Act
        var result = _userService.GetById(99);

        // Assert
        Assert.Null(result);
    }
}
