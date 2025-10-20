using FluentAssertions;
using Moq;
using OrgConsoleApp.Application.Interfaces;
using OrgConsoleApp.Application.Services;
using OrgConsoleApp.Domain;
using Xunit;

namespace OrgConsoleApp.Tests.Unit;

public class OrgServiceTests
{
    private readonly Mock<IOrgRepository> _mockRepository;
    private readonly OrgService _service;

    public OrgServiceTests()
    {
        _mockRepository = new Mock<IOrgRepository>();
        _service = new OrgService(_mockRepository.Object);
    }

    [Fact]
    public void AddNode_WithValidName_ShouldCreateNode()
    {
        // Arrange
        var name = "Test Node";
        var parentId = Guid.NewGuid();
        var expectedNode = new OrgNode(name, parentId);

        _mockRepository.Setup(r => r.Get(parentId)).Returns(new OrgNode("Parent", null));
        _mockRepository.Setup(r => r.ExistsSiblingName(parentId, name)).Returns(false);
        _mockRepository.Setup(r => r.Add(It.IsAny<OrgNode>())).Callback<OrgNode>(node => 
        {
            
        });

        // Act
        var result = _service.AddNode(name, parentId);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(name);
        result.ParentId.Should().Be(parentId);
        _mockRepository.Verify(r => r.Add(It.IsAny<OrgNode>()), Times.Once);
    }

    [Fact]
    public void AddNode_WithEmptyName_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "";
        var parentId = Guid.NewGuid();

        // Act & Assert
        var action = () => _service.AddNode(name, parentId);
        action.Should().Throw<ArgumentException>()
            .WithMessage("Le nom est requis. (Parameter 'name')");
    }

    [Fact]
    public void AddNode_WithWhitespaceName_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "   ";
        var parentId = Guid.NewGuid();

        // Act & Assert
        var action = () => _service.AddNode(name, parentId);
        action.Should().Throw<ArgumentException>()
            .WithMessage("Le nom est requis. (Parameter 'name')");
    }

    [Fact]
    public void AddNode_WithNonExistentParent_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var name = "Test Node";
        var parentId = Guid.NewGuid();

        _mockRepository.Setup(r => r.Get(parentId)).Returns((OrgNode?)null);

        // Act & Assert
        var action = () => _service.AddNode(name, parentId);
        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Parent introuvable.");
    }

    [Fact]
    public void AddNode_WithDuplicateName_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var name = "Test Node";
        var parentId = Guid.NewGuid();

        _mockRepository.Setup(r => r.Get(parentId)).Returns(new OrgNode("Parent", null));
        _mockRepository.Setup(r => r.ExistsSiblingName(parentId, name)).Returns(true);

        // Act & Assert
        var action = () => _service.AddNode(name, parentId);
        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Un nœud avec ce nom existe déjà sous ce parent.");
    }

    [Fact]
    public void AddNode_WithNullParent_ShouldCreateRootNode()
    {
        // Arrange
        var name = "Root Node";
        Guid? parentId = null;

        _mockRepository.Setup(r => r.ExistsSiblingName(null, name)).Returns(false);
        _mockRepository.Setup(r => r.Add(It.IsAny<OrgNode>())).Callback<OrgNode>(node => 
        {
        });

        // Act
        var result = _service.AddNode(name, parentId);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(name);
        result.ParentId.Should().BeNull();
        _mockRepository.Verify(r => r.Add(It.IsAny<OrgNode>()), Times.Once);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("00000000-0000-0000-0000-000000000000", false)]
    public void IsValidParentId_ShouldReturnCorrectResult(string? parentIdString, bool expected)
    {
        // Arrange
        Guid? parentId = parentIdString == null ? null : Guid.Parse(parentIdString);
        
        if (parentId.HasValue)
        {
            _mockRepository.Setup(r => r.Get(parentId.Value)).Returns((OrgNode?)null);
        }

        // Act
        var result = _service.IsValidParentId(parentId);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void IsValidParentId_WithExistingNode_ShouldReturnTrue()
    {
        // Arrange
        var parentId = Guid.NewGuid();
        var existingNode = new OrgNode("Existing Node", null);
        
        _mockRepository.Setup(r => r.Get(parentId)).Returns(existingNode);

        // Act
        var result = _service.IsValidParentId(parentId);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void GetAvailableParents_ShouldReturnAllNodes()
    {
        // Arrange
        var root1 = new OrgNode("Root 1", null);
        var root2 = new OrgNode("Root 2", null);
        var child1 = new OrgNode("Child 1", root1.Id);
        var child2 = new OrgNode("Child 2", root1.Id);
        
        root1.Children.Add(child1);
        root1.Children.Add(child2);

        var roots = new[] { root1, root2 };
        _mockRepository.Setup(r => r.GetRoots()).Returns(roots);

        // Act
        var result = _service.GetAvailableParents().ToList();

        // Assert
        result.Should().HaveCount(4);
        result.Should().Contain(root1);
        result.Should().Contain(root2);
        result.Should().Contain(child1);
        result.Should().Contain(child2);
    }
}
