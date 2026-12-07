using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using XRDevice = UnityEngine.XR.InputDevice;
using XRUsages = UnityEngine.XR.CommonUsages;

namespace GiantMoment
{
    public sealed class HeroFrame
    {
        public Vector3 Head,Left,Right;
        public Quaternion HeadRotation,LeftRotation,RightRotation;
        public float HeadSpeed,LeftSpeed,RightSpeed;
        public bool LeftIntent,RightIntent,Guard,Beam,Start,Pause,Restart,FastForward,Diagnostics;
        public bool XR,Valid,BeamReady;
    }

    // Both backends supply the same poses. Desktop attacks animate virtual hands;
    // they are a training approximation, not evidence of tested VR gestures.
    public sealed class HeroInput
    {
        readonly Camera camera;
        readonly Transform left,right;
        readonly List<XRInputSubsystem> subsystems=new List<XRInputSubsystem>();
        Vector3 lastHead,lastLeft,lastRight,lean;
        float yaw,pitch,leftPunch=-1,rightPunch=-1;
        bool sampled,lastTrigger,lastMenu,lastRetry,originSet;
        float heightOffset;
        public HeroFrame Frame=new HeroFrame();
        public HeroInput(Camera c,Transform l,Transform r){camera=c;left=l;right=r;Reset();}
        public void Reset()
        {
            sampled=false;lean=Vector3.zero;yaw=0;pitch=10;leftPunch=-1;rightPunch=-1;
            lastTrigger=false;lastMenu=false;lastRetry=false;
        }
        public void Rebase(){sampled=false;}
        public HeroFrame Sample(float realDelta,bool playing)
        {
            var f=new HeroFrame();f.XR=XRSettings.isDeviceActive;
            if(f.XR)ReadXR(f);else ReadDesktop(f,realDelta,playing);
            camera.transform.localPosition=f.Head;camera.transform.localRotation=f.HeadRotation;
            left.localPosition=f.Left;right.localPosition=f.Right;
            left.localRotation=f.LeftRotation;right.localRotation=f.RightRotation;
            f.BeamReady=GiantMoment.Core.BeamPose.Ready(ToCore(Quaternion.Inverse(f.HeadRotation)*(f.Left-f.Head)),ToCore(Quaternion.Inverse(f.HeadRotation)*(f.Right-f.Head)));
            bool validSample=sampled&&realDelta>0.00001f&&realDelta<=0.25f&&f.Valid;
            if(validSample)
            {
                float hs=Vector3.Distance(f.Head,lastHead),ls=Vector3.Distance(f.Left,lastLeft),rs=Vector3.Distance(f.Right,lastRight);
                // A tracking discontinuity is not a deliberate giant movement.
                if(Mathf.Max(hs,Mathf.Max(ls,rs))<0.65f)
                {f.HeadSpeed=hs/realDelta;f.LeftSpeed=ls/realDelta;f.RightSpeed=rs/realDelta;}
            }
            lastHead=f.Head;lastLeft=f.Left;lastRight=f.Right;sampled=f.Valid;Frame=f;return f;
        }
        void ReadDesktop(HeroFrame f,float dt,bool playing)
        {
            var k=Keyboard.current;var m=Mouse.current;
            f.Valid=Application.isFocused;f.HeadRotation=Quaternion.identity;f.LeftRotation=Quaternion.identity;f.RightRotation=Quaternion.identity;
            if(k==null)
            {
                // Keep a usable neutral rig when a keyboard is absent (e.g. batch tests/unplug).
                f.Valid=false;f.Head=new Vector3(0,1.65f,0);
                f.HeadRotation=Quaternion.Euler(pitch,yaw,0);f.LeftRotation=f.RightRotation=f.HeadRotation;
                f.Left=f.Head+f.HeadRotation*new Vector3(-0.23f,-0.20f,0.50f);f.Right=f.Head+f.HeadRotation*new Vector3(0.23f,-0.20f,0.50f);
                return;
            }
            f.Start=k.enterKey.wasPressedThisFrame;
            f.Pause=k.escapeKey.wasPressedThisFrame;
            f.Restart=k.rKey.wasPressedThisFrame;
            f.Diagnostics=k.tabKey.wasPressedThisFrame;
            f.FastForward=playing&&k.spaceKey.isPressed;
            bool control=playing&&Cursor.lockState==CursorLockMode.Locked;
            if(control)
            {
                Vector2 delta=m!=null?m.delta.ReadValue():Vector2.zero;
                yaw=Mathf.Clamp(yaw+delta.x*0.09f,-75,75);pitch=Mathf.Clamp(pitch-delta.y*0.09f,-45,45);
                float x=(k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0);
                float z=(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0);
                lean.x=Mathf.Clamp(lean.x+x*dt*0.8f,-0.55f,0.55f);
                lean.z=Mathf.Clamp(lean.z+z*dt*0.65f,-0.3f,0.3f);
            }
            lean.y=Mathf.MoveTowards(lean.y,control&&k.cKey.isPressed?-0.48f:0,dt*2.5f);
            f.Head=new Vector3(lean.x,1.65f+lean.y,lean.z);
            f.HeadRotation=Quaternion.Euler(pitch,yaw,0);
            bool beamPose=control&&k.fKey.isPressed;
            f.Guard=control&&m!=null&&m.rightButton.isPressed&&!beamPose;
            f.Beam=beamPose&&m!=null&&m.leftButton.wasPressedThisFrame;
            if(control&&!beamPose&&m!=null&&m.leftButton.wasPressedThisFrame&&rightPunch<0)rightPunch=0;
            if(control&&!beamPose&&k.qKey.wasPressedThisFrame&&leftPunch<0)leftPunch=0;
            if(leftPunch>=0)leftPunch+=dt;if(rightPunch>=0)rightPunch+=dt;
            if(leftPunch>0.36f)leftPunch=-1;if(rightPunch>0.36f)rightPunch=-1;
            f.LeftIntent=control&&leftPunch>=0;f.RightIntent=control&&rightPunch>=0;
            Vector3 lp=new Vector3(-0.23f,-0.20f,0.50f),rp=new Vector3(0.23f,-0.20f,0.50f);
            if(f.Guard)lp=new Vector3(0,-0.13f,0.62f);
            if(beamPose){lp=new Vector3(0.02f,-0.22f,0.50f);rp=new Vector3(0.10f,-0.16f,0.53f);}
            lp.z+=PunchOffset(leftPunch);rp.z+=PunchOffset(rightPunch);
            f.Left=f.Head+f.HeadRotation*lp;f.Right=f.Head+f.HeadRotation*rp;
            f.LeftRotation=f.HeadRotation*Quaternion.Euler(0,0,f.Guard?-55:0);
            f.RightRotation=f.HeadRotation;
        }
        static float PunchOffset(float t)
        {
            if(t<0)return 0;
            return t<0.13f?Mathf.SmoothStep(0,0.68f,t/0.13f):Mathf.SmoothStep(0.68f,0,(t-0.13f)/0.23f);
        }
        void ReadXR(HeroFrame f)
        {
            if(!originSet)
            {
                SubsystemManager.GetSubsystems(subsystems);bool floor=false;
                foreach(var system in subsystems)floor|=system.TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor);
                heightOffset=floor?0:1.65f;originSet=true;
            }
            XRDevice h=InputDevices.GetDeviceAtXRNode(XRNode.Head);
            XRDevice l=InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            XRDevice r=InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            Vector3 hp,lp,rp;Quaternion hr,lr,rr;
            bool head=Pose(h,out hp,out hr),leftOk=Pose(l,out lp,out lr),rightOk=Pose(r,out rp,out rr);
            Vector3 offset=Vector3.up*heightOffset;
            f.Head=head?hp+offset:Frame.Head;f.Left=leftOk?lp+offset:Frame.Left;f.Right=rightOk?rp+offset:Frame.Right;
            f.HeadRotation=head?hr:Frame.HeadRotation;f.LeftRotation=leftOk?lr:Frame.LeftRotation;f.RightRotation=rightOk?rr:Frame.RightRotation;
            f.Valid=head&&leftOk&&rightOk&&Application.isFocused;
            f.LeftIntent=Button(l,XRUsages.gripButton);f.RightIntent=Button(r,XRUsages.gripButton);
            bool trigger=Button(r,XRUsages.triggerButton),menu=Button(l,XRUsages.primaryButton),retry=Button(r,XRUsages.primaryButton);
            f.Beam=trigger&&!lastTrigger;f.Start=menu&&!lastMenu;f.Pause=f.Start;f.Restart=retry&&!lastRetry;
            lastTrigger=trigger;lastMenu=menu;lastRetry=retry;
            Vector3 local=Quaternion.Inverse(hr)*(lp-hp);
            f.Guard=Button(l,XRUsages.triggerButton)&&local.z>0.12f&&local.z<0.85f&&local.y>-0.6f&&local.y<0.15f;
        }
        static bool Pose(XRDevice d,out Vector3 p,out Quaternion q)
        {
            p=Vector3.zero;q=Quaternion.identity;bool tracked;
            if(!d.isValid)return false;
            if(d.TryGetFeatureValue(XRUsages.isTracked,out tracked)&&!tracked)return false;
            bool a=d.TryGetFeatureValue(XRUsages.devicePosition,out p),b=d.TryGetFeatureValue(XRUsages.deviceRotation,out q);
            return a&&b;
        }
        static bool Button(XRDevice d,InputFeatureUsage<bool> key){bool value;return d.TryGetFeatureValue(key,out value)&&value;}
        public static GiantMoment.Core.Vec3 ToCore(Vector3 v){return new GiantMoment.Core.Vec3(v.x,v.y,v.z);}
    }
}
