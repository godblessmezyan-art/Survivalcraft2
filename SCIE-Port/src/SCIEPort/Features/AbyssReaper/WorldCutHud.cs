using System;
using Engine;
using Engine.Input;
using Game;
using SCIEPort.Features.Artifacts;

namespace SCIEPort.Features.AbyssReaper
{
    internal sealed class WorldCutHud : IDisposable
    {
        private readonly ComponentGui gui;
        private readonly ArtifactSkillPanel panel;
        private int capturedTouch = -1, capturedSlot;
        private bool deathForm;

        internal WorldCutHud(ComponentGui owner)
        {
            gui = owner;
            panel = new ArtifactSkillPanel(gui, "SCIEPort.Abyss.LookSkills",
                SkillIcon.ToDeath, SkillIcon.Blink, SkillIcon.Shatter, SkillIcon.Horizon, SkillIcon.Portal);
        }

        // The scythe also handles hold-to-charge. Only release on the original button counts.
        internal int Poll(WidgetInput input, bool form)
        {
            if (!panel.IsVisibleGlobal || input == null || form != deathForm)
            {
                CancelInput();
                return 0;
            }
            bool seen = false, released = false;
            foreach (var touch in input.TouchLocations)
            {
                if (touch.State == TouchLocationState.Released) released = true;
                if (capturedTouch < 0 && touch.State == TouchLocationState.Pressed)
                {
                    int slot = At(touch.Position);
                    if (slot == 0) continue;
                    capturedTouch = touch.Id;
                    capturedSlot = slot;
                }
                if (touch.Id != capturedTouch) continue;
                seen = true;
                if (touch.State == TouchLocationState.Released)
                {
                    int slot = capturedSlot;
                    CancelInput();
                    return At(touch.Position) == slot ? slot : 0;
                }
            }
            if (capturedTouch >= 0 && !seen) CancelInput();
            if (seen || released || !input.Click.HasValue) return 0;
            var click = input.Click.Value;
            int picked = At(click.Start);
            return picked != 0 && At(click.End) == picked ? picked : 0;
        }

        internal void CancelInput()
        {
            capturedTouch = -1;
            capturedSlot = 0;
        }

        private int At(Vector2 screen)
        {
            for (int i = 0; i < panel.Places.Length; i++)
                if (panel[i].Hit.IsEnabledGlobal && panel[i].Hit.HitTest(screen)) return i + 1;
            return 0;
        }

        internal void Update(double blinkRemaining, double shatterRemaining, double horizonRemaining,
            bool busy, bool pending, string feedback, bool blocked, DeathAuthorityRuntime death, ComponentPlayer actor)
        {
            if (blocked || !ArtifactSkillHud.CanShow(gui) || !panel.Show(gui))
            {
                panel.HideSkills();
                CancelInput();
                return;
            }

            bool form = death.IsDeath(actor);
            if (form != deathForm)
            {
                CancelInput();
                deathForm = form;
                panel[0].SetIcon(form ? SkillIcon.ToVoid : SkillIcon.ToDeath);
                panel[1].SetIcon(form ? SkillIcon.Empower : SkillIcon.Blink);
                panel[2].SetIcon(form ? SkillIcon.DeathWave : SkillIcon.Shatter);
                panel[4].SetIcon(form ? SkillIcon.Army : SkillIcon.Portal);
            }
            string empowered = form && death.Empowered(actor) ? "赋能 " + Math.Ceiling(death.EmpowerRemaining(actor)) : null;
            panel[0].UpdateState(death.Remaining(actor, DeathAuthorityRules.Toggle), busy);
            panel[1].UpdateState(form ? death.Remaining(actor, DeathAuthorityRules.Empower) : blinkRemaining, busy, empowered);
            panel[2].UpdateState(form ? death.Remaining(actor, DeathAuthorityRules.Wave) : shatterRemaining, busy);
            panel[3].UpdateState(horizonRemaining, busy);
            panel[4].UpdateState(form ? death.Remaining(actor, DeathAuthorityRules.Summon) : 0, busy);
            panel.Feedback(feedback ?? (pending ? "同步中" : null));
        }

        public void Dispose()
        {
            CancelInput();
            panel.Detach();
        }
    }
}
