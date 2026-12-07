using System;
namespace GiantMoment.Core
{
    public struct Vec3
    {
        public double X,Y,Z;
        public Vec3(double x,double y,double z){X=x;Y=y;Z=z;}
        public static Vec3 operator +(Vec3 a,Vec3 b){return new Vec3(a.X+b.X,a.Y+b.Y,a.Z+b.Z);}
        public static Vec3 operator -(Vec3 a,Vec3 b){return new Vec3(a.X-b.X,a.Y-b.Y,a.Z-b.Z);}
        public static Vec3 operator *(Vec3 a,double b){return new Vec3(a.X*b,a.Y*b,a.Z*b);}
        public double SqrMagnitude{get{return X*X+Y*Y+Z*Z;}}
        public double Magnitude{get{return Math.Sqrt(SqrMagnitude);}}
        public static double Dot(Vec3 a,Vec3 b){return a.X*b.X+a.Y*b.Y+a.Z*b.Z;}
    }
    public static class RulesMath
    {
        public static double Clamp(double v,double min,double max){return Math.Max(min,Math.Min(max,v));}
        public static bool Finite(double v){return !double.IsNaN(v)&&!double.IsInfinity(v);}
        // Earliest swept intersection, including a stationary segment starting inside.
        public static bool SegmentSphere(Vec3 from,Vec3 to,Vec3 center,double radius,out double fraction)
        {
            fraction=0;if(radius<0||!Finite(radius))return false;
            Vec3 offset=from-center,delta=to-from;double c=offset.SqrMagnitude-radius*radius;
            if(c<=0)return true;double a=delta.SqrMagnitude;if(a<1e-12)return false;
            double b=Vec3.Dot(offset,delta),d=b*b-a*c;if(d<0)return false;
            double t=(-b-Math.Sqrt(d))/a;if(t<0||t>1||!Finite(t))return false;
            fraction=t;return true;
        }
    }
    public sealed class MotionClock
    {
        public double Minimum=0.025,DeadZone=0.025,FullSpeed=0.85,Response=12;
        public double Scale{get;private set;}public double Elapsed{get;private set;}public double WorldDelta{get;private set;}
        public MotionClock(){Reset();}
        public void Reset(){Scale=Minimum;Elapsed=0;WorldDelta=0;}
        public void Rebase(){Scale=Minimum;WorldDelta=0;}
        public double Tick(double dt,double head,double left,double right,bool paused,bool valid,bool fast)
        {
            WorldDelta=0;if(!RulesMath.Finite(dt)||dt<=0||dt>0.25){Rebase();return 0;}
            if(paused||!valid)return 0;dt=Math.Min(dt,0.05);
            double motion=Math.Max(Safe(head)*1.35,Math.Max(Safe(left),Safe(right)));
            double amount=RulesMath.Clamp((motion-DeadZone)/Math.Max(0.001,FullSpeed-DeadZone),0,1);
            double target=fast?1:Minimum+(1-Minimum)*amount;
            Scale=RulesMath.Clamp(Scale+(target-Scale)*(1-Math.Exp(-Response*dt)),Minimum,1);
            WorldDelta=dt*Scale;Elapsed+=WorldDelta;return WorldDelta;
        }
        static double Safe(double n){return RulesMath.Finite(n)?Math.Max(0,n):0;}
    }
    public sealed class StrokeGate
    {
        bool spent;
        public bool TryHit(bool intent,double speed,bool touching)
        {
            if(!intent){spent=false;return false;}if(spent||!RulesMath.Finite(speed)||speed<0.32||!touching)return false;
            spent=true;return true;
        }
        public void Reset(){spent=false;}
    }
    public enum SessionPhase{Ready,Playing,Won,Lost}
    public sealed class BattleSession
    {
        public SessionPhase Phase{get;private set;}public int PlayerHealth{get;private set;}
        public int EnemyHealth{get;private set;}public int Beams{get;private set;}
        public int Blocks{get;private set;}public int Punches{get;private set;}public bool Paused{get;private set;}
        double hurtUntil;
        public BattleSession(){Reset(false);}
        public void Reset(bool start){PlayerHealth=3;EnemyHealth=4;Beams=1;Blocks=0;Punches=0;hurtUntil=-1;Paused=false;Phase=start?SessionPhase.Playing:SessionPhase.Ready;}
        public bool Active{get{return Phase==SessionPhase.Playing&&!Paused;}}
        public void TogglePause(){if(Phase==SessionPhase.Playing)Paused=!Paused;}
        public bool TryBeam(){if(!Active||Beams<=0)return false;Beams--;return true;}
        public bool HitEnemy(int amount,bool punch){if(!Active||amount<=0)return false;EnemyHealth=Math.Max(0,EnemyHealth-amount);if(punch)Punches++;if(EnemyHealth==0)Phase=SessionPhase.Won;return true;}
        public bool Hurt(double time){if(!Active||!RulesMath.Finite(time)||time<0||time<hurtUntil)return false;PlayerHealth=Math.Max(0,PlayerHealth-1);hurtUntil=time+0.45;if(PlayerHealth==0)Phase=SessionPhase.Lost;return true;}
        public bool Block(){if(!Active)return false;Blocks++;return true;}
    }
    public static class BeamPose
    {
        public static bool Ready(Vec3 left,Vec3 right)
        {
            return Math.Abs(left.X)<0.55&&Math.Abs(right.X)<0.55&&(left-right).Magnitude<0.30&&left.Z>0.12&&right.Z>0.12&&left.Z<0.85&&right.Z<0.85
                &&left.Y>-0.65&&right.Y>-0.65&&left.Y<0.15&&right.Y<0.15;
        }
    }
}
