using System;
using Game;
using SCIEPort.Features.Artifacts;

namespace SCIEPort.Features.Stormhammer
{
    internal static class StormhammerSkillHud
    {
        private static readonly ArtifactSkillViews Views = new ArtifactSkillViews("SCIEPort.SkywrathV3Skills",
            SkillIcon.JudgmentBolt, SkillIcon.Dominion, SkillIcon.Tribulation);

        // Display order differs from the command IDs (1, 3, 2).
        private static readonly StormhammerSkill[] Commands =
        {
            StormhammerSkill.ThunderousJudgment, StormhammerSkill.Dominion, StormhammerSkill.MyriadTribulation
        };

        internal static void Clear() => Views.Dispose();

        public static void Update(ComponentGui gui)
        {
            var player = gui?.m_componentPlayer;
            var runtime = SubsystemAwakenedStormhammerBlockBehavior.IsEquipped(player)
                ? player.Project.FindSubsystem<SubsystemAwakenedStormhammerBlockBehavior>(false) : null;
            var panel = Views.Display(gui, runtime != null);
            if (panel == null) return;

            for (int i = 0; i < Commands.Length; i++)
            {
                var skill = Commands[i];
                if (panel[i].UpdateState(runtime.GetCooldownRemaining(player, skill)))
                    runtime.RequestSkill(player, skill);
            }
            float remaining = runtime.GetThunderGodRemaining(player);
            if (remaining > 0) panel.Feedback("雷神降世 " + Math.Ceiling(remaining));
        }
    }
}
