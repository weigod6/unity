using System.Collections;
using GiantMoment.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace GiantMoment.Tests
{
    // These test real Unity objects and combat paths using injected poses, not OS/controller input.
    public class EncounterTests
    {
        GameObject root;
        DemoBootstrap game;
        [SetUp] public void SetUp()
        {
            root=new GameObject("Integration fixture");
            game=root.AddComponent<DemoBootstrap>();game.enabled=false;
        }
        [UnityTearDown] public IEnumerator TearDown()
        {
            Object.Destroy(root);yield return null;
        }
        HeroFrame Pose(bool fast=false)
        {
            return new HeroFrame{Valid=true,FastForward=fast,Head=new Vector3(0,1.65f,0),
                Left=new Vector3(-0.23f,1.33f,0.42f),Right=new Vector3(0.23f,1.33f,0.42f),
                HeadRotation=Quaternion.identity,LeftRotation=Quaternion.identity,RightRotation=Quaternion.identity};
        }
        void Step(HeroFrame f,int count=1){for(int i=0;i<count;i++)game.AdvanceFrame(f,1f/90);}
        void Punch()
        {
            Step(Pose());var f=Pose();f.RightIntent=true;f.RightSpeed=3;
            f.Right=game.TargetCenter;Step(f);
        }
        [Test] public void ProceduralWorldStartsReady()
        {
            Assert.AreEqual(SessionPhase.Ready,game.Session.Phase);
            Assert.NotNull(game.World.Camera);Assert.NotNull(game.World.Kaiju);
            Assert.Greater(root.GetComponentsInChildren<MeshRenderer>().Length,100);
            Assert.IsTrue(game.World.EnemyMaterial.shader.isSupported);
        }
        [Test] public void StillnessSlowsTimeAndMovementAcceleratesIt()
        {
            game.StartBattle();Step(Pose(),90);double slow=game.Clock.Elapsed;
            Assert.Less(slow,0.03);var f=Pose();f.RightSpeed=1;Step(f,90);
            Assert.Greater(game.Clock.Elapsed-slow,0.8);Assert.AreEqual(1,Time.timeScale);
        }
        [Test] public void PauseAndTrackingLossFreezeEnemyAndProjectiles()
        {
            game.StartBattle();Step(Pose(true),120);Assert.Greater(game.ProjectileCount,0);
            game.PauseOrResume();double t=game.Clock.Elapsed;Step(Pose(true),90);Assert.AreEqual(t,game.Clock.Elapsed);
            game.PauseOrResume();var f=Pose(true);f.Valid=false;Step(f,90);Assert.AreEqual(t,game.Clock.Elapsed);
        }
        [Test] public void GuardBlocksBothRangedShots()
        {
            game.StartBattle();var f=Pose(true);f.Guard=true;f.Left=new Vector3(0,1.52f,0.62f);
            Step(f,540);Assert.AreEqual(2,game.Session.Blocks,"HP="+game.Session.PlayerHealth+" time="+game.Clock.Elapsed+" balls="+game.ProjectileCount+" head="+game.Frame.Head+" guard="+game.World.LeftHand.position);Assert.AreEqual(3,game.Session.PlayerHealth);
        }
        [Test] public void UnguardedEncounterLosesAndRestartClearsState()
        {
            game.StartBattle();Step(Pose(true),1600);Assert.AreEqual(SessionPhase.Lost,game.Session.Phase);
            game.StartBattle();Assert.AreEqual(3,game.Session.PlayerHealth);Assert.AreEqual(4,game.Session.EnemyHealth);
            Assert.AreEqual(0,game.ProjectileCount);Assert.AreEqual(1,game.Session.Beams);
        }
        [Test] public void OneStrokeDealsOnlyOneDamageUntilReleased()
        {
            game.StartBattle();game.World.Kaiju.position=new Vector3(0,0,0.93f);Punch();
            Assert.AreEqual(3,game.Session.EnemyHealth);
            var f=Pose();f.RightIntent=true;f.RightSpeed=4;f.Right=game.TargetCenter+Vector3.forward*0.02f;Step(f,4);
            Assert.AreEqual(3,game.Session.EnemyHealth);Punch();Assert.AreEqual(2,game.Session.EnemyHealth);
        }
        [Test] public void TwoPunchesAndBeamWinAndBeamCannotRepeat()
        {
            game.StartBattle();game.World.Kaiju.position=new Vector3(0,0,0.93f);Punch();Punch();
            var f=Pose();f.Beam=true;f.BeamReady=true;f.Right=game.TargetCenter-Vector3.forward*0.5f;
            Step(f);Assert.AreEqual(SessionPhase.Won,game.Session.Phase);Assert.AreEqual(0,game.Session.Beams);
            Step(f);Assert.AreEqual(0,game.Session.EnemyHealth);
        }
        [Test] public void BeamMissSpendsChargeAndInvalidPoseDoesNot()
        {
            game.StartBattle();var f=Pose();f.Beam=true;Step(f);Assert.AreEqual(1,game.Session.Beams);
            f.BeamReady=true;f.HeadRotation=Quaternion.Euler(0,80,0);Step(f);
            Assert.AreEqual(0,game.Session.Beams);Assert.AreEqual(4,game.Session.EnemyHealth);
        }
        [Test] public void ResetClearsGuardBeamAndClock()
        {
            game.StartBattle();var f=Pose(true);f.Guard=true;Step(f,20);Assert.IsTrue(game.World.Guard.gameObject.activeSelf);
            game.StartBattle();Step(Pose());Assert.IsFalse(game.World.Guard.gameObject.activeSelf);
            Assert.Less(game.Clock.Elapsed,0.001);
        }
    }
}
