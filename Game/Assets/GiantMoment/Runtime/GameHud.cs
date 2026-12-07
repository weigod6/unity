using System;
using UnityEngine;
using GiantMoment.Core;
namespace GiantMoment
{
    public sealed class GameHud
    {
        readonly DemoBootstrap game;
        readonly Font font;
        readonly TextMesh xrText;
        GUIStyle title,body,small,number,button;
        float damage;
        readonly Color ink=new Color(0.9f,0.94f,0.94f),muted=new Color(0.60f,0.69f,0.72f),cyan=new Color(0.26f,0.86f,0.98f),amber=new Color(1,0.67f,0.26f);
        public GameHud(DemoBootstrap app)
        {
            game=app;font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var panel=new GameObject("Temporary VR text (hardware validation pending)");panel.transform.SetParent(game.World.Camera.transform,false);
            panel.transform.localPosition=new Vector3(-0.43f,0.30f,1.3f);
            xrText=panel.AddComponent<TextMesh>();xrText.font=font;xrText.fontSize=64;xrText.characterSize=0.014f;
            xrText.anchor=TextAnchor.UpperLeft;xrText.alignment=TextAlignment.Left;xrText.color=ink;
            panel.GetComponent<MeshRenderer>().sharedMaterial=font.material;panel.SetActive(false);
        }
        public void Damage(){damage=0.28f;}
        public void ClearDamage(){damage=0;}
        public void Tick()
        {
            damage=Mathf.Max(0,damage-Time.unscaledDeltaTime);
            xrText.gameObject.SetActive(game.Frame.XR);
            if(!game.Frame.XR)return;
            string state=game.Session.Phase==SessionPhase.Ready?"LEFT PRIMARY: BEGIN":game.Session.Paused?"PAUSED - LEFT PRIMARY: RESUME":game.Session.Phase==SessionPhase.Won?"VICTORY - RIGHT PRIMARY: RETRY":game.Session.Phase==SessionPhase.Lost?"DEFEATED - RIGHT PRIMARY: RETRY":game.Hint;
            xrText.text="GIANT MOMENT M0\nWORLD "+game.Clock.Scale.ToString("0.00")+"x  |  HEALTH "+game.Session.PlayerHealth+"/3\nKAIJU "+game.Session.EnemyHealth+"/4  |  BEAM "+game.Session.Beams+"/1\n"+state+"\nGRIP + PUNCH / LEFT TRIGGER: GUARD\nHANDS TOGETHER + RIGHT TRIGGER: BEAM\nXR ADAPTER: NOT HARDWARE-VERIFIED";
        }
        void Styles()
        {
            if(body!=null)return;
            body=new GUIStyle(GUI.skin.label);body.font=font;body.fontSize=19;body.normal.textColor=ink;body.wordWrap=true;
            small=new GUIStyle(body);small.fontSize=14;small.normal.textColor=muted;
            title=new GUIStyle(body);title.fontSize=36;title.fontStyle=FontStyle.Bold;
            number=new GUIStyle(body);number.fontSize=26;
            button=new GUIStyle(GUI.skin.button);button.font=font;button.fontSize=20;button.padding=new RectOffset(20,20,12,12);
        }
        void Box(Rect rect,Color color){Color before=GUI.color;GUI.color=color;GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=before;}
        void Label(float x,float y,float w,float h,string text,GUIStyle style,Color color)
        {Color before=style.normal.textColor;style.normal.textColor=color;GUI.Label(new Rect(x,y,w,h),text,style);style.normal.textColor=before;}
        public void Draw()
        {
            Styles();Matrix4x4 old=GUI.matrix;
            float scale=Mathf.Min(Screen.width/1440f,Screen.height/900f);
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1440*scale)/2,(Screen.height-900*scale)/2,0),Quaternion.identity,Vector3.one*scale);
            Box(new Rect(0,0,1440,112),new Color(0.045f,0.07f,0.085f,0.87f));
            Label(36,22,400,44,"GIANT MOMENT",number,ink);
            Label(36,66,420,26,"M0  /  KEYBOARD TRAINING  /  GEOMETRY PROTOTYPE",small,muted);
            Label(595,22,250,35,"KAIJU",small,muted);
            for(int i=0;i<4;i++)Box(new Rect(595+i*57,57,48,6),i<game.Session.EnemyHealth?new Color(0.87f,0.25f,0.20f):new Color(0.22f,0.27f,0.28f));
            Label(1060,20,340,30,"HERO   "+game.Session.PlayerHealth+" / 3",body,ink);
            Label(1060,56,340,30,game.Session.Beams==0?"LIGHT BEAM  SPENT":game.Frame.BeamReady?"LIGHT BEAM  READY":"LIGHT BEAM  AVAILABLE",small,game.Frame.BeamReady?cyan:muted);
            if(game.Session.Active)
            {
                Label(36,135,1000,35,game.MonsterAction,body,amber);
                if(!game.Frame.Valid)Label(36,175,1100,40,"INPUT / FOCUS LOST - WORLD FROZEN. CLICK GAME VIEW.",body,amber);
                Box(new Rect(710,446,20,2),ink);Box(new Rect(719,437,2,20),ink);
            }
            Box(new Rect(0,754,1440,146),new Color(0.045f,0.07f,0.085f,0.9f));
            Label(36,773,540,30,"LMB  Punch     RMB  Guard     F + LMB  Light beam",small,ink);
            Label(36,805,540,30,"WASD  Reposition     C  Crouch     Mouse  Look",small,muted);
            Label(36,837,540,30,"Esc  Pause     R  Restart     Tab  Diagnostics",small,muted);
            Label(601,772,290,40,"WORLD  "+game.Clock.Scale.ToString("0.00")+"x",number,game.Frame.FastForward?amber:cyan);
            Box(new Rect(603,821,244,5),new Color(0.22f,0.28f,0.3f));
            Box(new Rect(603,821,244*(float)game.Clock.Scale,5),game.Frame.FastForward?amber:cyan);
            Label(600,844,380,24,"Move to advance time. Stop to plan.",small,muted);
            Label(980,775,420,28,game.Frame.FastForward?"DEBUG: NORMAL TIME OVERRIDE":"Hold Space: fast-forward (debug)",small,amber);
            Label(980,811,420,56,game.Hint,small,ink);
            if(game.ShowDebug)
            {
                Box(new Rect(36,206,440,170),new Color(0.04f,0.06f,0.07f,0.88f));
                string debug=string.Format("DIAGNOSTICS\nHead {0:0.00}  L {1:0.00}  R {2:0.00} m/s\nWorld {3:0.00}s   Projectiles {4}\nBlocks {5}  Punches {6}\nXR: NOT VERIFIED  |  {7:0.0} ms/frame",game.Frame.HeadSpeed,game.Frame.LeftSpeed,game.Frame.RightSpeed,game.Clock.Elapsed,game.ProjectileCount,game.Session.Blocks,game.Session.Punches,Time.unscaledDeltaTime*1000);
                Label(50,218,410,150,debug,small,ink);
            }
            if(game.Session.Phase==SessionPhase.Ready||game.Session.Paused||game.Session.Phase==SessionPhase.Won||game.Session.Phase==SessionPhase.Lost)DrawOverlay();
            if(damage>0)
            {
                float alpha=damage/0.28f*0.45f;Color red=new Color(0.9f,0.08f,0.04f,alpha);
                Box(new Rect(0,0,1440,12),red);Box(new Rect(0,888,1440,12),red);Box(new Rect(0,0,12,900),red);Box(new Rect(1428,0,12,900),red);
            }
            GUI.matrix=old;
        }
        void DrawOverlay()
        {
            Box(new Rect(0,112,1440,642),new Color(0.025f,0.04f,0.05f,0.72f));
            bool ready=game.Session.Phase==SessionPhase.Ready,paused=game.Session.Paused,won=game.Session.Phase==SessionPhase.Won;
            string heading=ready?"Become the giant.":paused?"Take a moment.":won?"Threat eliminated.":"A different sequence awaits.";
            Label(370,235,760,65,heading,title,ink);
            string copy=ready?"The world moves when you do.\nBlock energy shots. Wait for the kaiju to approach, then punch.\nBring your hands together with F, then click to fire one light beam.":paused?"World time is stopped.\nResume when you are ready, or restart the encounter.":won?string.Format("You protected the miniature city.\n{0} successful blocks. {1} punches connected.\nTry again and find a cleaner sequence.",game.Session.Blocks,game.Session.Punches):"Watch the wind-up before acting.\nEnergy shots can be blocked. Claw attacks require a dodge.\nYour light beam is available once per encounter.";
            Label(372,318,710,140,copy,body,ink);
            string action=ready?"Begin encounter  [Enter]":paused?"Resume  [Enter]":"Try again  [Enter]";
            if(GUI.Button(new Rect(372,495,390,58),action,button)){if(paused)game.PauseOrResume();else game.StartBattle();}
            Label(373,574,710,60,"Desktop approximation, not a VR comfort or hardware test.\nSpace is a labelled debug time override; it is not the core mechanic.",small,muted);
        }
    }
}
