using UnityEngine;

namespace RazorCrest
{
    public class PilotArm : MonoBehaviour
    {
        public Transform upper, forearm, hand, shoulder, overhead, rest;
        public PilotArm other;
        public float bendSide=-1;
        public void SetReach(float amount)
        {
            if (!upper || !forearm || !hand || !shoulder || !overhead || !rest) return;
            SetTarget(Vector3.Lerp(rest.position, overhead.position, amount));
        }
        public void SetTarget(Vector3 goal)
        {
            if (!upper || !forearm || !hand || !shoulder) return;
            Vector3 start = shoulder.position;
            float a = .63f, b = .59f;
            Vector3 dir = (goal-start).normalized;
            float d = Mathf.Clamp(Vector3.Distance(start,goal), .08f, a+b-.002f);
            Vector3 hint = transform.TransformDirection(new Vector3(bendSide*.5f,-.5f,-.6f));
            Vector3 bend = (hint-Vector3.Dot(hint,dir)*dir).normalized;
            float along = (a*a-b*b+d*d)/(2*d);
            Vector3 joint = start + dir*along + bend*Mathf.Sqrt(Mathf.Max(0,a*a-along*along));
            Vector3 end = start+dir*d;
            upper.SetPositionAndRotation(start, Quaternion.FromToRotation(Vector3.down,joint-start));
            forearm.SetPositionAndRotation(joint, Quaternion.FromToRotation(Vector3.down,end-joint));
            hand.SetPositionAndRotation(end, Quaternion.FromToRotation(Vector3.down, end-joint));
        }
    }
}
