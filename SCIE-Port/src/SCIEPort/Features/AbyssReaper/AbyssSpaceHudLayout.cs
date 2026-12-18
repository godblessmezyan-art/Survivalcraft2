using System.Collections.Generic;
using SCIEPort.Features.Artifacts;
using Rect = SCIEPort.Features.Artifacts.ArtifactSkillLayout.Rect;

namespace SCIEPort.Features.AbyssReaper
{
    // Standalone layout probe used by the offline tests and the GPU preview.
    internal static class AbyssSpaceHudLayout
    {
        internal static bool Place(float w, float h, Rect look, IList<Rect> obstacles, bool left, out Rect[] result)
        {
            var slots = new Rect[5];
            bool safe = ArtifactSkillLayout.PlaceSkills(w, h, look, obstacles, left, false, slots);
            result = safe ? slots : null;
            return safe;
        }
    }
}
