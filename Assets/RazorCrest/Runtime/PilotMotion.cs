using UnityEngine;

namespace RazorCrest
{
    [DefaultExecutionOrder(-100)]
    public class PilotMotion : MonoBehaviour
    {
        Transform torso, helmet;
        Quaternion torsoRest, headRest;
        Vector3 focus;
        float focusWeight, currentWeight, yaw, pitch;
        bool ready;

        static bool UpperBodyPart(string name)
        {
            return name=="Flight suit torso" || name=="Beskar chest rim" ||
                name=="Beskar breastplate" || name=="Chest insignia" ||
                name=="Diagonal leather bandolier" || name=="Scarf collar" ||
                name=="Helmet" || name=="Shoulder pivot" || name=="Right shoulder" ||
                name.StartsWith("Angled cuirass facet") || name.StartsWith("Sleeve seam") ||
                name.StartsWith("Bandolier clasp") || name.StartsWith("Cloak folds") ||
                name.StartsWith("Scarf fold") || name.StartsWith("Shoulder plate") ||
                name.StartsWith("Shoulder rim");
        }
        public void Initialize(PilotArm arm)
        {
            if(!arm || !arm.transform.parent) return;
            var pilot=arm.transform.parent;
            helmet=pilot.Find("Helmet");
            if(!helmet) return;
            var parts=new System.Collections.Generic.List<Transform>();
            foreach(Transform child in pilot)
                if(UpperBodyPart(child.name)) parts.Add(child);
            torso=new GameObject("Pilot upper body pivot").transform;
            torso.SetParent(pilot,false);
            torso.localPosition=new Vector3(0,1.12f,0);
            foreach(var part in parts) part.SetParent(torso,true);
            torsoRest=torso.localRotation; headRest=helmet.localRotation;
            ready=true;
        }
        public void Focus(Vector3 point,float weight)
        {
            focus=point; focusWeight=Mathf.Clamp01(weight);
        }
        void Update()
        {
            if(!ready) return;
            float dt=Time.deltaTime, t=Time.time;
            float blend=1-Mathf.Exp(-5*dt);
            currentWeight=Mathf.Lerp(currentWeight,focusWeight,blend);
            float targetYaw=0, targetPitch=0;
            if(currentWeight>.001f)
            {
                Vector3 dir=helmet.parent.InverseTransformPoint(focus)-helmet.localPosition;
                targetYaw=Mathf.Clamp(Mathf.Atan2(-dir.x,-dir.z)*Mathf.Rad2Deg,-65,65);
                targetPitch=Mathf.Clamp(Mathf.Atan2(dir.y,new Vector2(dir.x,dir.z).magnitude)*Mathf.Rad2Deg,-25,30);
            }
            float idleYaw=4*Mathf.Sin(t*.71f)+2*Mathf.Sin(t*1.17f+.8f);
            float idlePitch=1.5f*Mathf.Sin(t*.92f);
            yaw=Mathf.Lerp(yaw,Mathf.Lerp(idleYaw,targetYaw,currentWeight),blend);
            pitch=Mathf.Lerp(pitch,Mathf.Lerp(idlePitch,targetPitch,currentWeight),blend);
            torso.localRotation=torsoRest*Quaternion.Euler(
                1.15f*Mathf.Sin(t*1.55f)+pitch*.10f,
                yaw*.16f, .65f*Mathf.Sin(t*.83f)-yaw*.035f);
            helmet.localRotation=headRest*Quaternion.Euler(pitch*.90f,yaw*.84f,
                1.1f*Mathf.Sin(t*1.03f)-yaw*.025f);
        }
    }
}
