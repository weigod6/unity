using System;
using System.Collections.Generic;
using UnityEngine;
namespace GiantMoment
{
    public enum SoundKind{Punch,Block,Beam,Shot,Hurt,Win}
    public sealed class PrototypeAudio
    {
        readonly AudioSource source;
        readonly Dictionary<SoundKind,AudioClip> clips=new Dictionary<SoundKind,AudioClip>();
        public PrototypeAudio(GameObject owner)
        {
            source=owner.AddComponent<AudioSource>();source.playOnAwake=false;source.spatialBlend=0;source.volume=0.35f;
            foreach(SoundKind kind in Enum.GetValues(typeof(SoundKind)))clips[kind]=Generate(kind);
        }
        public void Play(SoundKind kind){source.PlayOneShot(clips[kind]);}
        static AudioClip Generate(SoundKind kind)
        {
            const int rate=22050;float duration=kind==SoundKind.Beam?0.30f:kind==SoundKind.Win?0.5f:0.16f;
            var data=new float[(int)(rate*duration)];var random=new System.Random(71+(int)kind);
            for(int i=0;i<data.Length;i++)
            {
                float t=i/(float)rate,life=t/duration,frequency;
                switch(kind)
                {
                    case SoundKind.Beam:frequency=Mathf.Lerp(850,180,life);break;
                    case SoundKind.Block:frequency=920;break;
                    case SoundKind.Punch:frequency=Mathf.Lerp(180,55,life);break;
                    case SoundKind.Shot:frequency=Mathf.Lerp(440,170,life);break;
                    case SoundKind.Win:frequency=life<0.33f?440:life<0.66f?554:660;break;
                    default:frequency=90;break;
                }
                float tone=Mathf.Sin(2*Mathf.PI*frequency*t),noise=(float)random.NextDouble()*2-1;
                float envelope=Mathf.Min(1,t/0.008f)*Mathf.Pow(1-life,2);
                data[i]=(tone*0.65f+noise*(kind==SoundKind.Punch?0.35f:0.05f))*envelope*0.35f;
            }
            var clip=AudioClip.Create("Generated "+kind,data.Length,1,rate,false);clip.SetData(data,0);return clip;
        }
        public void Dispose(){foreach(var clip in clips.Values)if(clip!=null)UnityEngine.Object.Destroy(clip);}
    }
}
