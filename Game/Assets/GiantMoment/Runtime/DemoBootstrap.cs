using System;
using System.Collections.Generic;
using GiantMoment.Core;
using UnityEngine;

namespace GiantMoment
{
    public sealed class DemoBootstrap : MonoBehaviour
    {
        enum MonsterState { RangedWarning,RangedRest,Approach,MeleeWarning,MeleeRest }
        sealed class Ball { public Transform View;public Vector3 Position,Direction;public float Age; }
        sealed class Flash { public Transform View;public float Age,Life,Size; }
        readonly List<Ball> balls=new List<Ball>();readonly List<Flash> flashes=new List<Flash>();
        readonly StrokeGate leftStroke=new StrokeGate(),rightStroke=new StrokeGate();
        public DemoConfig Settings=new DemoConfig();
        public readonly BattleSession Session=new BattleSession();
        public readonly MotionClock Clock=new MotionClock();
        public GeometryWorld World{get;private set;}
        public HeroFrame Frame{get;private set;}
        public string Hint{get;private set;}
        public string MonsterAction{get;private set;}
        public bool ShowDebug{get;private set;}
        public bool UsesExternalFrames{get;set;}
        HeroInput input;GameHud hud;PrototypeAudio audio;
        MonsterState monsterState;float stateTime,hitFlash,deathTime,beamTime;
        Vector3 attackTarget,previousLeft,previousRight;
        int shots;LineRenderer beam,aimPreview;SessionPhase previousPhase;
        Color enemyColor=new Color(0.43f,0.055f,0.075f);
        public int ProjectileCount{get{return balls.Count;}}
        public Vector3 TargetCenter{get{return World.Kaiju.position+new Vector3(0,1.05f,-0.08f);}}

