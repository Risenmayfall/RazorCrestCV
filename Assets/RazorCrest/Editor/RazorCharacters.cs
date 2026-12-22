using UnityEngine;
using static RazorCrest.Editor.Model;

namespace RazorCrest.Editor
{
    internal static class Characters
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Vector2 P(float x, float y) => new Vector2(x, y);

        public static Transform Mando(Transform parent)
        {
            var steel = Mat("Beskar silver", new Color(.58f, .65f, .68f), .66f, .58f);
            var rim = Mat("Beskar edges", new Color(.21f, .27f, .3f), .78f, .5f);
            var suit = Mat("Graphite weave", new Color(.085f, .105f, .12f), .18f, .22f);
            var leather = Mat("Worn leather", new Color(.19f, .09f, .045f), .12f, .35f);
            var cloak = Mat("Weathered cloak", new Color(.18f, .14f, .11f), 0, .12f);
            var gold = Mat("Old brass", new Color(.52f, .29f, .10f), .65f, .4f);
            var skin = Mat("Warm skin", new Color(.64f, .35f, .23f), 0, .38f);
            var lip = Mat("Lip and shadow", new Color(.29f, .10f, .075f), 0, .25f);
            var hair = Mat("Burnished copper hair", new Color(.83f, .29f, .035f), .08f, .38f);
            var hairDark = Mat("Copper hair shadows", new Color(.30f, .071f, .016f), .05f, .3f);
            var hairLight = Mat("Copper hair highlights", new Color(.92f, .36f, .065f), .12f, .42f);
            var white = Mat("Eye ivory", new Color(.8f, .74f, .62f), 0, .5f);
            var dark = Mat("Obsidian visor", new Color(.025f, .043f, .05f), .6f, .8f);
            var root = Group("Mando · unmasked", parent, V(3.15f, .05f, .15f));
            root.localScale = Vector3.one * 1.2f;
            foreach (float side in new[] { -1f, 1f })
            {
                float x = side * .245f;
                Ball("Boot sole", root, V(x, .11f, -.085f), V(.33f, .19f, .65f), leather);
                Box("Boot tread", root, V(x, .035f, -.09f), V(.32f, .07f, .60f), suit, .035f);
                Rod("Lower leg", root, V(x, .18f, 0), V(x, .60f, .025f), .13f, suit);
                Ball("Shin armor", root, V(x, .39f, -.115f), V(.25f, .45f, .12f), steel);
                Ball("Knee joint", root, V(x, .65f, .015f), V(.29f, .27f, .29f), suit);
                Plate("Knee plate", root, V(x, .65f, -.14f), new[] { P(-.14f,.08f), P(0,.14f), P(.14f,.08f), P(.12f,-.08f), P(0,-.14f), P(-.12f,-.08f) }, .065f, steel);
                Rod("Thigh", root, V(x, .67f, .03f), V(side * .19f, 1.10f, .04f), .17f, suit);
                Ball("Thigh panel", root, V(x, .87f, -.12f), V(.23f, .30f, .10f), rim);
            }
            MeshObject("Torso", root, Vector3.zero, Loft("Fitted flight suit", new[] {
                new Vector4(.99f,.29f,.19f,.02f), new Vector4(1.18f,.34f,.21f,.02f),
                new Vector4(1.46f,.43f,.23f,.02f), new Vector4(1.68f,.43f,.20f,.02f), new Vector4(1.78f,.21f,.16f,.02f) }), suit);
            Box("Belt", root, V(0, 1.12f, -.005f), V(.71f, .16f, .43f), leather, .055f);
            Box("Buckle", root, V(0, 1.13f, -.235f), V(.17f, .13f, .045f), gold);
            for (int i = 0; i < 3; i++)
                Box("Belt pouch", root, V(-.32f + i * .13f, 1.11f, -.23f), V(.11f, .18f, .09f), leather);
            var chest = new[] { P(-.36f,.20f), P(-.17f,.29f), P(0,.18f), P(.17f,.29f), P(.36f,.20f), P(.31f,-.13f), P(.10f,-.27f), P(-.10f,-.27f), P(-.31f,-.13f) };
            Plate("Breastplate rim", root, V(0,1.49f,-.19f), chest, .095f, rim);
            Plate("Breastplate", root, V(0,1.50f,-.215f), new[] { P(-.32f,.17f), P(-.16f,.25f), P(0,.14f), P(.16f,.25f), P(.32f,.17f), P(.27f,-.11f), P(.09f,-.22f), P(-.09f,-.22f), P(-.27f,-.11f) }, .10f, steel);
            Plate("Chest inset", root, V(0,1.50f,-.32f), new[] { P(-.055f,.08f), P(.055f,.08f), P(.08f,-.05f), P(0,-.10f), P(-.08f,-.05f) }, .015f, rim);
            foreach(float side in new[] {-1f,1f})
                Plate("Raised chest facet",root,V(side*.19f,1.52f,-.275f),new[] {
                    P(-.12f,.14f),P(.08f,.16f),P(.13f,.04f),P(.08f,-.13f),P(-.09f,-.12f) },.028f,steel);
            Rod("Neck", root, V(0,1.72f,0), V(0,1.91f,0), .13f, skin);
            Ball("Collar", root, V(0,1.73f,.02f), V(.54f,.19f,.40f), leather);

            // Cloak folds run behind the armor and fall towards the left side.
            var cape = Group("Cloak", root, Vector3.zero);
            for (int i = 0; i < 9; i++)
            {
                float x = -.41f + i * .10f;
                Tube("Cloak fold", cape, V(x,1.70f,.18f), V(x-.04f,1.30f,.31f), V(x*1.5f-.12f,.55f,.38f), V(x*1.65f-.18f,.14f,.34f), .115f, cloak, .65f);
            }
            foreach (float side in new[] { -1f, 1f })
            {
                Ball("Shoulder joint", root, V(side*.43f,1.63f,.015f), V(.27f,.29f,.29f), suit);
                Ball("Shoulder armor", root, V(side*.47f,1.67f,-.005f), V(.33f,.25f,.39f), steel);
                Plate("Pauldron face",root,V(side*.47f,1.66f,-.17f),new[] {
                    P(-.14f,.06f),P(-.08f,.13f),P(.10f,.11f),P(.15f,.03f),P(.10f,-.10f),P(-.10f,-.10f) },.045f,steel);
                var elbow = side < 0 ? V(-.54f,1.26f,.01f) : V(.59f,1.27f,-.09f);
                var wrist = side < 0 ? V(-.55f,.99f,-.10f) : V(.68f,1.15f,-.36f);
                Rod("Upper sleeve", root, V(side*.46f,1.57f,.01f), elbow, .115f, suit);
                Ball("Elbow", root, elbow, V(.22f,.22f,.22f), leather);
                Rod("Forearm", root, elbow, wrist, .105f, rim);
                Ball("Gauntlet", root, (elbow+wrist)*.5f, V(.23f,.25f,.22f), steel);
                Ball("Glove", root, wrist + V(0,-.04f,0), V(.19f,.22f,.18f), leather);
                for (int j = 0; j < 3; j++)
                    Ball("Glove fingers", root, wrist + V((j-1)*.045f,-.12f,-.04f), V(.052f,.14f,.075f), leather);
            }
            var helmet = Group("Helmet held in hand", root, V(.77f,1.10f,-.48f));
            helmet.localRotation = Quaternion.Euler(8, -14, -13);
            MeshObject("Helmet shell", helmet, Vector3.zero, Loft("Helmet shell form", new[] {
                new Vector4(-.28f,.17f,.15f,0), new Vector4(-.20f,.25f,.20f,0), new Vector4(.02f,.26f,.22f,0),
                new Vector4(.17f,.22f,.19f,0), new Vector4(.27f,.11f,.11f,0), new Vector4(.29f,.015f,.02f,0) }), steel);
            Plate("Dark visor", helmet, V(0,.0f,-.205f), new[] { P(-.23f,.10f), P(.23f,.10f), P(.19f,-.01f), P(.055f,-.04f), P(.045f,-.23f), P(-.045f,-.23f), P(-.055f,-.04f), P(-.19f,-.01f) }, .032f, dark);
            Tube("Helmet brow", helmet, V(-.23f,.11f,-.12f), V(-.1f,.14f,-.23f), V(.1f,.14f,-.23f), V(.23f,.11f,-.12f), .018f, rim);

            var head = Group("Mando head", root, V(0,1.79f,0));
            MeshObject("Face", head, Vector3.zero, Loft("Face contours", new[] {
                new Vector4(.025f,.08f,.09f,-.02f), new Vector4(.08f,.19f,.18f,-.02f),
                new Vector4(.20f,.245f,.23f,-.015f), new Vector4(.38f,.27f,.235f,0),
                new Vector4(.53f,.25f,.22f,.01f), new Vector4(.64f,.14f,.15f,.015f), new Vector4(.67f,.02f,.03f,.015f) }), skin);
            foreach (float side in new[] { -1f, 1f })
            {
                Ball("Ear", head, V(side*.26f,.30f,.005f), V(.10f,.18f,.105f), skin);
                Ball("Eye", head, V(side*.106f,.353f,-.216f), V(.127f,.048f,.043f), white);
                Ball("Iris", head, V(side*.105f,.353f,-.239f), V(.044f,.046f,.020f), dark);
                Ball("Eye glint", head, V(side*.105f-.009f,.363f,-.251f), V(.011f,.011f,.009f), white);
                Tube("Brow", head, V(side*.035f,.425f,-.23f), V(side*.09f,.455f,-.24f), V(side*.16f,.45f,-.22f), V(side*.205f,.42f,-.19f), .024f, hairDark, .7f, true);
            }
            Ball("Nose", head, V(0,.29f,-.239f), V(.086f,.15f,.12f), skin);
            Tube("Mouth", head, V(-.095f,.18f,-.225f), V(-.035f,.155f,-.247f), V(.035f,.155f,-.247f), V(.095f,.18f,-.225f), .013f, lip);
            Plate("Close cropped beard",head,V(0,.115f,-.185f),new[] {
                P(-.22f,.095f),P(-.16f,.06f),P(-.08f,.035f),P(0,.025f),P(.08f,.035f),P(.16f,.06f),P(.22f,.095f),
                P(.19f,-.02f),P(.09f,-.09f),P(0,-.105f),P(-.09f,-.09f),P(-.19f,-.02f) },.048f,hairDark);
            for (float side = -1; side <= 1; side += 2)
            {
                Tube("Moustache", head, V(side*.012f,.217f,-.248f), V(side*.055f,.226f,-.25f), V(side*.09f,.204f,-.24f), V(side*.12f,.185f,-.218f), .017f, hairDark, .7f, true);
                for (int j=0;j<5;j++)
                    Tube("Beard texture", head, V(side*(.025f+j*.036f),.12f+j*.012f,-.231f+j*.005f),
                        V(side*(.03f+j*.034f),.105f+j*.01f,-.232f+j*.005f), V(side*(.03f+j*.03f),.08f,-.223f+j*.006f),
                        V(side*(.02f+j*.028f),.055f+j*.006f,-.212f+j*.006f), .006f, hair, .7f, true);
            }
            Ball("Hair crown", head, V(0,.55f,.035f), V(.57f,.32f,.50f), hair);
            Ball("Hair back", head, V(0,.34f,.17f), V(.54f,.57f,.28f), hairDark);
            for (int i = 0; i < 13; i++)
            {
                float a = -1.7f + i * 3.4f / 12;
                float x = Mathf.Sin(a) * .25f, z = Mathf.Cos(a) * .19f;
                var end = V(x*1.28f,.02f + .05f*Mathf.Cos(i*2),z+.05f);
                Tube("Layered copper lock", head, V(x*.7f,.59f,z*.65f), V(x*1.24f,.46f,z+.06f), V(x*1.38f,.19f,z+.06f), end, .092f, i%3==0 ? hairDark : hair, .70f, true);
            }
            for (int i = 0; i < 7; i++)
            {
                float x = -.24f + i * .075f;
                Tube("Swept fringe", head, V(x*.5f-.04f,.65f,.01f), V(x+.09f,.65f,-.13f), V(x+.07f,.52f,-.22f), V(x+.015f,.46f + .025f*Mathf.Cos(i),-.22f), .068f, hair, .75f, true);
            }
            for (float side = -1; side <= 1; side += 2)
                for (int i = 0; i < 3; i++)
                    Tube("Long side lock", head, V(side*(.21f+i*.025f),.50f,.01f), V(side*(.38f+i*.025f),.35f,-.13f), V(side*(.22f+i*.03f),.02f,-.12f), V(side*(.32f+i*.035f),-.23f+i*.035f,.02f), .077f, hair, .75f, true);
            for (float side = -1; side <= 1; side += 2)
                for (int i=0;i<4;i++)
                    Tube("Copper strand highlight", head, V(side*(.22f+i*.022f),.48f,-.13f+i*.015f),
                        V(side*(.30f+i*.018f),.30f,-.17f+i*.016f), V(side*(.28f+i*.018f),.04f,-.14f+i*.015f),
                        V(side*(.32f+i*.018f),-.16f+i*.02f,-.04f+i*.02f), .012f, hairLight, .8f, true);
            return head;
        }

