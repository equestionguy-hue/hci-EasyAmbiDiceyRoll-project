using System;
using System.Linq;

namespace EasyAmbiDiceyRoll.Models
{
    public class RollResult
    {
        public int TotalValue => BaseRollTotal + ModifierValue;
        public int BaseRollTotal { get; set; }
        public int ModifierValue { get; set; }

        // Tracks the standard dice rolled
        public List<int> StandardRolls { get; set; } = new();

        // --- Game specific properties ---

        // Dungeons and Dragons 5
        public List<int> DiscardedRolls { get; set; } = new();
        public int AttackTotal { get; set; }
        public int DamageTotal { get; set; }
        public bool IsCriticalHit { get; set; }

        // World of Darkness
        public int Successes { get; set; }
        public bool IsFailure { get; set; }
        public bool IsCriticalFailure { get; set; }
        public List<int> ExplodedRolls { get; set; } = new();

        // --- Animation Hhelper ---
        public List<int> IndividualRolls => StandardRolls
            .Concat(DiscardedRolls)
            .Concat(ExplodedRolls)
            .ToList();
    }
}
