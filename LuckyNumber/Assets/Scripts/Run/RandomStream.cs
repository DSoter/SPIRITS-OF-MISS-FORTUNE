// Each kind of draw has its own stream, so one never changes the result of another.
// The values are part of the seed: changing them changes the content of every seed
public enum RandomStream
{
    Enemies = 1,
    Chest = 2,
    Shop = 3,
    Altar = 4,
    Layout = 5,
    Curse = 6
}
