using System;
using Game;
using SCIEPort.Features.Artifacts;

namespace SCIEPort.Features.Gungnir
{
    internal static class GungnirHud
    {
        private static readonly ArtifactSkillViews Views = new ArtifactSkillViews("SCIEPort.Gungnir.NativeAnchoredSkills",
            SkillIcon.Blessing, SkillIcon.Fatalism, SkillIcon.JudgmentSpears);

        internal static void Clear() => Views.Dispose();

        internal static void Update(ComponentGui gui)
        {
            var player = gui?.m_componentPlayer;
            var runtime = SubsystemGungnir.Equipped(player) ? player.Project.FindSubsystem<SubsystemGungnir>(false) : null;
            var panel = Views.Display(gui, runtime != null);
            if (panel == null) return;

            var state = runtime.Get(player);
            double now = runtime.Now;
            // Blessing may outlast its cooldown. Keep the two countdowns independent.
            for (int i = 0; i < 3; i++)
            {
                double readyAt = i == 0 ? state.BuffReady : i == 1 ? state.FatalismReady : state.JudgmentReady;
                string active = i == 0 && state.BuffEnd > now ? "神佑 " + Math.Ceiling(state.BuffEnd - now)
                    : i == 1 && state.FatalismStart <= now && now < state.FatalismStart + GungnirRules.FatalismEnd ? "裁断" : null;
                if (panel[i].UpdateState(readyAt - now, active: active))
                    runtime.Request(player, GungnirRules.HudCommand(i), player.GameWidget.ActiveCamera.ViewDirection);
            }
        }
    }
}
