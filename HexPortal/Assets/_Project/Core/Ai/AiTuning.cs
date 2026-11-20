namespace HexPortal.Core
{
    /// <summary>AI study switches (AI-02), not game rules. Off by default, so the shipped AI is unchanged; the Sim turns
    /// them on with command-line flags for tuning studies. Set once before any game starts (never during a game).</summary>
    public static class AiTuning
    {
        /// <summary>Strategic targeting (Sim --ai-siege, round 2): from the start, units head for the known enemy tower, are
        /// rewarded for standing within attack range of it and for tower damage (Besiegers much more); a unit holds back
        /// only while a known enemy is adjacent to the own tower or has it in attack range.</summary>
        public static bool Siege;

        /// <summary>Portal contest (Sim --ai-portal): an own non-Bearer leaves the open Portal when the own Bearer can step on;
        /// an enemy non-Bearer blocking the own open Portal is a target; the Bearer cares less about risk and more about
        /// distance while the own Portal is open.</summary>
        public static bool Portal;
    }
}
