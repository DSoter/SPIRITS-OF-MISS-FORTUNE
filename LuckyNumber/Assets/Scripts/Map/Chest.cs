public class Chest : SelectionPoint
{
    protected override string SelectionScene => "Charm_Selection";
    protected override RandomStream Stream => RandomStream.Chest;
}
