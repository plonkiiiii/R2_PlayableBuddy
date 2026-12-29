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
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_DESCRIPTION", "Best Buddy is an aggressive melee survivor who tramples enemies in his path." +
                "<style=cSub>\r\n\r\n< ! > Charge has a high burst damage output, but is strictly melee and can get interrupted by hitting large enemies." +
                "\r\n\r\n< ! > Invalidate can be a great tool for dispatching groups of monsters and interrupting attacks, but it needs to be charged to reach it's full damage potential, leaving you vulnerable to attack." +
                "\r\n\r\n< ! > Electric probe can help protect against flying enemies, but consider its placement carefully, as it is stationary, unlike you." +
                "\r\n\r\n< ! > Slam can be used in quick succession following other skills, which makes it a great combo tool. Additionally, it nullifies fall damage while active." },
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
            { "EVED_PLAYABLE_FRIENDUNIT_BODY_SPECIAL_ALT_DESC", "<style=cIsDamage>Stunning</style>. <style=cIsHealth>50% HP</style>. <style=cIsHealing>Non-fatal</style>. Refresh all Skills, then <style=cIsHealth>Explode</style> and <style=cIsUtility>Stun</style> nearby enemies for <style=cIsDamage>3000% damage</style>." },
        };
    }
}
