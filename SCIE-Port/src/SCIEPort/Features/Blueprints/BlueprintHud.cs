using Game;
using SCIEPort.Features.Artifacts;

namespace SCIEPort.Features.Blueprints
{
    internal sealed class BlueprintHud
    {
        private readonly WorldEditRuntime runtime;
        private readonly ArtifactSkillViews views = new ArtifactSkillViews("SCIEPort.TiangongSkill", SkillIcon.Blueprint);

        internal BlueprintHud(WorldEditRuntime runtime) { this.runtime = runtime; }

        internal void Tick(ComponentGui gui)
        {
            var panel = views.Display(gui, runtime.CanRequest());
            if (panel != null && panel[0].UpdateState(0)) runtime.OpenManager();
        }

        internal void Dispose() => views.Dispose();
    }
}
