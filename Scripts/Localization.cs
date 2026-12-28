using System;
using System.Collections.Generic;
using System.Text;

namespace PlayableBuddy.Scripts
{
    public static class Localization
    {
        public static Dictionary<string, string> localization = new()
        {
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_NAME", "Best Buddy"},
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_DESCRIPTION", "Agile melee survivor that rams itself into enemies." },
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_OUTRO_FLAVOUR", "...and so he left, in search of a friend." },
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_OUTRO_FAIL", "...and so he vanished, having never found a buddy." },
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_BOSS_SUB", "Lost Companion" },
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_PRIMARY", "Charge" },
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_PRIMARY_DESC", "<style=cIsUtility>Heavy</style>. <style=cIsUtility>Agile</style>. Charge forward for <style=cIsDamage>400% damage</style>. <style=cIsDamage>Hold</style> to use." },
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_SECONDARY", "Invalidate" },
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_SECONDARY_DESC", "<style=cIsDamage>Stunning</style>. Charge up and fire an <style=cIsDamage>exploding</style> ball of energy for <style=cIsDamage>400%-2000% damage</style>." },
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_SECONDARY_ALT", "Shock" },
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_SECONDARY_ALT_DESC", "<style=cIsDamage>Weaken</style>. Fire shocking orbs in quick succession, dealing <style=cIsDamage>7x150% damage</style>." },
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_UTILITY", "Electrified Probe" },
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_UTILITY_DESC", "Deploy a floating probe that <style=cIsDamage>zaps</style> up to <style=cIsDamage>6</style> nearby enemies for <style=cIsDamage>100% damage</style>." },
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_UTILITY_ALT", "Sonic Boom" },
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_UTILITY_ALT_DESC", "<style=cIsDamage>Weaken</style>. Fire a <style=cIsUtility>Sonic Boom</style> that pushes you forwards." },
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_SPECIAL", "Slam" },
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_SPECIAL_DESC", "<style=cIsDamage>Stunning</style>. Slam onto the ground for <style=cIsDamage>1000% damage</style>." },
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_SPECIAL_ALT", "Sacrifice" },
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_SPECIAL_ALT_DESC", "<style=cIsDamage>Stunning</style>. <style=cIsHealth>60% HP</style>. <style=cIsHealing>Non-fatal</style>. Gain <style=cIsHealing>50% barrier</style>, Refresh all Skills, Reduce Skill cooldowns by 60% for 10s, then <style=cIsHealth>Explode</style> and <style=cIsUtility>Stun</style> nearby enemies for <style=cIsDamage>2000% damage</style>." },
        };
    }
}
