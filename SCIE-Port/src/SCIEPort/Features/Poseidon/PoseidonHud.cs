using System;
using Game;
using SCIEPort.Features.Artifacts;

namespace SCIEPort.Features.Poseidon
{
    internal sealed class PoseidonHud
    {
        private readonly SubsystemPoseidon runtime;
        private readonly ArtifactSkillViews views = new ArtifactSkillViews("SCIEPort.Poseidon.LookSkillsV2",
            SkillIcon.TideShield, SkillIcon.TidalWave, SkillIcon.SeaDomain);

        internal PoseidonHud(SubsystemPoseidon runtime) { this.runtime = runtime; }

        internal void Update(ComponentGui gui)
        {
            var player = gui?.m_componentPlayer;
            var panel = views.Display(gui, SubsystemPoseidon.Equipped(player));
            if (panel == null) return;

            var state = runtime.Get(player);
            float shield = runtime.ShieldPoints(state);
            double now = runtime.Now;
            for (int i = 0; i < 3; i++)
            {
                byte skill = (byte)(i + 1);
                string active = i == 0 && shield > 0 ? "盾 " + shield.ToString("0.#")
                    : i == 2 && runtime.InDomain(state) ? "领域 " + Math.Ceiling(state.DomainEnd - now) : null;
                if (panel[i].UpdateState(state.Ready(skill) - now, active: active))
                    runtime.Request(player, skill, player.GameWidget.ActiveCamera.ViewDirection);
            }
        }

        internal void Remove(ComponentPlayer player) => views.Remove(player);
        internal void Dispose() => views.Dispose();
    }
}
