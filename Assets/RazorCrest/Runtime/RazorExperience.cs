using UnityEngine;

namespace RazorCrest
{
    public class RazorExperience : MonoBehaviour
    {
        public Camera sceneCamera;
        public GroguActor grogu;
        public RazorProfile profile;
        public RazorTerminal[] terminals;
        public Transform mandoHead;
        public Transform exteriorView;
        public Transform exteriorLook;
        Vector3 homePosition, targetPosition, targetLook;
        Quaternion homeRotation, mandoRest;
        int homeMask;
        Color homeBackground;
        int selected = -1;
        float scale, w, h;
        Vector2 scroll;
        GUIStyle title, text, tiny, nav, cardTitle;
        static readonly Color Dark = new Color(.035f, .05f, .065f, .97f);
        static readonly Color Surface = new Color(.075f, .105f, .13f, .97f);
        static readonly Color Gold = new Color(1, .65f, .26f);
        static readonly Color Ice = new Color(.48f, .85f, .94f);
        static readonly Color Light = new Color(.91f, .94f, .94f);
        static readonly Color Muted = new Color(.64f, .72f, .76f);

        void Start()
        {
            homePosition = sceneCamera.transform.position;
            homeRotation = sceneCamera.transform.rotation;
            homeMask = sceneCamera.cullingMask;
            homeBackground = sceneCamera.backgroundColor;
            targetPosition = homePosition;
            targetLook = homePosition + homeRotation * Vector3.forward * 10;
            if (mandoHead != null) mandoRest = mandoHead.localRotation;
        }

        void Choose(int index)
        {
            if (selected == index) return;
            if (selected == -2)
            {
                sceneCamera.cullingMask = homeMask;
                sceneCamera.backgroundColor = homeBackground;
                sceneCamera.transform.SetPositionAndRotation(homePosition,homeRotation);
            }
            selected = index;
            scroll = Vector2.zero;
            if (index < 0)
            {
                targetPosition = homePosition;
                targetLook = homePosition + homeRotation * Vector3.forward * 10;
            }
            else if (terminals != null && index < terminals.Length && terminals[index] != null)
            {
                var p = terminals[index].focus.position;
                targetPosition = p + new Vector3(-.5f, 1.1f, -5.1f);
                targetLook = p + new Vector3(1.1f, .05f, 0);
            }
        }

        void ShowExterior()
        {
            if(exteriorView==null || exteriorLook==null) return;
            selected=-2;
            sceneCamera.cullingMask=1<<8;
            sceneCamera.backgroundColor=new Color(.006f,.012f,.028f);
            targetPosition=exteriorView.position;
            targetLook=exteriorLook.position;
            sceneCamera.transform.SetPositionAndRotation(targetPosition,Quaternion.LookRotation(targetLook-targetPosition));
        }

        void Update()
        {
            float t = 1 - Mathf.Exp(-4.5f * Time.unscaledDeltaTime);
            sceneCamera.transform.position = Vector3.Lerp(sceneCamera.transform.position, targetPosition, t);
            sceneCamera.transform.rotation = Quaternion.Slerp(sceneCamera.transform.rotation,
                Quaternion.LookRotation(targetLook - sceneCamera.transform.position), t);
            if (mandoHead != null)
                mandoHead.localRotation = mandoRest * Quaternion.Euler(0, 3 * Mathf.Sin(Time.time * .8f), 0);
            if (Input.GetKeyDown(KeyCode.Escape)) Choose(-1);
            if (selected == -2 || !Input.GetMouseButtonDown(0)) return;
            float s = Mathf.Max(.25f, Mathf.Min(Screen.width / 1100f, Screen.height / 680f));
            float y = (Screen.height - Input.mousePosition.y) / s;
            if (y < 85 || y > Screen.height / s - 88 || (selected >= 0 && Input.mousePosition.x / s > Screen.width / s - 375)) return;
            if (Physics.Raycast(sceneCamera.ScreenPointToRay(Input.mousePosition), out var hit, 80))
            {
                var terminal = hit.collider.GetComponentInParent<RazorTerminal>();
                if (terminal != null) Choose(terminal.section);
            }
        }

