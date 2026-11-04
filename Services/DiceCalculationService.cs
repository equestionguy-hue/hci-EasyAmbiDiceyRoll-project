using System;
using System.Collections.Generic;
using System.Linq;
using EasyAmbiDiceyRoll.Models;

namespace EasyAmbiDiceyRoll.Services
{
    public class DiceCalculationService
    {
        public RollResult CalculateRoll(GameActionProfile profile)
        {
            var result = new RollResult
            {
                ModifierValue = profile.ModifierValue
            };

            int baseTotal = 0;
            
            // D&D tracking variables
            int attackBase = 0;
            int damageBase = 0;
            bool isCritHit = false;
            bool isCritFail = false;

            foreach (var kvp in profile.SelectedDice)
            {
                int sides = kvp.Key;
                int count = kvp.Value;

                for (int i = 0; i < count; i++)
                {
                    // D&D 5.5e: Intercept and Isolate D20s for Attack Rolls
                    if (profile.SystemMode == GameSystem.DungeonsAndDragons5 && sides == 20)
                    {
                        int roll = Random.Shared.Next(1, sides + 1);
                        int keptRoll = roll;

                        // Apply Advantage / Disadvantage to the D20 only
                        if (profile.HasAdvantage || profile.HasDisadvantage)
                        {
                            int secondRoll = Random.Shared.Next(1, sides + 1);
                            int discardedRoll;

                            if (profile.HasAdvantage)
                            {
                                keptRoll = Math.Max(roll, secondRoll);
                                discardedRoll = Math.Min(roll, secondRoll);
                            }
                            else // HasDisadvantage
                            {
                                keptRoll = Math.Min(roll, secondRoll);
                                discardedRoll = Math.Max(roll, secondRoll);
                            }
                            result.DiscardedRolls.Add(discardedRoll);
                        }

                        result.StandardRolls.Add(keptRoll);
                        attackBase += keptRoll;
                        baseTotal += keptRoll;

                        // Check for D&D criticals
                        if (keptRoll == 20) isCritHit = true;
                        if (keptRoll == 1) isCritFail = true;
                    }
                    else
                    {
                        // Standard Mode, World of Darkness, OR D&D Damage Dice
                        int baseRoll = Random.Shared.Next(1, sides + 1);
                        result.StandardRolls.Add(baseRoll);
                        baseTotal += baseRoll;

                        if (profile.SystemMode == GameSystem.DungeonsAndDragons5)
                        {
                            damageBase += baseRoll;
                        }

                        // Handle exploding dice for WoD
                        if (profile.SystemMode == GameSystem.WorldOfDarkness && profile.ExplodingDiceThreshold > 0)
                        {
                            int currentRoll = baseRoll;
                            while (currentRoll >= profile.ExplodingDiceThreshold)
                            {
                                currentRoll = Random.Shared.Next(1, sides + 1);
                                result.ExplodedRolls.Add(currentRoll);
                                baseTotal += currentRoll;
                            }
                        }
                    }
                }
            }

            // Apply specific D&D modifiers and states
            if (profile.SystemMode == GameSystem.DungeonsAndDragons5)
            {
                result.AttackTotal = attackBase > 0 ? attackBase + profile.AttackModifier : 0;
                result.DamageTotal = damageBase > 0 ? damageBase + profile.DamageModifier : 0;
                result.IsCriticalHit = isCritHit;
                result.IsCriticalFailure = isCritFail; // Reuses the WoD botch property
            }

            // Evaluate successes and failures for WoD
            if (profile.SystemMode == GameSystem.WorldOfDarkness)
            {
                var allRolls = new List<int>();
                allRolls.AddRange(result.StandardRolls);
                allRolls.AddRange(result.ExplodedRolls);

                result.Successes = allRolls.Count(r => r >= 8);

                if (result.Successes == 0)
                {
                    result.IsFailure = true;
                    result.IsCriticalFailure = allRolls.Any(r => r == 1);
                }
            }

            result.BaseRollTotal = baseTotal;

            return result;
        }
    }
}