        public static GroguActor Grogu(Transform parent)
        {
            var green = Mat("Grogu sage skin", new Color(.32f,.42f,.23f), 0, .34f);
            var greenLight = Mat("Grogu skin highlights", new Color(.41f,.49f,.28f), 0, .32f);
            var inner = Mat("Ear velvet", new Color(.52f,.28f,.22f), 0, .42f);
            var eye = Mat("Grogu dark eyes", new Color(.018f,.024f,.013f), .1f, .88f);
            var glint = Mat("Eye light", new Color(.85f,.9f,.72f), 0, .55f);
            var robe = Mat("Sand robe", new Color(.39f,.25f,.12f), 0, .18f);
            var collar = Mat("Robe fleece", new Color(.66f,.49f,.26f), 0, .22f);
            var crease = Mat("Skin creases", new Color(.22f,.34f,.11f), 0, .35f);
            var root = Group("Grogu", parent, V(-3.65f,1.14f,.42f));
            var body = Group("Upper body pivot", root, Vector3.zero);
            MeshObject("Robe", body, Vector3.zero, Loft("Robe drape", new[] {
                new Vector4(-.16f,.39f,.23f,0), new Vector4(.00f,.34f,.21f,0), new Vector4(.27f,.27f,.18f,0), new Vector4(.42f,.19f,.15f,0) }), robe);
            for (int i=0;i<5;i++)
            {
                float x=-.27f+i*.135f;
                Tube("Robe fabric fold",body,V(x*.7f,.25f,-.14f),V(x,.12f,-.22f),
                    V(x*1.05f,-.04f,-.23f),V(x*1.12f,-.15f,-.18f),.018f,robe,.8f,true);
            }
            Ball("Fleece collar", body, V(0,.40f,0), V(.52f,.20f,.40f), collar);
            Tube("Collar fold", body, V(-.21f,.45f,-.10f), V(-.12f,.34f,-.23f), V(.09f,.33f,-.23f), V(.22f,.44f,-.10f), .064f, collar);
            Tube("Upper collar roll",body,V(-.22f,.48f,-.10f),V(-.12f,.43f,-.22f),
                V(.10f,.43f,-.23f),V(.22f,.48f,-.10f),.042f,collar);
            var head = Group("Head pivot", body, V(0,.43f,0));
            MeshObject("Head", head, Vector3.zero, Loft("Grogu head contour", new[] {
                new Vector4(-.02f,.12f,.14f,0), new Vector4(.05f,.27f,.22f,0), new Vector4(.22f,.38f,.27f,0),
                new Vector4(.38f,.39f,.27f,.015f), new Vector4(.50f,.28f,.20f,.02f), new Vector4(.55f,.08f,.07f,.02f), new Vector4(.556f,.002f,.002f,.02f) }), green);
            var eyes = Group("Blinking eyes", head, V(0,.23f,-.235f));
            foreach (float side in new[] { -1f, 1f })
            {
                var e = Ball("Eye", eyes, V(side*.165f,0,0), V(.235f,.15f,.105f), eye);
                e.transform.localRotation = Quaternion.Euler(0, side*18, side*8);
                Ball("Eye glint", eyes, V(side*.165f-.038f,.029f,-.055f), V(.037f,.029f,.025f), glint);
                Tube("Brow ridge", head, V(side*.06f,.35f,-.235f), V(side*.14f,.40f,-.25f), V(side*.24f,.39f,-.22f), V(side*.30f,.34f,-.17f), .026f, greenLight, .8f, true);
                Tube("Lower eyelid",head,V(side*.07f,.15f,-.24f),V(side*.15f,.12f,-.27f),V(side*.24f,.14f,-.23f),V(side*.29f,.18f,-.18f),.018f,greenLight,.8f,true);
            }
            Ball("Nose", head, V(0,.16f,-.265f), V(.12f,.10f,.12f), greenLight);
            Tube("Mouth", head, V(-.085f,.07f,-.21f), V(-.04f,.04f,-.24f), V(.04f,.04f,-.24f), V(.085f,.07f,-.21f), .012f, crease);
            for (int i = 0; i < 3; i++)
                Tube("Forehead crease", head, V(-.15f+i*.02f,.41f+i*.037f,-.21f+i*.025f), V(-.05f,.43f+i*.037f,-.245f+i*.025f), V(.05f,.43f+i*.037f,-.245f+i*.025f), V(.15f-i*.02f,.41f+i*.037f,-.21f+i*.025f), .009f, greenLight, .8f, true);
            Transform MakeEar(float side)
            {
                var ear = Group(side < 0 ? "Left ear pivot" : "Right ear pivot", head, V(side*.31f,.25f,.01f));
                Vector2[] outline = { P(side*-.12f,.08f), P(side*.08f,.13f), P(side*.48f,.18f), P(side*.27f,-.02f), P(side*.04f,-.12f), P(side*-.10f,-.07f) };
                Plate("Ear shape", ear, Vector3.zero, outline, .06f, green);
                Plate("Inner ear", ear, V(side*.10f,.025f,-.045f), new[] { P(side*-.12f,.04f), P(side*.02f,.075f), P(side*.31f,.11f), P(side*.13f,-.04f), P(side*-.08f,-.08f) }, .025f, inner);
                return ear;
            }
            var left = MakeEar(-1); var right = MakeEar(1);
            Transform arm = null, forceArm = null;
            foreach (float side in new[] { -1f, 1f })
            {
                var pivot = Group("Sleeve pivot", body, V(side*.24f,.31f,-.02f));
                pivot.localRotation = Quaternion.Euler(0,0,side*12);
                Rod("Robe sleeve", pivot, Vector3.zero, V(0,-.21f,-.06f), .095f, robe);
                Ball("Sleeve cuff", pivot, V(0,-.19f,-.06f), V(.19f,.12f,.19f), collar);
                Ball("Hand", pivot, V(0,-.27f,-.08f), V(.13f,.15f,.12f), green);
                for (int j = 0; j < 3; j++)
                    Ball("Finger", pivot, V((j-1)*.045f,-.33f,-.10f), V(.046f,.095f,.065f), greenLight);
                if (side > 0) arm = pivot;
                else forceArm = pivot;
            }
            var cup = Group("Cup pivot", root, V(-.72f,.02f,-.10f));
            var cupMat = Mat("Ceramic cup", new Color(.35f,.28f,.17f), .25f, .38f);
            MeshObject("Cup", cup, Vector3.zero, Loft("Cup form", new[] { new Vector4(0,.10f,.10f,0), new Vector4(.04f,.11f,.11f,0), new Vector4(.20f,.14f,.14f,0), new Vector4(.21f,.13f,.13f,0), new Vector4(.17f,.115f,.115f,0) }), cupMat);
            var actor = root.gameObject.AddComponent<GroguActor>();
            actor.upperBody = body; actor.head = head; actor.eyes = eyes; actor.wavingArm = arm;
            actor.forceArm = forceArm;
            actor.cup = cup; actor.leftEar = left; actor.rightEar = right;
            return actor;
        }
    }
}
