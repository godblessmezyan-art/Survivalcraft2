using System;
using System.Collections.Generic;
using Engine;
using Game;
using Game.NetWork;
namespace SCIEPort.Features.Artifacts
{
    internal sealed class ArtifactSkillHitTarget:ClickableWidget
    {
        public override bool HitTest(Vector2 point)
        {
            Vector2 p=ScreenToWidget(point);float radius=Math.Min(ActualSize.X,ActualSize.Y)*.48f;
            return radius>0 && (p-ActualSize*.5f).LengthSquared()<=radius*radius;
        }
    }
    internal static class ArtifactSkillHud
    {
        private static ArtifactSkillLayout.Rect Bounds(ContainerWidget root,Widget widget)
        {
            if(widget==null||!widget.IsVisibleGlobal)return default(ArtifactSkillLayout.Rect);
            Vector2 a=root.ScreenToWidget(widget.GlobalBounds.Min),b=root.ScreenToWidget(widget.GlobalBounds.Max);
            return new ArtifactSkillLayout.Rect{X=Math.Min(a.X,b.X),Y=Math.Min(a.Y,b.Y),W=Math.Abs(a.X-b.X),H=Math.Abs(a.Y-b.Y)};
        }
        internal static bool Arrange(ComponentGui gui,CanvasWidget root,params CanvasWidget[] buttons)
        {
            return ArrangeCore(gui,root,null,Vector2.Zero,buttons);
        }
        internal static bool ArrangeVehicleControl(ComponentGui gui,CanvasWidget root,CanvasWidget[] buttons)
        {
            return ArrangeCore(gui,root,null,Vector2.Zero,buttons,true);
        }
        internal static bool CanShow(ComponentGui gui)
        {
            var player = gui?.m_componentPlayer;
            return player != null && player.IsAddedToProject && player.PlayerData.IsReadyForPlaying
                && (player.PlayerData.IsMainPlayer || CommonLib.WorkType == WorkType.Local)
                && gui.ControlsContainerWidget?.IsVisibleGlobal == true && gui.ModalPanelWidget == null
                && player.ComponentHealth.Health > 0 && player.ComponentSleep.SleepFactor <= 0
                && player.GameWidget?.ActiveCamera?.IsEntityControlEnabled == true
                && !DialogsManager.HasDialogs(player.GuiWidget);
        }

        internal static bool ArrangeSkills(ComponentGui gui, ArtifactSkillPanel panel)
        {
            var controls = gui.ControlsContainerWidget;
            panel.Size = controls.ActualSize;
            var obstacles = panel.Obstacles;
            obstacles.Clear();
            if (!Collect(gui, panel, obstacles)) return false;
            var look = Bounds(controls, gui.LookWidget);
            obstacles.Add(look);
            return ArtifactSkillLayout.PlaceSkills(panel.Size.X, panel.Size.Y, look, obstacles,
                SettingsManager.LeftHandedLayout, panel.Armor, panel.Places);
        }

        internal static bool Collect(ComponentGui gui, CanvasWidget root, List<ArtifactSkillLayout.Rect> obstacles)
        {
            var controls = gui.ControlsContainerWidget;
            var skills = root as ArtifactSkillPanel;
            foreach (Widget widget in controls.AllChildren)
            {
                if (widget == root || !widget.IsVisibleGlobal || widget.IsChildWidgetOf(root)) continue;
                if (skills != null)
                {
                    // Held items are mutually exclusive. Ignore stale bounds during a switch.
                    // Baihu runs last in GuiUpdate and reserves the current weapon's new positions.
                    if (widget is ArtifactSkillHitTarget) continue;
                    if (skills.Armor && widget is ArtifactSkillPanel other && !other.Armor)
                    {
                        obstacles.AddRange(other.Places);
                        if (other.StatusBounds.Valid) obstacles.Add(other.StatusBounds);
                    }
                }
                if (!widget.IsHitTestVisible || (!(widget is ButtonWidget) && !(widget is ClickableWidget)
                    && !(widget is TouchInputWidget) && !(widget is MoveRoseWidget) && !(widget is InventorySlotWidget)))
                    continue;
                if (obstacles.Count >= 253) return false;
                obstacles.Add(Bounds(controls, widget));
            }
            obstacles.Add(Bounds(controls, gui.ShortInventoryWidget));
            obstacles.Add(Bounds(controls, gui.MoveWidget));
            return true;
        }

        internal static bool ArrangeWithStatus(ComponentGui gui,CanvasWidget root,LabelWidget status,params CanvasWidget[] buttons)
        {
            return ArrangeCore(gui,root,status,status.Size,buttons);
        }
        internal static bool ArrangeWithStatus(ComponentGui gui,CanvasWidget root,CanvasWidget status,params CanvasWidget[] buttons)
        {
            return ArrangeCore(gui,root,status,status.Size,buttons);
        }
        private static bool ArrangeCore(ComponentGui gui,CanvasWidget root,Widget status,Vector2 statusSize,CanvasWidget[] buttons,bool useScreenEdge=false)
        {
            var controls=gui.ControlsContainerWidget;root.Size=controls.ActualSize;
            var obstacles=new List<ArtifactSkillLayout.Rect>();
            if (!Collect(gui, root, obstacles)) { root.IsVisible = false; return false; }
            var sizes=new float[buttons.Length];for(int i=0;i<buttons.Length;i++)sizes[i]=buttons[i].Size.X;
            ArtifactSkillLayout.Rect[] places;
            var look=Bounds(controls,gui.LookWidget);
            if(useScreenEdge) look=ArtifactSkillLayout.VehicleLookAnchor(root.Size.X,root.Size.Y,look,SettingsManager.LeftHandedLayout);
            bool safe=ArtifactSkillLayout.Place(root.Size.X,root.Size.Y,look,obstacles,sizes,SettingsManager.LeftHandedLayout,out places);
            root.IsVisible=safe;if(!safe)return false;
            for(int i=0;i<buttons.Length;i++)CanvasWidget.SetPosition(buttons[i],new Vector2(places[i].X,places[i].Y));
            if(status!=null)
            {
                float left=places[0].X,top=places[0].Y;
                foreach(var place in places){left=Math.Min(left,place.X);top=Math.Min(top,place.Y);}
                var hint=new ArtifactSkillLayout.Rect{X=Math.Max(8,Math.Min(root.Size.X-statusSize.X-8,left)),Y=top-statusSize.Y-4,W=statusSize.X,H=statusSize.Y};
                status.IsVisible=hint.Y>=8&&!hint.Overlaps(Bounds(controls,gui.LookWidget));
                foreach(var obstacle in obstacles)if(hint.Overlaps(obstacle))status.IsVisible=false;
                CanvasWidget.SetPosition(status,new Vector2(hint.X,hint.Y));
            }
            return true;
        }
    }
}
