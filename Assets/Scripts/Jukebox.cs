using UnityEngine;
using System.Collections.Generic;
namespace PlushPanic
{
    public sealed class Jukebox
    {
        readonly AudioSource effects,music;
        readonly Dictionary<string,AudioClip> cache=new Dictionary<string,AudioClip>();
        Run settings;
        public Jukebox(Transform parent,Run run)
        {
            var holder=ToyArt.Group(parent,"Music box",Vector3.zero);
            music=holder.gameObject.AddComponent<AudioSource>();music.playOnAwake=false;music.loop=true;music.volume=0;
            effects=holder.gameObject.AddComponent<AudioSource>();effects.playOnAwake=false;
            Options(run);
        }
        AudioClip Get(string name)
        {
            if(!cache.TryGetValue(name,out var clip)){
                clip=Resources.Load<AudioClip>("Audio/"+name);
                cache[name]=clip;
            }
            return clip;
        }
        public void Options(Run run){
            settings=run;effects.mute=run.muted;music.mute=run.musicOff;
        }
        public void Room(int index){
            music.Stop();music.clip=Get("room"+index);music.volume=0;
            if(music.clip)music.Play();
        }
        public void Play(string name,float volume=1){
            if(settings.muted)return;
            var clip=Get(name);
            if(clip)effects.PlayOneShot(clip,volume*.79f);
        }
        public void Tick(float dt,bool active)
        {
            music.volume=Mathf.MoveTowards(music.volume,active?.43f:.19f,dt*.31f);
        }
    }
}
