using System;
using Engine;
using SCIEPort.Features.Miracles;

namespace SCIEPort.Features.Pyramid
{
    internal sealed class PyramidState
    {
        internal readonly PyramidSite Site;
        internal MiracleDeposit? Miracle { get; set; }
        internal volatile int Slices;
        internal int Progress { get; private set; }
        internal bool Stocked { get; private set; }
        internal int GuardiansSpawned { get; private set; }
        // 0 = sealed, 1 = awakened, then one step per successfully added entity.
        internal const int MummiesPerCoffin = 8;
        internal const int LastStep = 1 + 1 + MummiesPerCoffin;
        internal readonly int[] CoffinSteps;
        internal bool Solved => Site.Maze != null || Progress == PyramidSite.Seals.Length;

        internal PyramidState(PyramidSite site, int slices = 0, int progress = 0, bool stocked = false, int guardiansSpawned = 0)
        {
            Site = site;
            Slices = slices & PyramidSite.Complete;
            Progress = Math.Min(PyramidSite.Seals.Length, Math.Max(0, progress));
            Stocked = Solved && stocked;
            GuardiansSpawned = guardiansSpawned & PyramidGuardians.Mask(site);
            CoffinSteps = new int[site.Haunted ? PyramidLayout.Gallery + 1 : site.Monumental ? 1 : 0];
        }

        internal Point3 Coffin(int slot) => Site.World(PyramidLayout.CoffinRoot(Site.Maze.Seed, slot));

        internal bool Generated(Point3 point) => (Slices & Site.ChunkBit(new Point2(point.X, point.Z))) != 0;

        internal bool Awaken(Point3 root)
        {
            for (int i = 0; i < CoffinSteps.Length; i++)
            {
                if (Coffin(i) != root) continue;
                if (CoffinSteps[i] == 0) CoffinSteps[i] = 1;
                return true;
            }
            return false;
        }

        internal bool Press(int seal)
        {
            if (Slices != PyramidSite.Complete || Solved || seal < 0 || seal >= PyramidSite.Seals.Length) return false;
            int next = seal == Site.SealAt(Progress) ? Progress + 1 : seal == Site.SealAt(0) ? 1 : 0;
            if (next == Progress) return false;
            Progress = next;
            return true;
        }

        internal bool IsLit(int seal)
        {
            for (int step = 0; step < Progress; step++)
                if (Site.SealAt(step) == seal) return true;
            return false;
        }

        internal void MarkStocked()
        {
            if (Solved) Stocked = true;
        }

        internal void MarkGuardianSpawned(int index) => GuardiansSpawned |= 1 << index;
    }
}
