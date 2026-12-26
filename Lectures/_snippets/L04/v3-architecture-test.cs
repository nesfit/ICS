[Fact]
public void DomainLayer_ShouldNotDependOn_InfrastructureLayer()
{
    Types().That().Are(DomainLayer).Should()
        .NotDependOnAny(InfrastructureLayer)
        .Check(Architecture);
}
