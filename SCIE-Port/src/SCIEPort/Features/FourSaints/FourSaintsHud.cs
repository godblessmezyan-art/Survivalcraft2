using System;
using Game;
using SCIEPort.Features.Artifacts;

namespace SCIEPort.Features.FourSaints
{
    internal static class FourSaintsHud
    {
        private static readonly ArtifactSkillViews Views = new ArtifactSkillViews("SCIEPort.FourSaints.Baihu", SkillIcon.Baihu);

        internal static void Update(ComponentGui gui)
        {
            var player = gui?.m_componentPlayer;
            var runtime = player != null && SubsystemFourSaints.Wears(player, ClothingSlot.Legs, FourSaintsRules.BaihuIndex)
                ? player.Project.FindSubsystem<SubsystemFourSaints>(false) : null;
            var panel = Views.Display(gui, runtime != null);
            if (panel == null) return;

            runtime.GetBaihuTimes(player, out float active, out float cooldown);
            string effect = active > 0 ? "觉醒 " + Math.Ceiling(active) : null;
            if (panel[0].UpdateState(cooldown, runtime.IsActionLocked(player), effect))
                runtime.RequestAwaken(player);
        }

        internal static void Clear() => Views.Dispose();
    }
}
