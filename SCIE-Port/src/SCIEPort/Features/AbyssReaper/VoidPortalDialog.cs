using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game;
namespace SCIEPort.Features.AbyssReaper
{
    internal sealed class VoidPortalDialog:Dialog
    {
        private SubsystemAbyssReaper runtime;
        private ComponentPlayer player;
        private Guid source,selected,created;
        private readonly CanvasWidget panel;
        private readonly LabelWidget subtitle,feedback,pages;
        private readonly TextBoxWidget name;
        private readonly BevelledButtonWidget[] rows=new BevelledButtonWidget[5];
        private readonly BevelledButtonWidget previous,next,refresh,create,rename,delete,travel,close;
        private int page;
        private Guid deleteArmed;
        internal VoidPortalDialog(SubsystemAbyssReaper runtime,ComponentPlayer player,Guid source)
        {
            this.runtime=runtime;this.player=player;this.source=source;
            created=runtime.Gateways.LastCreated;
            panel=new CanvasWidget{Size=new Vector2(620,488),HorizontalAlignment=WidgetAlignment.Center,VerticalAlignment=WidgetAlignment.Center,IsHitTestVisible=false};Children.Add(panel);
            panel.Children.Add(new RectangleWidget{Size=panel.Size,FillColor=new Color(12,5,20,248),OutlineColor=new Color(136,76,184),OutlineThickness=2,IsHitTestVisible=false});
            Add(new LabelWidget{Text="裂界星门 · 世界共享",FontScale=.85f,Color=new Color(228,202,250),IsHitTestVisible=false},16,10);
            subtitle=new LabelWidget{Size=new Vector2(588,22),FontScale=.43f,Color=new Color(210,190,226),IsHitTestVisible=false};Add(subtitle,16,42);
            feedback=new LabelWidget{Size=new Vector2(588,40),FontScale=.45f,WordWrap=true,Color=new Color(238,216,255),IsHitTestVisible=false};Add(feedback,16,64);
            for(int i=0;i<5;i++)rows[i]=Button("",16,108+i*42,588,38);
            name=new TextBoxWidget{Size=new Vector2(430,38),MaximumLength=32,FontScale=.65f,Text="星门"};Add(name,16,326);
            rename=Button("保存名称",454,326,150,38);
            previous=Button("上一页",16,374,100,36);next=Button("下一页",224,374,100,36);refresh=Button("刷新列表",464,374,140,36);
            pages=new LabelWidget{Size=new Vector2(100,36),FontScale=.55f,TextAnchor=TextAnchor.HorizontalCenter|TextAnchor.VerticalCenter,IsHitTestVisible=false};Add(pages,120,374);
            create=Button("建立永久星门",16,432,164,42);delete=Button("删除所选",188,432,120,42);travel=Button("设为目的地",316,432,170,42);close=Button("关闭",494,432,110,42);
        }
        private void Add(Widget w,float x,float y){panel.Children.Add(w);CanvasWidget.SetPosition(w,new Vector2(x,y));}
        private BevelledButtonWidget Button(string text,float x,float y,float width,float height)
        {var b=new BevelledButtonWidget{Text=text,Size=new Vector2(width,height),FontScale=.55f,CenterColor=new Color(27,12,38),BevelColor=new Color(131,88,158)};Add(b,x,y);return b;}
        public override void Update()
        {
            if(runtime==null||player==null)return;
            if(!player.IsAddedToProject||player.GameWidget==null){runtime.ClosePortalDialog(player,this);return;}
            Vector2 available=player.GuiWidget.ActualSize;float scale=MathUtils.Min(1,MathUtils.Min((available.X-16)/panel.Size.X,(available.Y-16)/panel.Size.Y));
            if(scale>0)panel.LayoutTransform=Matrix.CreateScale(scale);
            var net=runtime.Gateways;var registry=runtime.Portals;
            if(net.LastCreated!=Guid.Empty&&created!=net.LastCreated){created=net.LastCreated;source=created;}
            var list=new List<VoidPortalRegistry.Portal>();if(registry!=null)foreach(var gate in registry.Records)if(gate.Active)list.Add(gate);
            list.Sort((a,b)=>{int n=string.CompareOrdinal(a.Name,b.Name);return n!=0?n:a.Id.CompareTo(b.Id);});
            if(previous.IsClicked)page--;if(next.IsClicked)page++;
            int count=Math.Max(1,(list.Count+4)/5);page=Math.Max(0,Math.Min(count-1,page));pages.Text=(page+1)+" / "+count;
            previous.IsEnabled=page>0;next.IsEnabled=page+1<count;
            Guid saved=net.Routes.Destination(player.PlayerGuid,source);
            VoidPortalRegistry.Portal chosen=null,origin=null,destination=null;
            if(registry!=null){registry.TryGet(selected,out chosen);registry.TryGet(source,out origin);registry.TryGet(saved,out destination);}
            for(int i=0;i<5;i++)
            {
                int at=page*5+i;rows[i].IsVisible=at<list.Count;
                if(at>=list.Count)continue;var gate=list[at];
                float distance=Vector3.Distance(player.ComponentBody.Position,new Vector3(gate.X,gate.Y,gate.Z));
                rows[i].Text=(gate.Id==selected?"● ":"")+(gate.Id==saved?"目的地 · ":"")+ShortName(gate.Name)+"  ("+gate.X.ToString("0.0")+", "+gate.Y.ToString("0")+", "+gate.Z.ToString("0.0")+")  "+distance.ToString("0")+"格";
                rows[i].CenterColor=gate.Id==selected?new Color(72,35,98):gate.Id==saved?new Color(22,69,79):new Color(27,12,38);
                if(rows[i].IsClicked){selected=gate.Id;chosen=gate;name.Text=gate.Name;deleteArmed=Guid.Empty;}
            }
            subtitle.Text=source==Guid.Empty?"随处开门":origin==null?"出发星门不可用":
                ShortName(origin.Name)+"  →  "+(destination==null?"未设置":ShortName(destination.Name));
            subtitle.Color=destination==null?new Color(210,190,226):new Color(145,238,248);
            rename.IsEnabled=delete.IsEnabled=chosen!=null;
            travel.Text=source==Guid.Empty?"开门前往":destination==null?"设为目的地":"重选目的地";
            travel.IsEnabled=chosen!=null&&chosen.Id!=source&&chosen.Id!=saved&&(source==Guid.Empty||origin!=null);
            delete.Text=deleteArmed==selected&&selected!=Guid.Empty?"确认删除":"删除所选";
            if(refresh.IsClicked)net.Request(player,VoidPortalNetwork.Sync,Guid.Empty,Guid.Empty,"");
            if(create.IsClicked)net.Request(player,VoidPortalNetwork.Create,Guid.Empty,Guid.Empty,name.Text.Trim());
            if(rename.IsClicked&&chosen!=null)net.Request(player,VoidPortalNetwork.Rename,chosen.Id,Guid.Empty,name.Text.Trim());
            if(delete.IsClicked&&chosen!=null)
            {
                if(deleteArmed!=chosen.Id)deleteArmed=chosen.Id;
                else{net.Request(player,VoidPortalNetwork.Delete,chosen.Id,Guid.Empty,"");deleteArmed=Guid.Empty;}
            }
            if(travel.IsClicked&&travel.IsEnabled)net.Request(player,VoidPortalNetwork.Choose,source,chosen.Id,"");
            feedback.Text=net.Feedback;
            if(close.IsClicked||Input.Back||Input.Cancel){Input.Clear();runtime.ClosePortalDialog(player,this);}
        }
        private static string ShortName(string text)
        {
            if(text.Length<=16)return text;
            return text.Substring(0,char.IsHighSurrogate(text[14])?14:15)+"…";
        }
        internal void Release(){runtime=null;player=null;}
    }
}
