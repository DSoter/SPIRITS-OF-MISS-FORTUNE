public class Altar : SelectionPoint
{
    protected override string SelectionScene => "Attack_Selection";
    protected override RandomStream Stream => RandomStream.Altar;
}
