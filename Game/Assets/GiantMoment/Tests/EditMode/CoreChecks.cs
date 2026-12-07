using System;
using GiantMoment.Core;
namespace GiantMoment.Tests
{
    public static class CoreChecks
    {
        public static void Run(Action<string,bool> check)
        {
            var clock=new MotionClock();
            for(int i=0;i<120;i++)clock.Tick(1.0/60,0,0,0,false,true,false);
            check("stillness stays at minimum",Math.Abs(clock.Scale-clock.Minimum)<1e-8);
            check("still world advances slowly",clock.Elapsed>0&&clock.Elapsed<0.06);
            for(int i=0;i<120;i++)clock.Tick(1.0/60,0,0,2,false,true,false);
            check("deliberate movement approaches normal time",clock.Scale>0.999&&clock.Scale<=1);
            double elapsed=clock.Elapsed;
            check("pause has zero step",clock.Tick(0.02,1,1,1,true,true,false)==0&&clock.Elapsed==elapsed);
            check("invalid tracking has zero step",clock.Tick(0.02,1,1,1,false,false,false)==0&&clock.Elapsed==elapsed);
            check("zero dt does not advance",clock.Tick(0,1,1,1,false,true,false)==0&&clock.Elapsed==elapsed);
            check("large discontinuity rebases",clock.Tick(0.6,1,1,1,false,true,false)==0&&clock.Scale==clock.Minimum);
            clock.Tick(0.02,double.NaN,double.PositiveInfinity,-1,false,true,false);
            check("invalid speeds cannot poison clock",RulesMath.Finite(clock.Scale)&&clock.Scale>=clock.Minimum);
            check("negative dt is rejected",clock.Tick(-1,0,0,0,false,true,false)==0);
            for(int i=0;i<120;i++)clock.Tick(1.0/60,0,0,0,false,true,true);
            check("explicit debug override is normal time",clock.Scale>0.999);
            clock.Reset();check("reset clears elapsed and scale",clock.Elapsed==0&&clock.Scale==clock.Minimum);
            var c60=new MotionClock();var c120=new MotionClock();
            for(int i=0;i<60;i++)c60.Tick(1.0/60,1,0,0,false,true,false);
            for(int i=0;i<120;i++)c120.Tick(1.0/120,1,0,0,false,true,false);
            check("smoothing is frame-rate independent",Math.Abs(c60.Scale-c120.Scale)<1e-8);
            check("integrated time stays close across frame rates",Math.Abs(c60.Elapsed-c120.Elapsed)<0.01);
            var stroke=new StrokeGate();
            check("no intent means no punch",!stroke.TryHit(false,3,true));
            check("slow movement is not a punch",!stroke.TryHit(true,0.1,true));
            check("miss does not consume punch",!stroke.TryHit(true,2,false));
            check("valid punch registers",stroke.TryHit(true,2,true));
            check("contact cannot damage each frame",!stroke.TryHit(true,2,true));
            stroke.TryHit(false,0,false);check("release re-arms punch",stroke.TryHit(true,2,true));
            stroke.Reset();check("NaN velocity cannot punch",!stroke.TryHit(true,double.NaN,true));
            double t;
            check("sweep catches fast crossing",RulesMath.SegmentSphere(new Vec3(-2,0,0),new Vec3(2,0,0),new Vec3(0,0,0),0.5,out t)&&Math.Abs(t-0.375)<1e-9);
            check("sweep behind start is rejected",!RulesMath.SegmentSphere(new Vec3(1,0,0),new Vec3(2,0,0),new Vec3(0,0,0),0.5,out t));
            check("stationary inside hits",RulesMath.SegmentSphere(new Vec3(0,0,0),new Vec3(0,0,0),new Vec3(0,0,0),1,out t)&&t==0);
            check("stationary outside misses",!RulesMath.SegmentSphere(new Vec3(2,0,0),new Vec3(2,0,0),new Vec3(0,0,0),1,out t));
            check("negative radius is rejected",!RulesMath.SegmentSphere(new Vec3(-2,0,0),new Vec3(2,0,0),new Vec3(0,0,0),-1,out t));
            double near,far;
            RulesMath.SegmentSphere(new Vec3(0,0,4),new Vec3(0,0,-1),new Vec3(0,0,0.7),0.3,out near);
            RulesMath.SegmentSphere(new Vec3(0,0,4),new Vec3(0,0,-1),new Vec3(0,0,0),0.2,out far);
            check("guard in front resolves before body",near<far);
            check("beam pose accepts hands near chest",BeamPose.Ready(new Vec3(0,-0.2,0.5),new Vec3(0.1,-0.15,0.53)));
            check("beam pose rejects separated hands",!BeamPose.Ready(new Vec3(-0.4,-0.2,0.5),new Vec3(0.4,-0.2,0.5)));
            check("beam pose rejects hands behind head",!BeamPose.Ready(new Vec3(0,-0.2,-0.1),new Vec3(0.1,-0.2,-0.1)));
            check("beam pose rejects hands far to side",!BeamPose.Ready(new Vec3(2,-0.2,0.5),new Vec3(2.1,-0.2,0.5)));
            var game=new BattleSession();check("ready is not active",!game.Active&&!game.TryBeam());
            game.Reset(true);check("start initializes resources",game.Active&&game.PlayerHealth==3&&game.EnemyHealth==4&&game.Beams==1);
            game.TogglePause();check("pause disables actions",!game.TryBeam()&&!game.HitEnemy(1,true)&&!game.Hurt(0));
            game.TogglePause();check("beam spends once",game.TryBeam()&&!game.TryBeam()&&game.Beams==0);
            check("block records without damage",game.Block()&&game.Blocks==1&&game.PlayerHealth==3);
            check("first hit applies",game.Hurt(0)&&game.PlayerHealth==2);
            check("same-frame hit is debounced",!game.Hurt(0)&&!game.Hurt(0.2)&&game.PlayerHealth==2);
            check("later hit applies",game.Hurt(0.5)&&game.PlayerHealth==1);
            check("lethal hit ends play",game.Hurt(1)&&game.Phase==SessionPhase.Lost&&!game.Active);
            check("ended combat cannot damage enemy",!game.HitEnemy(100,true));
            game.Reset(true);check("restart restores all resources",game.Beams==1&&game.PlayerHealth==3&&game.EnemyHealth==4&&game.Blocks==0&&!game.Paused);
            check("negative world time is rejected",!game.Hurt(-1));
            check("negative damage is rejected",!game.HitEnemy(-1,true));
            check("punch records and damages",game.HitEnemy(1,true)&&game.Punches==1&&game.EnemyHealth==3);
            check("beam damage does not count as punch",game.HitEnemy(2,false)&&game.Punches==1&&game.EnemyHealth==1);
            check("enemy health clamps and victory ends play",game.HitEnemy(20,true)&&game.EnemyHealth==0&&game.Phase==SessionPhase.Won&&!game.Active);
        }
    }
}
