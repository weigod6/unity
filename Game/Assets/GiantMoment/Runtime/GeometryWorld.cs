using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GiantMoment
{
    public sealed class GeometryWorld
    {
        readonly List<Material> materials=new List<Material>();
        readonly Transform root;
        public Transform Kaiju,LeftArm,RightArm,Head,Mouth,LeftHand,RightHand,Guard;
        public Material EnemyMaterial,WarningMaterial,Silver,Red,Threat,Energy,Dark;
        public Camera Camera;
        public GeometryWorld(Transform parent)
        {
            root=new GameObject("Generated Geometry (replaceable visuals)").transform;root.SetParent(parent,false);
            Silver=Mat("Hero silver",new Color(0.73f,0.79f,0.80f),0.45f);
            Red=Mat("Hero red",new Color(0.67f,0.045f,0.065f));
            Dark=Mat("Basalt",new Color(0.10f,0.14f,0.17f));
            Energy=Mat("Hero cyan",new Color(0.10f,0.82f,1f),0,2);
            Threat=Mat("Threat amber",new Color(1f,0.43f,0.055f),0,2);
            EnemyMaterial=Mat("Kaiju carmine",new Color(0.43f,0.055f,0.075f),0.1f);
            WarningMaterial=Mat("Attack warning",new Color(1,0.27f,0.035f),0,1.5f);
            BuildEnvironment();BuildHero();BuildKaiju();
        }
        public Material Mat(string name,Color color,float metal=0,float emission=0)
        {
            Shader shader=Shader.Find("Universal Render Pipeline/Lit");if(shader==null)shader=Shader.Find("Standard");
            if(shader==null)throw new InvalidOperationException("URP/Lit and Standard shaders missing. Run Giant Moment > Prepare M0 Project.");
            Material m=new Material(shader);m.name=name;m.enableInstancing=true;
            if(m.HasProperty("_BaseColor"))m.SetColor("_BaseColor",color);if(m.HasProperty("_Color"))m.SetColor("_Color",color);
            if(m.HasProperty("_Metallic"))m.SetFloat("_Metallic",metal);if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",0.25f);
            if(emission>0){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*emission);}materials.Add(m);return m;
        }
        public Transform Shape(string name,PrimitiveType type,Transform parent,Vector3 position,Vector3 scale,Material material)
        {
            GameObject g=GameObject.CreatePrimitive(type);g.name=name;g.transform.SetParent(parent,false);
            g.transform.localPosition=position;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=material;
            Collider collider=g.GetComponent<Collider>();if(collider!=null)UnityEngine.Object.Destroy(collider);
            return g.transform;
        }
        public Transform Group(string name,Transform parent,Vector3 local)
        {var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=local;return t;}
        void BuildEnvironment()
        {
            RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;
            RenderSettings.fogColor=new Color(0.77f,0.81f,0.81f);RenderSettings.fogStartDistance=9;RenderSettings.fogEndDistance=28;
            RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=new Color(0.60f,0.65f,0.70f);
            var lightObject=new GameObject("Afternoon sun");lightObject.transform.SetParent(root,false);
            var sun=lightObject.AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=1.3f;sun.color=new Color(1,0.91f,0.80f);
            sun.shadows=LightShadows.Soft;sun.shadowStrength=0.65f;sun.transform.rotation=Quaternion.Euler(42,-32,0);RenderSettings.sun=sun;
            Material ground=Mat("City concrete",new Color(0.48f,0.54f,0.54f));
            Material road=Mat("Road",new Color(0.20f,0.25f,0.27f));
            Material paint=Mat("Road paint",new Color(0.89f,0.77f,0.44f));
            Material glass=Mat("Window bands",new Color(0.16f,0.25f,0.30f),0.15f);
            Material[] blocks={Mat("Ivory concrete",new Color(0.77f,0.77f,0.69f)),Mat("Slate concrete",new Color(0.48f,0.59f,0.61f)),Mat("Pale concrete",new Color(0.65f,0.70f,0.67f))};
            Shape("City foundation",PrimitiveType.Cube,root,new Vector3(0,-0.07f,3),new Vector3(15,0.12f,20),ground);
            Shape("Battle avenue",PrimitiveType.Cube,root,new Vector3(0,0,3),new Vector3(1.6f,0.018f,18),road);
            for(int z=-5;z<12;z++)Shape("Road dash",PrimitiveType.Cube,root,new Vector3(0,0.012f,z*0.8f),new Vector3(0.025f,0.008f,0.24f),paint);
            var random=new System.Random(20261207);
            for(int side=-1;side<=1;side+=2)
            for(int row=0;row<3;row++)
            for(int i=0;i<10;i++)
            {
                float x=side*(1.35f+row*1.45f+(float)random.NextDouble()*0.2f);
                float z=-2.4f+i*1.2f;float h=0.19f+(float)random.NextDouble()*(row==0?0.45f:0.9f);
                float width=0.3f+(float)random.NextDouble()*0.4f;
                var building=Group("Miniature building",root,new Vector3(x,0,z));
                Shape("Building mass",PrimitiveType.Cube,building,new Vector3(0,h/2,0),new Vector3(width,h,0.5f),blocks[random.Next(blocks.Length)]);
                int floors=Mathf.Clamp((int)(h/0.12f),1,8);
                for(int floor=0;floor<floors;floor++)Shape("Window band",PrimitiveType.Cube,building,new Vector3(0,0.07f+floor*0.11f,-0.255f),new Vector3(width*0.78f,0.03f,0.014f),glass);
                if(row==0&&i%3==0)Shape("Rooftop",PrimitiveType.Cube,building,new Vector3(0,h+0.035f,0),new Vector3(width*0.65f,0.07f,0.26f),blocks[(i+1)%3]);
            }
            for(int i=0;i<5;i++)
            {
                var car=Group("Scale reference car",root,new Vector3(i%2==0?0.55f:-0.55f,0.03f,1+i*1.3f));
                Shape("Car body",PrimitiveType.Cube,car,Vector3.zero,new Vector3(0.065f,0.04f,0.14f),i%2==0?Red:Silver);
                Shape("Car roof",PrimitiveType.Cube,car,new Vector3(0,0.025f,0),new Vector3(0.05f,0.025f,0.07f),glass);
            }
        }
        void BuildHero()
        {
            Transform rig=Group("XR-compatible origin",root,Vector3.zero);
            var cameraObject=new GameObject("Main Camera");cameraObject.tag="MainCamera";cameraObject.transform.SetParent(rig,false);
            Camera=cameraObject.AddComponent<Camera>();Camera.fieldOfView=72;Camera.nearClipPlane=0.025f;Camera.farClipPlane=60;
            Camera.clearFlags=CameraClearFlags.SolidColor;Camera.backgroundColor=new Color(0.77f,0.81f,0.81f);
            cameraObject.AddComponent<AudioListener>(); // URP handles XR rendering through camera data, not stereoTargetEye.
            Camera.transform.localPosition=new Vector3(0,1.65f,0);
            LeftHand=BuildHand("Left hero hand",rig);RightHand=BuildHand("Right hero hand",rig);
            Guard=Group("Guard indicator",LeftHand,new Vector3(0,0,0.12f));
            Shape("Guard top",PrimitiveType.Cube,Guard,new Vector3(0,0.20f,0),new Vector3(0.3f,0.012f,0.012f),Energy);
            Shape("Guard bottom",PrimitiveType.Cube,Guard,new Vector3(0,-0.20f,0),new Vector3(0.3f,0.012f,0.012f),Energy);
            Shape("Guard left",PrimitiveType.Cube,Guard,new Vector3(-0.15f,0,0),new Vector3(0.012f,0.4f,0.012f),Energy);
            Shape("Guard right",PrimitiveType.Cube,Guard,new Vector3(0.15f,0,0),new Vector3(0.012f,0.4f,0.012f),Energy);
            Guard.gameObject.SetActive(false);
        }
        Transform BuildHand(string name,Transform parent)
        {
            var hand=Group(name,parent,Vector3.zero);
            Shape("Silver fist",PrimitiveType.Cube,hand,Vector3.zero,new Vector3(0.14f,0.14f,0.18f),Silver);
            Shape("Red knuckle ridge",PrimitiveType.Cube,hand,new Vector3(0,0.065f,0.03f),new Vector3(0.14f,0.025f,0.09f),Red);
            Shape("Forearm",PrimitiveType.Cube,hand,new Vector3(0,-0.012f,-0.19f),new Vector3(0.12f,0.13f,0.27f),Silver);
            Shape("Red forearm panel",PrimitiveType.Cube,hand,new Vector3(0,0.058f,-0.19f),new Vector3(0.07f,0.015f,0.25f),Red);
            Shape("Wrist light",PrimitiveType.Cube,hand,new Vector3(0,0.07f,-0.05f),new Vector3(0.05f,0.018f,0.04f),Energy);
            foreach(var mesh in hand.GetComponentsInChildren<Renderer>())mesh.shadowCastingMode=ShadowCastingMode.Off;
            return hand;
        }
        void BuildKaiju()
        {
            Kaiju=Group("Kaiju (gameplay root)",root,new Vector3(0,0,3.2f));
            Shape("Body",PrimitiveType.Cube,Kaiju,new Vector3(0,0.92f,0),new Vector3(0.64f,0.78f,0.42f),EnemyMaterial);
            Shape("Chest armor",PrimitiveType.Cube,Kaiju,new Vector3(0,1.03f,-0.24f),new Vector3(0.40f,0.42f,0.09f),Dark);
            Head=Group("HeadPivot",Kaiju,new Vector3(0,1.41f,0));
            Shape("Head",PrimitiveType.Cube,Head,Vector3.zero,new Vector3(0.45f,0.37f,0.40f),EnemyMaterial);
            Shape("Muzzle",PrimitiveType.Cube,Head,new Vector3(0,-0.08f,-0.23f),new Vector3(0.36f,0.14f,0.16f),Dark);
            for(int side=-1;side<=1;side+=2)
            {
                Shape("Eye",PrimitiveType.Cube,Head,new Vector3(side*0.125f,0.045f,-0.208f),new Vector3(0.10f,0.04f,0.025f),Threat);
                var horn=Shape("Horn",PrimitiveType.Cylinder,Head,new Vector3(side*0.17f,0.28f,0),new Vector3(0.09f,0.13f,0.09f),Silver);
                horn.localRotation=Quaternion.Euler(0,0,-side*20);
                Shape("Leg",PrimitiveType.Cube,Kaiju,new Vector3(side*0.19f,0.34f,0),new Vector3(0.25f,0.57f,0.31f),EnemyMaterial);
                Shape("Foot",PrimitiveType.Cube,Kaiju,new Vector3(side*0.19f,0.08f,-0.08f),new Vector3(0.3f,0.15f,0.46f),Dark);
            }
            LeftArm=BuildArm(-1);RightArm=BuildArm(1);
            for(int i=0;i<4;i++)Shape("Back plate",PrimitiveType.Cube,Kaiju,new Vector3(0,0.70f+i*0.20f,0.28f),new Vector3(0.18f,0.14f,0.17f),Dark);
            Mouth=Group("MouthSocket",Head,new Vector3(0,-0.07f,-0.33f));
        }
        Transform BuildArm(int side)
        {
            var arm=Group(side<0?"LeftArmPivot":"RightArmPivot",Kaiju,new Vector3(side*0.42f,1.22f,0));
            Shape("Arm",PrimitiveType.Cube,arm,new Vector3(side*0.05f,-0.25f,-0.02f),new Vector3(0.24f,0.55f,0.27f),EnemyMaterial);
            for(int i=0;i<3;i++)Shape("Claw",PrimitiveType.Cube,arm,new Vector3(side*0.05f+(i-1)*0.07f,-0.52f,-0.09f),new Vector3(0.035f,0.16f,0.065f),Silver);
            return arm;
        }
        public void Dispose(){foreach(Material m in materials)if(m!=null)UnityEngine.Object.Destroy(m);}
    }
}
