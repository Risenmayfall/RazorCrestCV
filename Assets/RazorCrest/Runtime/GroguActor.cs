using UnityEngine;

namespace RazorCrest
{
    public enum GroguAction { Idle, Wave, Sleep, LiftCup, Force }

    public class GroguActor : MonoBehaviour
    {
        public Transform upperBody;
        public Transform head;
        public Transform eyes;
        public Transform wavingArm;
        public Transform forceArm;
        public Transform cup;
        public Transform leftEar;
        public Transform rightEar;
        public GroguAction Action { get; private set; }
        float elapsed;
        Quaternion bodyRest, headRest, armRest, forceRest, leftRest, rightRest;
        Vector3 cupRest, eyeRest;

        void Awake()
        {
            bodyRest = upperBody.localRotation;
            headRest = head.localRotation;
            armRest = wavingArm.localRotation;
            if (forceArm) forceRest = forceArm.localRotation;
            leftRest = leftEar.localRotation;
            rightRest = rightEar.localRotation;
            cupRest = cup.localPosition;
            eyeRest = eyes.localScale;
        }

        public void Perform(GroguAction action)
        {
            Action = action;
            elapsed = 0;
        }

        void Update()
        {
            elapsed += Time.deltaTime;
            if ((Action == GroguAction.Wave || Action == GroguAction.LiftCup) && elapsed > 5)
                Perform(GroguAction.Idle);
            float t = Time.time;
            float blend = Mathf.SmoothStep(0, 1, Mathf.Clamp01(elapsed * 2));
            bool sleep = Action == GroguAction.Sleep;
            upperBody.localRotation = bodyRest * Quaternion.Euler(sleep ? 9 * blend : 1.5f * Mathf.Sin(t * 1.8f), 0,
                sleep ? 9 * blend : Action == GroguAction.Force ? 5 * blend : 0);
            head.localRotation = headRest * Quaternion.Euler(sleep ? 19 * blend : 2 * Mathf.Sin(t * 1.4f),
                Action == GroguAction.Force ? 25 * blend :
                Action == GroguAction.LiftCup ? -20 * blend : 5 * Mathf.Sin(t * .8f), sleep ? 12 * blend : 2 * Mathf.Sin(t));
            float blink = sleep ? Mathf.Lerp(1, .09f, blend) : (Mathf.Repeat(t + 1, 4.6f) < .15f ? .08f : 1);
            eyes.localScale = new Vector3(eyeRest.x, eyeRest.y * blink, eyeRest.z);
            wavingArm.localRotation = armRest * Quaternion.Euler(0, 0,
                Action == GroguAction.Wave ? blend * (105 + 20 * Mathf.Sin(t * 12)) : 0);
            if (forceArm) forceArm.localRotation = forceRest * Quaternion.Euler(0,0,
                Action == GroguAction.Force ? -105 * blend : 0);
            leftEar.localRotation = leftRest * Quaternion.Euler(0, 0, 3 * Mathf.Sin(t * 2));
            rightEar.localRotation = rightRest * Quaternion.Euler(0, 0, -3 * Mathf.Sin(t * 2));
            cup.localPosition = cupRest + Vector3.up * (Action == GroguAction.LiftCup ? blend * (.55f + .09f * Mathf.Sin(t * 3)) : 0);
        }
    }
}
