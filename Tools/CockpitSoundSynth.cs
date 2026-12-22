using System;
using System.IO;

public static class CockpitSoundSynth
{
    const int Rate=32000;
    static double Tau=2*Math.PI;
    static double Clamp(double x) { return Math.Max(0,Math.Min(1,x)); }
    static double Smooth(double x) { x=Clamp(x); return x*x*(3-2*x); }
    static double Envelope(double t,double d,double attack,double release)
    { return Smooth(t/attack)*Smooth((d-t)/release); }
    static double Tone(double phase) { return Math.Sin(Tau*phase); }
    static double[] Noise(int count,bool loop)
    {
        var rng=new Random(731); var raw=new double[count]; var result=new double[count];
        for(int i=0;i<count;i++) raw[i]=rng.NextDouble()*2-1;
        double low=0;
        for(int pass=0;pass<(loop?2:1);pass++)
            for(int i=0;i<count;i++) { low+=.085*(raw[i]-low); result[i]=low; }
        return result;
    }
    static void Write(string dir,string name,double seconds,bool loop,Func<double,double,double,double> synth)
    {
        int n=(int)(seconds*Rate); var noise=Noise(n,loop); var values=new double[n]; double peak=0;
        for(int i=0;i<n;i++)
        {
            double t=(double)i/Rate;
            double v=synth(t,seconds,noise[i]);
            values[i]=v; peak=Math.Max(peak,Math.Abs(v));
        }
        double gain=peak>0?.72/peak:1;
        using(var f=File.Create(Path.Combine(dir,name+".wav")))
        using(var w=new BinaryWriter(f))
        {
            w.Write(new char[]{'R','I','F','F'}); w.Write(36+n*2);
            w.Write(new char[]{'W','A','V','E','f','m','t',' '}); w.Write(16);
            w.Write((short)1); w.Write((short)1); w.Write(Rate); w.Write(Rate*2);
            w.Write((short)2); w.Write((short)16); w.Write(new char[]{'d','a','t','a'}); w.Write(n*2);
            for(int i=0;i<n;i++) w.Write((short)(Math.Max(-1,Math.Min(1,values[i]*gain))*32767));
        }
    }
    public static void Generate(string dir)
    {
        Directory.CreateDirectory(dir);
        Write(dir,"CockpitHum",4,true,(t,d,n)=>
            .43*Tone(47*t)+.20*Tone(94*t)+.10*Tone(141*t)+.07*Tone(188*t)
            +.08*Tone(49*t)*(.6+.4*Tone(.5*t))+.30*n);
        Write(dir,"WarpHum",3,true,(t,d,n)=>
            .32*Tone(76*t+.12*Tone(t))+.18*Tone(152*t)+.12*Tone(228*t+.15*Tone(2*t))
            +.09*Tone(342*t)+.65*n*(.8+.2*Tone(t)));
        Write(dir,"IntroPass",3,false,(t,d,n)=>
            Envelope(t,d,.48,.80)*(.48*n+.23*Tone(48*t+13*t*t)+.12*Tone(180*t+28*t*t)));
        Write(dir,"Switch",.18,false,(t,d,n)=>
            Envelope(t,d,.003,.13)*(.65*n+.32*Tone(190*t)*Math.Exp(-22*t)));
        Write(dir,"ForceRise",1.85,false,(t,d,n)=>
            Envelope(t,d,.30,.30)*(.24*n+.30*Tone(210*t+110*t*t)+.13*Tone(420*t+220*t*t))
            *(.84+.16*Tone(8*t)));
        Write(dir,"ForceDock",.32,false,(t,d,n)=>
            Envelope(t,d,.004,.24)*(.55*n+.36*Tone(140*t-45*t*t)*Math.Exp(-8*t)));
        Write(dir,"Comms",.66,false,(t,d,n)=>
            Envelope(t,d,.012,.10)*(.35*Tone((t<.30?560:770)*t)+.09*n)
            *(t>.24 && t<.31?.10:1));
        Write(dir,"WarpCharge",1.1,false,(t,d,n)=>
            Envelope(t,d,.18,.15)*(.42*Tone(45*t+62*t*t)+.17*Tone(90*t+124*t*t)+.30*n)
            *(.65+.35*Tone(3*t+5*t*t)));
        Write(dir,"WarpEnter",1.15,false,(t,d,n)=>
            Envelope(t,d,.012,.88)*(.50*n+.45*Tone(90*t-22*t*t)+.12*Tone(340*t-90*t*t)));
        Write(dir,"WarpExit",.95,false,(t,d,n)=>
            Envelope(t,d,.02,.65)*(.55*n+.36*Tone(150*t-55*t*t)+.12*Tone(300*t-110*t*t)));
        Write(dir,"HoloOpen",.52,false,(t,d,n)=>
            Envelope(t,d,.025,.22)*(.32*Tone(390*t+250*t*t)+.18*Tone(780*t+500*t*t)+.10*n));
        Write(dir,"HoloClose",.38,false,(t,d,n)=>
            Envelope(t,d,.015,.27)*(.32*Tone(520*t-220*t*t)+.14*Tone(1040*t-440*t*t)+.12*n));
    }
}
