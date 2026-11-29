namespace LuckySeven
{
    // Isolated deterministic world-state rules. Input, EEG and physics feed this
    // module; it does not trust or depend on any particular control device.
    public static class LuckyWorldRules
    {
        public const int TargetSeedCount = 7;
        public static readonly AnimalSense[] PortalSequence = {
            AnimalSense.Wind, AnimalSense.Root, AnimalSense.Wind
        };
        public static readonly AnimalSense[] SeedSequence = {
            AnimalSense.None, AnimalSense.None, AnimalSense.Wind,
            AnimalSense.None, AnimalSense.Root, AnimalSense.Wind, AnimalSense.None
        };

        public static bool Allows(AnimalSense actual, AnimalSense required)
        {
            return required != AnimalSense.None && actual == required;
        }

        public static bool KeepFloorSolid(bool selected, bool playerAbove, bool previouslySolid)
        {
            // Once a platform is selected, the player never falls because
            // switching senses removed the floor directly under their feet.
            return selected || (playerAbove && previouslySolid);
        }

        public static bool KeepGateOpen(bool selected, bool inside, bool previouslyOpen)
        {
            // Conversely, switching senses inside a gate does not immediately
            // spawn an obstructing collider overlapping the character.
            return selected || (inside && previouslyOpen);
        }

        public static bool CanCollect(AnimalSense required, AnimalSense selected)
        {
            return required == AnimalSense.None || Allows(selected, required);
        }

        public static bool CanFinish(int collected)
        {
            return collected == TargetSeedCount;
        }
    }
}
