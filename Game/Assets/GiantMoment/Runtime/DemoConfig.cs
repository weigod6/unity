using System;
using UnityEngine;
namespace GiantMoment
{
    [Serializable]
    public sealed class DemoConfig
    {
        [Range(0.005f,0.2f)] public float MinimumWorldSpeed=0.025f;
        [Range(0.2f,2f)] public float FullSpeedMotion=0.85f;
        [Range(2f,25f)] public float TimeResponse=12f;
        [Range(0.3f,3f)] public float ProjectileSpeed=0.95f;
        [Range(0.2f,1.5f)] public float ApproachSpeed=0.65f;
    }
}