        void Awake()
        {
            Application.targetFrameRate=90;
            if(Settings==null)Settings=new DemoConfig();
            Clock.Minimum=Settings.MinimumWorldSpeed;Clock.FullSpeed=Settings.FullSpeedMotion;Clock.Response=Settings.TimeResponse;
            World=new GeometryWorld(transform);
            input=new HeroInput(World.Camera,World.LeftHand,World.RightHand);
            audio=new PrototypeAudio(gameObject);
            var line=new GameObject("Single cast beam");line.transform.SetParent(transform,false);
            beam=line.AddComponent<LineRenderer>();beam.sharedMaterial=World.Energy;
            beam.positionCount=2;beam.startWidth=0.075f;beam.endWidth=0.045f;beam.enabled=false;
            beam.numCapVertices=3;
            var previewObject=new GameObject("Beam aim preview");previewObject.transform.SetParent(transform,false);
            aimPreview=previewObject.AddComponent<LineRenderer>();aimPreview.sharedMaterial=World.Energy;
            aimPreview.positionCount=2;aimPreview.startWidth=0.004f;aimPreview.endWidth=0.004f;aimPreview.enabled=false;
            Frame=input.Sample(1f/90,false);hud=new GameHud(this);ResetState(false);
        }
        public void StartBattle(){ResetState(true);}
        void ResetState(bool start)
        {
            ClearBalls();foreach(var flash in flashes)if(flash.View!=null)Destroy(flash.View.gameObject);flashes.Clear();
            Session.Reset(start);Clock.Reset();leftStroke.Reset();rightStroke.Reset();input.Reset();
            Frame=input.Sample(1f/90,false);
            World.Kaiju.position=new Vector3(0,0,3.2f);World.Kaiju.localScale=Vector3.one;World.Kaiju.rotation=Quaternion.identity;
            World.LeftArm.localRotation=Quaternion.identity;World.RightArm.localRotation=Quaternion.identity;
            shots=0;deathTime=0;hitFlash=0;beamTime=0;beam.enabled=false;
            SetMonster(MonsterState.RangedWarning,1.0f);Hint=start?"MOVE TO ADVANCE TIME":"BECOME THE GIANT";
            previousLeft=World.LeftHand.position;previousRight=World.RightHand.position;previousPhase=Session.Phase;
            SetCursor(start&&!Frame.XR);hud.ClearDamage();
        }
        void SetCursor(bool locked){Cursor.lockState=locked?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!locked;}
        public void PauseOrResume()
        {
            Session.TogglePause();input.Rebase();SetCursor(Session.Active&&!Frame.XR);
        }
        void Update()
        {
            if(UsesExternalFrames)return;
            float real=Time.unscaledDeltaTime;
            AdvanceFrame(input.Sample(real,Session.Active),real);
        }
        // Explicit simulation boundary for deterministic integration tests and future replay.
        // Production input still comes exclusively from HeroInput.Sample in Update.
        public void AdvanceFrame(HeroFrame frame,float real)
        {
            if(frame==null)throw new ArgumentNullException(nameof(frame));
            Frame=frame;
            World.Camera.transform.localPosition=frame.Head;World.Camera.transform.localRotation=frame.HeadRotation;
            World.LeftHand.localPosition=frame.Left;World.LeftHand.localRotation=frame.LeftRotation;
            World.RightHand.localPosition=frame.Right;World.RightHand.localRotation=frame.RightRotation;
            if(Frame.Diagnostics)ShowDebug=!ShowDebug;
            // Menu is also Start on controllers: handle the state before Pause.
            if(Frame.Restart){StartBattle();return;}
            if(Session.Phase==SessionPhase.Ready&&Frame.Start){StartBattle();return;}
            if((Session.Phase==SessionPhase.Won||Session.Phase==SessionPhase.Lost)&&Frame.Start){StartBattle();return;}
            if(Session.Phase==SessionPhase.Playing&&(Frame.Pause||(Session.Paused&&Frame.Start)))PauseOrResume();
            double step=Clock.Tick(real,Frame.HeadSpeed,Frame.LeftSpeed,Frame.RightSpeed,!Session.Active,Frame.Valid,Frame.FastForward);
            World.Guard.gameObject.SetActive(Session.Active&&Frame.Guard);
            if(Session.Active&&Frame.Valid)
            {
                HandleHero();
                if(Session.Active){TickMonster((float)step);if(Session.Active)TickBalls((float)step);}
            }
            if(Session.Phase!=previousPhase)
            {
                ClearBalls();SetCursor(false);
                if(Session.Phase==SessionPhase.Won){Hint="THREAT ELIMINATED";audio.Play(SoundKind.Win);}
                else if(Session.Phase==SessionPhase.Lost)Hint="TRY A DIFFERENT SEQUENCE";
                previousPhase=Session.Phase;
            }
            TickPresentation(Mathf.Min(real,0.05f));
            previousLeft=World.LeftHand.position;previousRight=World.RightHand.position;
            hud.Tick();
        }
        void HandleHero()
        {
            Punch(World.LeftHand,previousLeft,Frame.LeftSpeed,Frame.LeftIntent,leftStroke);
            Punch(World.RightHand,previousRight,Frame.RightSpeed,Frame.RightIntent,rightStroke);
            if(Frame.Beam)
            {
                if(!Frame.BeamReady){Hint="BRING BOTH HANDS TOGETHER IN FRONT OF YOUR CHEST";return;}
                if(!Session.TryBeam()){Hint="LIGHT BEAM ALREADY SPENT";return;}
                Vector3 origin=World.RightHand.position;
                Vector3 direction=Frame.XR?World.RightHand.forward:World.Camera.transform.forward;
                Vector3 end=origin+direction*12;double t;
                if(RulesMath.SegmentSphere(HeroInput.ToCore(origin),HeroInput.ToCore(end),HeroInput.ToCore(TargetCenter),0.47,out t))
                {end=Vector3.Lerp(origin,end,(float)t);DamageEnemy(2,false,end);}
                else Hint="BEAM MISSED - AIM AT THE KAIJU";
                beam.SetPosition(0,origin);beam.SetPosition(1,end);beam.enabled=true;beamTime=0.22f;
                audio.Play(SoundKind.Beam);Haptic(false,0.5f);
            }
        }
        void Punch(Transform fist,Vector3 previous,float speed,bool intent,StrokeGate gate)
        {
            double t;bool contact=RulesMath.SegmentSphere(HeroInput.ToCore(previous),HeroInput.ToCore(fist.position),HeroInput.ToCore(TargetCenter),0.46,out t);
            bool forward=Vector3.Dot(fist.position-previous,TargetCenter-previous)>0;
            if(gate.TryHit(intent,speed,contact&&forward))
            {
                DamageEnemy(1,true,Vector3.Lerp(previous,fist.position,(float)t));
                Haptic(fist==World.LeftHand,0.65f);audio.Play(SoundKind.Punch);
            }
        }
        void DamageEnemy(int amount,bool punch,Vector3 point)
        {
            if(!Session.HitEnemy(amount,punch))return;
            hitFlash=0.14f;Burst(point,World.Energy,0.18f);Hint=punch?"PUNCH CONNECTED":"LIGHT BEAM HIT";
        }
        void SetMonster(MonsterState state,float time)
        {
            monsterState=state;stateTime=time;
            attackTarget=Frame!=null?Frame.Head+Vector3.down*0.12f:new Vector3(0,1.53f,0);
        }
        void TickMonster(float dt)
        {
            if(dt<=0)return;
            stateTime-=dt;
            switch(monsterState)
            {
                case MonsterState.RangedWarning:
                    MonsterAction="ENERGY SHOT INCOMING";
                    if(stateTime<=0){SpawnBall(World.Mouth.position,(attackTarget-World.Mouth.position).normalized);shots++;SetMonster(MonsterState.RangedRest,1.0f);}
                    break;
                case MonsterState.RangedRest:
                    MonsterAction="WATCH THE PROJECTILE";
                    if(stateTime<=0)SetMonster(shots<2?MonsterState.RangedWarning:MonsterState.Approach,shots<2?1.0f:0);
                    break;
                case MonsterState.Approach:
                    MonsterAction="KAIJU APPROACHING - PREPARE TO PUNCH";
                    World.Kaiju.position=Vector3.MoveTowards(World.Kaiju.position,new Vector3(0,0,0.93f),dt*Settings.ApproachSpeed);
                    if(World.Kaiju.position.z<=0.94f)SetMonster(MonsterState.MeleeWarning,1.0f);
                    break;
                case MonsterState.MeleeWarning:
                    MonsterAction="CLAW ATTACK - SIDESTEP OR CROUCH";
                    if(stateTime<=0)
                    {
                        if(Vector3.Distance(Frame.Head+Vector3.down*0.12f,attackTarget)<0.29f)HurtPlayer();
                        else Hint="CLAW DODGED";
                        SetMonster(MonsterState.MeleeRest,1.15f);
                    }
                    break;
                case MonsterState.MeleeRest:
                    MonsterAction="COUNTER WITH A PUNCH";
                    if(stateTime<=0)SetMonster(MonsterState.MeleeWarning,1.0f);
                    break;
            }
            float arm=monsterState==MonsterState.MeleeWarning?-75:monsterState==MonsterState.RangedWarning?-35:0;
            World.LeftArm.localRotation=Quaternion.Slerp(World.LeftArm.localRotation,Quaternion.Euler(arm,0,-8),Mathf.Clamp01(dt*8));
            World.RightArm.localRotation=Quaternion.Slerp(World.RightArm.localRotation,Quaternion.Euler(arm,0,8),Mathf.Clamp01(dt*8));
            World.Head.localRotation=Quaternion.Euler(Mathf.Sin((float)Clock.Elapsed*2)*3,0,0);
        }
        void SpawnBall(Vector3 origin,Vector3 direction)
        {
            var view=World.Shape("Swept energy projectile",PrimitiveType.Sphere,transform,origin,Vector3.one*0.10f,World.Threat);
            balls.Add(new Ball{View=view,Position=origin,Direction=direction});audio.Play(SoundKind.Shot);
        }
        void TickBalls(float dt)
        {
            for(int i=balls.Count-1;i>=0;i--)
            {
                var ball=balls[i];Vector3 next=ball.Position+ball.Direction*(dt*Settings.ProjectileSpeed);
                double guardT=double.PositiveInfinity,headT=double.PositiveInfinity,chestT=double.PositiveInfinity,value;
                if(Frame.Guard&&RulesMath.SegmentSphere(HeroInput.ToCore(ball.Position),HeroInput.ToCore(next),HeroInput.ToCore(World.LeftHand.position+World.Camera.transform.forward*0.10f),0.36,out value))guardT=value;
                if(RulesMath.SegmentSphere(HeroInput.ToCore(ball.Position),HeroInput.ToCore(next),HeroInput.ToCore(Frame.Head),0.20,out value))headT=value;
                if(RulesMath.SegmentSphere(HeroInput.ToCore(ball.Position),HeroInput.ToCore(next),HeroInput.ToCore(Frame.Head+Vector3.down*0.23f),0.25,out value))chestT=value;
                double playerT=Math.Min(headT,chestT);bool blocked=!double.IsPositiveInfinity(guardT)&&guardT<=playerT;
                bool hit=blocked||!double.IsPositiveInfinity(playerT);
                if(hit)
                {
                    if(blocked){Session.Block();Hint="BLOCKED";Burst(Vector3.Lerp(ball.Position,next,(float)guardT),World.Energy,0.20f);audio.Play(SoundKind.Block);Haptic(true,0.45f);}
                    else HurtPlayer();
                    Destroy(ball.View.gameObject);balls.RemoveAt(i);continue;
                }
                ball.Position=next;ball.Age+=dt;ball.View.position=next;
                if(ball.Age>12||next.z<-4){Destroy(ball.View.gameObject);balls.RemoveAt(i);}
                if(!Session.Active)break;
            }
        }
        void HurtPlayer()
        {
            if(!Session.Hurt(Clock.Elapsed))return;
            Hint="HIT - USE YOUR POSITION, NOT JUST YOUR HANDS";hud.Damage();audio.Play(SoundKind.Hurt);
        }
        void Burst(Vector3 point,Material material,float size)
        {
            Transform view=World.Shape("Impact",PrimitiveType.Sphere,transform,point,Vector3.one*0.03f,material);
            flashes.Add(new Flash{View=view,Life=0.22f,Size=size});
        }
        void TickPresentation(float real)
        {
            aimPreview.enabled=Session.Active&&Frame.Valid&&Frame.BeamReady&&Session.Beams>0;
            if(aimPreview.enabled)
            {
                Vector3 origin=World.RightHand.position;
                Vector3 direction=Frame.XR?World.RightHand.forward:World.Camera.transform.forward;
                Vector3 end=origin+direction*8;double aimHit;
                if(RulesMath.SegmentSphere(HeroInput.ToCore(origin),HeroInput.ToCore(end),HeroInput.ToCore(TargetCenter),0.47,out aimHit))end=Vector3.Lerp(origin,end,(float)aimHit);
                aimPreview.SetPosition(0,origin);aimPreview.SetPosition(1,end);
            }
            // Event feedback intentionally uses real time so confirmed hits stay readable.
            hitFlash=Mathf.Max(0,hitFlash-real);
            Color color=hitFlash>0?new Color(0.9f,0.96f,1):enemyColor;
            if(Session.Active&&(monsterState==MonsterState.RangedWarning||monsterState==MonsterState.MeleeWarning)&&hitFlash<=0)
                color=Color.Lerp(enemyColor,new Color(0.72f,0.19f,0.075f),(Mathf.Sin((float)Clock.Elapsed*12)+1)*0.22f);
            if(World.EnemyMaterial.HasProperty("_BaseColor"))World.EnemyMaterial.SetColor("_BaseColor",color);if(World.EnemyMaterial.HasProperty("_Color"))World.EnemyMaterial.SetColor("_Color",color);
            if(beamTime>0){beamTime-=real;beam.startWidth=Mathf.Max(0.005f,beamTime/0.22f*0.075f);if(beamTime<=0)beam.enabled=false;}
            for(int i=flashes.Count-1;i>=0;i--)
            {
                Flash flash=flashes[i];flash.Age+=real;flash.View.localScale=Vector3.one*Mathf.Lerp(0.02f,flash.Size,flash.Age/flash.Life);
                if(flash.Age>=flash.Life){Destroy(flash.View.gameObject);flashes.RemoveAt(i);}
            }
            if(Session.Phase==SessionPhase.Won)
            {
                deathTime=Mathf.Min(1,deathTime+real*1.8f);
                World.Kaiju.localScale=new Vector3(1,1-deathTime*0.92f,1);
            }
        }
        void ClearBalls(){foreach(var ball in balls)if(ball.View!=null)Destroy(ball.View.gameObject);balls.Clear();}
        void Haptic(bool left,float strength)
        {
            var d=UnityEngine.XR.InputDevices.GetDeviceAtXRNode(left?UnityEngine.XR.XRNode.LeftHand:UnityEngine.XR.XRNode.RightHand);
            if(d.isValid)d.SendHapticImpulse(0,strength,0.08f);
        }
        void OnApplicationFocus(bool focus)
        {
            if(input==null)return;input.Rebase();
            if(!focus&&Session.Active){Session.TogglePause();SetCursor(false);}
        }
        void OnGUI(){if(hud!=null&&!Frame.XR)hud.Draw();}
        void OnDestroy(){SetCursor(false);if(audio!=null)audio.Dispose();if(World!=null)World.Dispose();}
    }
}
