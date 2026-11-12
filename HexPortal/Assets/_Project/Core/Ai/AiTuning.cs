namespace HexPortal.Core
{
    /// <summary>AI study switches (AI-02), not game rules. Off by default, so the shipped AI is unchanged; the Sim turns
    /// them on with command-line flags for tuning studies. Set once before any game starts (never during a game).</summary>
    public static class AiTuning
    {
        /// <summary>Strategic targeting (Sim --ai-siege): while the own Portal is closed or the enemy tower is weak, units
        /// head for the known enemy tower and tower damage weighs more; while the own tower is threatened, units fall back.</summary>
        public static bool Siege;
    }
}
