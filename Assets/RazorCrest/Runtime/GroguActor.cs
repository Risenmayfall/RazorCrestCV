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
        [Header("Mouse tracking")]
        public bool trackMouse = true;
        [Range(0, 60)] public float maxLookYaw = 38;
        [Range(0, 40)] public float maxLookPitch = 22;
        [Range(1, 15)] public float lookSpeed = 5;
        public GroguAction Action { get; private set; }
        float elapsed;
        Quaternion bodyRest, headRest, armRest, forceRest, leftRest, rightRest;
        Vector3 cupRest, eyeRest, eyePosition;
        Camera lookCamera;
        float lookYaw, lookPitch;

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
            eyePosition = eyes.localPosition;
            lookCamera = Camera.main;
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
            float targetYaw = 0, targetPitch = 0;
            if (trackMouse && Action == GroguAction.Idle)
            {
                if (!lookCamera) lookCamera = Camera.main;
                if (lookCamera && (lookCamera.cullingMask & (1 << head.gameObject.layer)) != 0)
                {
                    Vector3 screen = lookCamera.WorldToScreenPoint(head.position);
                    Vector3 mouse = Input.mousePosition;
                    bool visible = screen.z > 0 && screen.x >= 0 && screen.x <= Screen.width &&
                        screen.y >= 0 && screen.y <= Screen.height;
                    bool pointerInside = mouse.x >= 0 && mouse.x <= Screen.width &&
                        mouse.y >= 0 && mouse.y <= Screen.height;
                    if (visible && pointerInside)
                    {
                        // Project the pointer onto a camera-facing plane through the head.
                        mouse.z = screen.z;
                        Vector3 point = lookCamera.ScreenToWorldPoint(mouse);
                        Vector3 direction = Quaternion.Inverse(headRest) *
                            head.parent.InverseTransformVector(point - head.position);
                        // A virtual look distance keeps the response gradual across the screen.
                        const float lookDistance = 2.5f;
                        targetYaw = Mathf.Clamp(Mathf.Atan2(-direction.x, lookDistance) * Mathf.Rad2Deg,
                            -maxLookYaw, maxLookYaw);
                        targetPitch = Mathf.Clamp(Mathf.Atan2(direction.y, lookDistance) * Mathf.Rad2Deg,
                            -maxLookPitch, maxLookPitch);
                    }
                }
            }
            float follow = 1 - Mathf.Exp(-lookSpeed * Time.deltaTime);
            lookYaw = Mathf.Lerp(lookYaw, targetYaw, follow);
            lookPitch = Mathf.Lerp(lookPitch, targetPitch, follow);
            upperBody.localRotation = bodyRest * Quaternion.Euler(sleep ? 9 * blend : 1.5f * Mathf.Sin(t * 1.8f), 0,
                sleep ? 9 * blend : Action == GroguAction.Force ? 5 * blend : 0);
            head.localRotation = headRest * Quaternion.Euler((sleep ? 19 * blend : 2 * Mathf.Sin(t * 1.4f)) + lookPitch,
                (Action == GroguAction.Force ? 25 * blend :
                Action == GroguAction.LiftCup ? -20 * blend : 5 * Mathf.Sin(t * .8f)) + lookYaw,
                sleep ? 12 * blend : 2 * Mathf.Sin(t));
            float blink = sleep ? Mathf.Lerp(1, .09f, blend) : (Mathf.Repeat(t + 1, 4.6f) < .15f ? .08f : 1);
            eyes.localScale = new Vector3(eyeRest.x, eyeRest.y * blink, eyeRest.z);
            eyes.localPosition = eyePosition + new Vector3(-lookYaw / 38f * .009f, lookPitch / 22f * .006f, 0);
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
