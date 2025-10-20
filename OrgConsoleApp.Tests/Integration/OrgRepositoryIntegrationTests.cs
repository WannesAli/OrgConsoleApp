using FluentAssertions;
using OrgConsoleApp.Domain;
using OrgConsoleApp.Infrastructure.Repositories;
using Xunit;

namespace OrgConsoleApp.Tests.Integration;

public class OrgRepositoryIntegrationTests
{
    private readonly OrgRepository _repository;

    public OrgRepositoryIntegrationTests()
    {
        _repository = new OrgRepository();
    }

    [Fact]
    public void AddNode_ShouldStoreNodeCorrectly()
    {
        // Arrange
        var node = new OrgNode("Test Node", null);

        // Act
        _repository.Add(node);

        // Assert
        var retrievedNode = _repository.Get(node.Id);
        retrievedNode.Should().NotBeNull();
        retrievedNode!.Name.Should().Be("Test Node");
        retrievedNode.ParentId.Should().BeNull();
    }

    [Fact]
    public void AddNode_WithParent_ShouldLinkCorrectly()
    {
        // Arrange
        var parent = new OrgNode("Parent", null);
        var child = new OrgNode("Child", parent.Id);

        // Act
        _repository.Add(parent);
        _repository.Add(child);

        // Assert
        var retrievedChild = _repository.Get(child.Id);
        retrievedChild.Should().NotBeNull();
        retrievedChild!.ParentId.Should().Be(parent.Id);
        
        var retrievedParent = _repository.Get(parent.Id);
        retrievedParent!.Children.Should().Contain(child);
    }

    [Fact]
    public void GetRoots_ShouldReturnOnlyRootNodes()
    {
        // Arrange
        var root1 = new OrgNode("Root 1", null);
        var root2 = new OrgNode("Root 2", null);
        var child = new OrgNode("Child", root1.Id);

        _repository.Add(root1);
        _repository.Add(root2);
        _repository.Add(child);

        // Act
        var roots = _repository.GetRoots().ToList();

        // Assert
        roots.Should().HaveCount(2);
        roots.Should().Contain(root1);
        roots.Should().Contain(root2);
        roots.Should().NotContain(child);
    }

    [Fact]
    public void GetChildren_ShouldReturnOnlyDirectChildren()
    {
        // Arrange
        var parent = new OrgNode("Parent", null);
        var child1 = new OrgNode("Child 1", parent.Id);
        var child2 = new OrgNode("Child 2", parent.Id);
        var grandchild = new OrgNode("Grandchild", child1.Id);

        _repository.Add(parent);
        _repository.Add(child1);
        _repository.Add(child2);
        _repository.Add(grandchild);

        // Act
        var children = _repository.GetChildren(parent.Id).ToList();

        // Assert
        children.Should().HaveCount(2);
        children.Should().Contain(child1);
        children.Should().Contain(child2);
        children.Should().NotContain(grandchild);
    }

    [Fact]
    public void GetChildren_WithNullParent_ShouldReturnRoots()
    {
        // Arrange
        var root1 = new OrgNode("Root 1", null);
        var root2 = new OrgNode("Root 2", null);
        var child = new OrgNode("Child", root1.Id);

        _repository.Add(root1);
        _repository.Add(root2);
        _repository.Add(child);

        // Act
        var children = _repository.GetChildren(null).ToList();

        // Assert
        children.Should().HaveCount(2);
        children.Should().Contain(root1);
        children.Should().Contain(root2);
        children.Should().NotContain(child);
    }

    [Fact]
    public void ExistsSiblingName_ShouldDetectDuplicates()
    {
        // Arrange
        var parent = new OrgNode("Parent", null);
        var child1 = new OrgNode("Child", parent.Id);
        var child2 = new OrgNode("Child", parent.Id);

        _repository.Add(parent);
        _repository.Add(child1);

        // Act & Assert
        _repository.ExistsSiblingName(parent.Id, "Child").Should().BeTrue();
        _repository.ExistsSiblingName(parent.Id, "Different").Should().BeFalse();
        _repository.ExistsSiblingName(null, "Parent").Should().BeTrue();
    }

    [Fact]
    public void ExistsSiblingName_ShouldBeCaseInsensitive()
    {
        // Arrange
        var parent = new OrgNode("Parent", null);
        var child = new OrgNode("Child", parent.Id);

        _repository.Add(parent);
        _repository.Add(child);

        // Act & Assert
        _repository.ExistsSiblingName(parent.Id, "child").Should().BeTrue();
        _repository.ExistsSiblingName(parent.Id, "CHILD").Should().BeTrue();
        _repository.ExistsSiblingName(parent.Id, "Child").Should().BeTrue();
    }

    [Fact]
    public void ComplexHierarchy_ShouldWorkCorrectly()
    {
        // Arrange
        var ceo = new OrgNode("CEO", null);
        var cto = new OrgNode("CTO", ceo.Id);
        var cfo = new OrgNode("CFO", ceo.Id);
        var dev1 = new OrgNode("Dev 1", cto.Id);
        var dev2 = new OrgNode("Dev 2", cto.Id);
        var accountant = new OrgNode("Accountant", cfo.Id);

        // Act
        _repository.Add(ceo);
        _repository.Add(cto);
        _repository.Add(cfo);
        _repository.Add(dev1);
        _repository.Add(dev2);
        _repository.Add(accountant);

        // Assert
        var roots = _repository.GetRoots().ToList();
        roots.Should().HaveCount(1);
        roots.Should().Contain(ceo);

        var ceoChildren = _repository.GetChildren(ceo.Id).ToList();
        ceoChildren.Should().HaveCount(2);
        ceoChildren.Should().Contain(cto);
        ceoChildren.Should().Contain(cfo);

        var ctoChildren = _repository.GetChildren(cto.Id).ToList();
        ctoChildren.Should().HaveCount(2);
        ctoChildren.Should().Contain(dev1);
        ctoChildren.Should().Contain(dev2);

        var cfoChildren = _repository.GetChildren(cfo.Id).ToList();
        cfoChildren.Should().HaveCount(1);
        cfoChildren.Should().Contain(accountant);
    }
}
