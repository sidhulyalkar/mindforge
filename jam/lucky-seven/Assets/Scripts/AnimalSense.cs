namespace LuckySeven
{
    // Stable gameplay decision vocabulary. The neural decoder only adapts
    // its two target classes to these verbs; the game domain owns the enum.
    public enum AnimalSense
    {
        None = 0,
        Wind = 1,
        Root = 2
    }
}
