using UnityEngine;

namespace RazorCrest
{
    public class CockpitAudio : MonoBehaviour
    {
        CockpitExperience experience;
        AudioSource ambience, warp, effects, intro;
        AudioClip switchClip, forceRise, forceDock, comms, charge, enter, exit, holoOpen, holoClose;
        int section, fired;
        bool closing;
        public bool Muted { get; private set; }

        AudioSource Source(bool loop)
        {
            var s=gameObject.AddComponent<AudioSource>();
            s.playOnAwake=false; s.loop=loop; s.spatialBlend=0;
            s.dopplerLevel=0; return s;
        }
        static AudioClip Clip(string name) => Resources.Load<AudioClip>("CockpitAudio/"+name);
        public void Initialize(CockpitExperience owner)
        {
            experience=owner;
            ambience=Source(true); warp=Source(true); effects=Source(false); intro=Source(false);
            ambience.clip=Clip("CockpitHum"); warp.clip=Clip("WarpHum");
            switchClip=Clip("Switch"); forceRise=Clip("ForceRise"); forceDock=Clip("ForceDock");
            comms=Clip("Comms"); charge=Clip("WarpCharge"); enter=Clip("WarpEnter"); exit=Clip("WarpExit");
            holoOpen=Clip("HoloOpen"); holoClose=Clip("HoloClose");
            Muted=PlayerPrefs.GetInt("RazorCrest.AudioMuted",0)!=0;
            ApplyMute();
            ambience.volume=.14f; warp.volume=0; effects.volume=.85f; intro.volume=.50f;
            if(ambience.clip) ambience.Play();
            if(warp.clip) warp.Play();
            var pass=Clip("IntroPass");
            if(pass) { intro.clip=pass; intro.Play(); }
        }
        void ApplyMute()
        {
            if(ambience) ambience.mute=Muted;
            if(warp) warp.mute=Muted;
            if(effects) effects.mute=Muted;
            if(intro) intro.mute=Muted;
        }
        public void Toggle()
        {
            Muted=!Muted; ApplyMute();
            PlayerPrefs.SetInt("RazorCrest.AudioMuted",Muted?1:0); PlayerPrefs.Save();
            if(!Muted) Play(switchClip,.45f);
        }
        public void EndIntro() { if(intro) intro.Stop(); }
        public void Submenu(bool opening) { Play(opening?holoOpen:holoClose,.42f); }
        void Play(AudioClip clip,float volume)
        {
            if(effects && clip && !Muted) effects.PlayOneShot(clip,volume);
        }
        public void Begin(int index,bool isClosing)
        {
            section=index; closing=isClosing; fired=0;
        }
        void At(float time,float threshold,int bit,AudioClip clip,float volume)
        {
            if(time>=threshold && (fired & bit)==0) { fired|=bit; Play(clip,volume); }
        }
        public void Tick(float time)
        {
            if(section==0 && !closing)
            {
                At(time,0,1,switchClip,.60f); At(time,.52f,2,charge,.58f);
                At(time,1.04f,4,enter,.80f); At(time,2.22f,8,holoOpen,.60f);
            }
            else if(section==0)
            {
                At(time,0,1,holoClose,.55f); At(time,.60f,2,exit,.72f);
                At(time,2.28f,4,switchClip,.55f);
            }
            else if(section==1 && !closing)
            {
                At(time,0,1,switchClip,.55f); At(time,.35f,2,forceRise,.55f);
                At(time,1.95f,4,forceDock,.50f); At(time,2.23f,8,holoOpen,.60f);
            }
            else if(section==1)
            {
                At(time,.78f,1,forceDock,.38f); At(time,2.90f,2,forceDock,.65f);
                At(time,2.85f,4,holoClose,.55f);
            }
            else if(section==2 && !closing)
            {
                At(time,.70f,1,comms,.60f); At(time,.85f,2,holoOpen,.60f);
            }
            else if(section==2)
            {
                At(time,.65f,1,comms,.55f); At(time,.70f,2,holoClose,.55f);
            }
        }
        void Update()
        {
            if(!experience || !ambience || !warp) return;
            float strength=experience.WarpStrength;
            float blend=1-Mathf.Exp(-5*Time.unscaledDeltaTime);
            ambience.volume=Mathf.Lerp(ambience.volume,.14f*(1-strength*.80f),blend);
            warp.volume=Mathf.Lerp(warp.volume,.25f*strength,blend);
        }
    }
}
