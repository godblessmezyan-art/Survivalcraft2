using System;
using Game;
using SCIEPort.Features.Artifacts;

namespace SCIEPort.Features.Excalibur
{
    internal sealed class ExcaliburHud
    {
        private readonly SubsystemExcalibur runtime;
        private readonly ArtifactSkillViews views = new ArtifactSkillViews("SCIEPort.Excalibur.LookSkills",
            SkillIcon.Lake, SkillIcon.Release, SkillIcon.Avalon);

        internal ExcaliburHud(SubsystemExcalibur runtime) { this.runtime = runtime; }

        internal void Update(ComponentGui gui)
        {
            var player = gui?.m_componentPlayer;
            var panel = views.Display(gui, SubsystemExcalibur.Equipped(player));
            if (panel == null) return;

            var state = runtime.Get(player);
            double now = runtime.Now;
            bool busy = runtime.Busy(player);
            for (int i = 0; i < 3; i++)
            {
                string active = null;
                if (i == 0 && runtime.Enchanted(player)) active = "附魔 " + Math.Ceiling(state.BlessingEnd - now);
                if (i == 2 && runtime.Fresh(state))
                {
                    if (state.Active?.Skill == 3) active = "理想乡";
                    else if (state.RegenUntil > now) active = "恢复 " + Math.Ceiling(state.RegenUntil - now);
                }
                if (panel[i].UpdateState(state.Ready[i] - now, busy, active))
                    runtime.Request(player, (byte)(i + 1), player.GameWidget.ActiveCamera.ViewDirection);
            }
        }

        internal void Remove(ComponentPlayer player) => views.Remove(player);
        internal void Dispose() => views.Dispose();
    }
}
