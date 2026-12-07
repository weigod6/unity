#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.IO;
using GiantMoment.Core;
using UnityEngine;

namespace GiantMoment
{
    // Opt-in build smoke test: real player/rendering, injected poses, no claim of OS/XR input coverage.
    public sealed class DevelopmentSmoke : MonoBehaviour
    {
        DemoBootstrap game;
        string output;
        bool failed;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            var args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"--smoke-test");
            if(index<0)return;
            var obj=new GameObject("Opt-in development smoke test");
            var runner=obj.AddComponent<DevelopmentSmoke>();
            runner.output=index+1<args.Length?args[index+1]:Path.Combine(Application.persistentDataPath,"Smoke");
        }
        HeroFrame Pose(bool fast=false)
        {
            var head=new Vector3(0,1.65f,0);var rotation=Quaternion.Euler(10,0,0);
            return new HeroFrame{Valid=true,FastForward=fast,Head=head,
                Left=head+rotation*new Vector3(-0.23f,-0.20f,0.50f),Right=head+rotation*new Vector3(0.23f,-0.20f,0.50f),
                HeadRotation=rotation,LeftRotation=rotation,RightRotation=rotation};
        }
        void Step(HeroFrame f,int n=1){for(int i=0;i<n;i++)game.AdvanceFrame(f,1f/90);}
        void Check(bool result,string message)
        {
            failed|=!result;Debug.Log("SMOKE "+(result?"PASS ":"FAIL ")+message);
        }
        void Punch()
        {
            Step(Pose());var f=Pose();f.RightIntent=true;f.RightSpeed=3;f.Right=game.TargetCenter;Step(f);
        }
        IEnumerator Capture(string name)
        {
            yield return null;
            yield return new WaitForEndOfFrame();
            var image=ScreenCapture.CaptureScreenshotAsTexture();
            bool visible=false;var pixels=image.GetPixels32();
            for(int i=0;i<pixels.Length;i+=97)if(pixels[i].r>12||pixels[i].g>12||pixels[i].b>12){visible=true;break;}
            Check(visible,"non-black rendering: "+name);
            File.WriteAllBytes(Path.Combine(output,name+".png"),image.EncodeToPNG());
            Destroy(image);yield return null;
        }
        IEnumerator Start()
        {
            Directory.CreateDirectory(output);
            Application.runInBackground=true;
            yield return null;
            game=FindFirstObjectByType<DemoBootstrap>();
            Check(game!=null,"bootstrap present");if(game==null){Application.Quit(1);yield break;}
            game.UsesExternalFrames=true;
            while(!UnityEngine.Rendering.SplashScreen.isFinished)yield return null;
            yield return new WaitForSecondsRealtime(0.5f);
            yield return Capture("01-ready");
            game.StartBattle();Step(Pose(),90);Check(game.Clock.Elapsed<0.03,"stillness slow time");
            var moving=Pose();moving.RightSpeed=1;Step(moving,90);Check(game.Clock.Scale>0.99,"motion advances world time");
            game.StartBattle();var guard=Pose(true);guard.Guard=true;guard.Left=new Vector3(0,1.52f,0.62f);
            Step(guard,165);yield return Capture("02-guard");
            Step(guard,375);Check(game.Session.Blocks==2&&game.Session.PlayerHealth==3,"two ranged shots blocked");
            game.StartBattle();Step(Pose(true),1600);Check(game.Session.Phase==SessionPhase.Lost,"unguarded encounter loses");
            yield return Capture("03-defeat");
            game.StartBattle();game.World.Kaiju.position=new Vector3(0,0,0.93f);Punch();Punch();
            Check(game.Session.EnemyHealth==2,"two punches damage monster");
            var f=Pose();f.BeamReady=true;f.Beam=true;f.Right=game.TargetCenter-Vector3.forward*0.5f;
            f.HeadRotation=Quaternion.LookRotation((game.TargetCenter-f.Right).normalized);
            Step(f);Check(game.Session.Phase==SessionPhase.Won&&game.Session.Beams==0,"beam completes victory");
            yield return Capture("04-victory");
            game.StartBattle();Step(Pose());yield return Capture("05-gameplay");
            File.WriteAllText(Path.Combine(output,"smoke-result.json"),"{\"passed\":"+(!failed?"true":"false")+",\"input\":\"injected poses, not OS or XR\",\"editor\":\""+Application.unityVersion+"\"}");
            Debug.Log("SMOKE COMPLETE "+(!failed?"PASS":"FAIL"));Application.Quit(failed?1:0);
        }
    }
}
#endif
