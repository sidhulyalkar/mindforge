using TarodevController;

namespace LuckySeven
{
    /// <summary>
    /// First-pass squirrel movement, centralized for scene generation and
    /// runtime fallback. Tune the resulting movement asset in the Unity Inspector.
    /// Values are provisional until controller + physics playtesting passes.
    /// </summary>
    public static class LuckyMovementPresets
    {
        public static void ApplySquirrel(ScriptableStats s)
        {
            s.SnapInput = true;
            s.MaxSpeed = 6.7f;
            s.Acceleration = 55f;
            s.GroundDeceleration = 75f;
            s.AirDeceleration = 25f;
            // 12.3 initial velocity over 30m/s2 fall acceleration has adequate
            // theoretical reach for the ~2.15m ledges. Verify real collision arcs.
            s.JumpPower = 12.3f;
            s.FallAcceleration = 30f;
            s.MaxFallSpeed = 16f;
            s.GrounderDistance = 0.10f;
            s.CoyoteTime = 0.15f;
            s.JumpBuffer = 0.16f;
            s.GlideFallAcceleration = 11f;
            s.GlideMaxFallSpeed = 3.4f;
        }
    }
}
