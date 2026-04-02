using AssetBorrowingSystem.Domain;
using AssetBorrowingSystem.Domain.Exceptions;
using FluentAssertions;
using System;
using Xunit;

namespace AssetBorrowingSystem.Tests;

public class AssetTests
{
    [Fact]
    public void Borrow_WhenAssetIsFree_ShouldSucceedAndChangeStatus()
    {
        // Arrange
        var asset = new Asset("Test Laptop", "Testing Description");

        // Act
        asset.Borrow();

        // Assert
        asset.Status.Should().Be(AssetStatus.Borrowed);
    }

    [Fact]
    public void Borrow_WhenAssetIsAlreadyBorrowed_ShouldThrowDomainException()
    {
        // Arrange
        var asset = new Asset("Test Laptop", "Testing Description");
        asset.Borrow(); // first borrow

        // Act
        Action act = () => asset.Borrow();

        // Assert
        act.Should().Throw<DomainException>()
           .WithMessage("Cannot borrow asset 'Test Laptop' because it is currently Borrowed.");
    }
    
    [Fact]
    public void Return_WhenAssetIsBorrowed_ShouldChangeStatusToFree()
    {
        var asset = new Asset("Test", "Desc");
        asset.Borrow();
        
        asset.Return();
        
        asset.Status.Should().Be(AssetStatus.Free);
    }
    
    [Fact]
    public void Return_WhenAssetIsAlreadyFree_ShouldThrowDomainException()
    {
        var asset = new Asset("Test", "Desc");
        
        Action act = () => asset.Return();
        
        act.Should().Throw<DomainException>()
           .WithMessage("Cannot return asset 'Test' because it is not currently borrowed.");
    }
}