        static void Fill(Rect r, Color c)
        {
            var previous = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = previous;
        }

        void Styles()
        {
            if (title != null) return;
            title = new GUIStyle(GUI.skin.label) { fontSize = 23, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            text = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true, alignment = TextAnchor.UpperLeft };
            tiny = new GUIStyle(GUI.skin.label) { fontSize = 12, wordWrap = true, alignment = TextAnchor.MiddleLeft };
            nav = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            cardTitle = new GUIStyle(text) { fontSize = 24, fontStyle = FontStyle.Bold };
        }

        static void Label(Rect r, string value, GUIStyle style, Color color)
        {
            var old = style.normal.textColor;
            style.normal.textColor = color;
            GUI.Label(r, value ?? "", style);
            style.normal.textColor = old;
        }

        bool Button(Rect r, string label, bool active)
        {
            bool hover = r.Contains(Event.current.mousePosition);
            Fill(r, active ? new Color(.23f, .20f, .14f, 1) : hover ? new Color(.13f, .19f, .22f, 1) : Surface);
            Fill(new Rect(r.x, r.y, r.width, 2), active ? Gold : new Color(.20f, .38f, .43f, 1));
            Label(r, label, nav, active ? Gold : Light);
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        void Header()
        {
            Fill(new Rect(0, 0, w, 72), Dark);
            Fill(new Rect(0, 70, w, 2), Gold);
            Fill(new Rect(20, 18, 32, 34), Surface);
            Fill(new Rect(28, 25, 4, 19), Gold);
            Fill(new Rect(35, 22, 4, 25), Ice);
            Fill(new Rect(42, 29, 4, 13), Gold);
            Label(new Rect(64, 7, 320, 32), "RAZOR CREST", title, Light);
            Label(new Rect(65, 38, 320, 22), "KİŞİSEL PORTFOLYO  /  01", tiny, Gold);
            if(profile!=null)
            {
                var centeredTitle=new GUIStyle(title) {alignment=TextAnchor.MiddleCenter, fontSize=19};
                var centeredSmall=new GUIStyle(tiny) {alignment=TextAnchor.MiddleCenter};
                Label(new Rect(w*.5f-160,7,320,30),profile.displayName,centeredTitle,Light);
                Label(new Rect(w*.5f-160,38,320,21),profile.role,centeredSmall,Muted);
            }
            float x = w - 365;
            if(selected == -2)
            {
                Label(new Rect(x,8,320,22),"GEMİ  /  DIŞ GÖRÜNÜM",tiny,Ice);
                if(Button(new Rect(x,30,180,32),"Gemi içine dön",false)) Choose(-1);
                return;
            }
            Label(new Rect(x, 5, 340, 19), "GROGU  /  ETKİLEŞİM", tiny, Ice);
            if (Button(new Rect(x, 26, 102, 32), "Selam", grogu.Action == GroguAction.Wave)) grogu.Perform(GroguAction.Wave);
            if (Button(new Rect(x + 109, 26, 94, 32), "Uyu", grogu.Action == GroguAction.Sleep)) grogu.Perform(grogu.Action == GroguAction.Sleep ? GroguAction.Idle : GroguAction.Sleep);
            if (Button(new Rect(x + 210, 26, 130, 32), "Bardağı kaldır", grogu.Action == GroguAction.LiftCup)) grogu.Perform(GroguAction.LiftCup);
        }

        void WorldLabels()
        {
            if (selected != -1 || terminals == null || profile == null) return;
            for (int i = 0; i < terminals.Length && i < profile.sections.Length; i++)
            {
                var p = sceneCamera.WorldToScreenPoint(terminals[i].focus.position + Vector3.up * .58f);
                if (p.z < 0) continue;
                var r = new Rect(p.x / scale - 62, (Screen.height - p.y) / scale, 124, 28);
                if (r.y < 75 || r.y > h - 90) continue;
                if (Button(r, profile.sections[i].title, false)) Choose(i);
            }
        }

        void Details()
        {
            if (selected < 0 || profile == null || selected >= profile.sections.Length) return;
            var section = profile.sections[selected];
            var r = new Rect(w - 356, 86, 340, h - 184);
            Fill(r, Dark);
            Fill(new Rect(r.x, r.y, 3, r.height), Ice);
            Label(new Rect(r.x + 18, r.y + 12, 230, 21), "GEMİ KAYDI  /  " + (selected + 1).ToString("00"), tiny, Gold);
            if (Button(new Rect(r.xMax - 44, r.y + 10, 30, 27), "×", false)) { Choose(-1); return; }
            Label(new Rect(r.x + 18, r.y + 42, 300, 36), section.title, cardTitle, Light);
            Label(new Rect(r.x + 18, r.y + 82, 300, 50), section.introduction, text, Muted);
            Fill(new Rect(r.x + 18, r.y + 137, 302, 1), new Color(.23f, .35f, .38f));
            var view = new Rect(r.x + 15, r.y + 150, 310, r.height - 162);
            float total = 8;
            if (section.records != null)
                foreach (var entry in section.records)
                    if (entry != null) total += 61 + text.CalcHeight(new GUIContent(entry.detail ?? ""), 265) + (string.IsNullOrEmpty(entry.link) ? 0 : 37);
            scroll = GUI.BeginScrollView(view, scroll, new Rect(0, 0, 288, total));
            float y = 3;
            if (section.records != null)
                foreach (var entry in section.records)
                {
                    if (entry == null) continue;
                    float th = text.CalcHeight(new GUIContent(entry.detail ?? ""), 265);
                    bool link = !string.IsNullOrEmpty(entry.link);
                    float ch = 50 + th + (link ? 37 : 0);
                    Fill(new Rect(0, y, 282, ch), Surface);
                    Fill(new Rect(0, y, 2, ch), Gold);
                    Label(new Rect(11, y + 8, 260, 27), entry.title, nav, Ice);
                    Label(new Rect(11, y + 37, 265, th + 4), entry.detail, text, Light);
                    if (link && Button(new Rect(11, y + 40 + th, 145, 27), "Bağlantıyı aç", false))
                        if (entry.link.StartsWith("https://") || entry.link.StartsWith("http://") || entry.link.StartsWith("mailto:")) Application.OpenURL(entry.link);
                    y += ch + 9;
                }
            GUI.EndScrollView();
        }

        void Footer()
        {
            Fill(new Rect(0, h - 84, w, 84), Dark);
            Fill(new Rect(0, h - 84, w, 2), new Color(.20f, .38f, .43f));
            if (profile == null) return;
            float bw = Mathf.Min(168, (w - 50) / 5), x = (w - 5 * bw - 28) / 2;
            if (Button(new Rect(x, h - 73, bw, 36), "Gemi içi", selected == -1)) Choose(-1);
            for (int i = 0; i < 3 && i < profile.sections.Length; i++)
                if (Button(new Rect(x + (i + 1) * (bw + 7), h - 73, bw, 36), profile.sections[i].title, selected == i)) Choose(i);
            if(exteriorView!=null && Button(new Rect(x+4*(bw+7),h-73,bw,36),"Dış görünüm",selected==-2)) ShowExterior();
            var centered = new GUIStyle(tiny) { alignment = TextAnchor.MiddleCenter };
            Label(new Rect(0, h - 32, w, 24), selected == -2 ? "Gemi içine dönmek için Esc tuşuna bas" : selected == -1 ? "Terminalleri seç veya alt menüden bir kayıt aç" : "Gemi içine dönmek için Esc tuşuna bas", centered, Muted);
        }

        void OnGUI()
        {
            if (sceneCamera == null || grogu == null) return;
            Styles();
            scale = Mathf.Max(.25f, Mathf.Min(Screen.width / 1100f, Screen.height / 680f));
            w = Screen.width / scale; h = Screen.height / scale;
            var matrix = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            WorldLabels(); Header(); Details(); Footer();
            GUI.matrix = matrix;
        }
    }
}
