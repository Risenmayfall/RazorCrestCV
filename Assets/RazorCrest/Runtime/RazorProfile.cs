using System;
using UnityEngine;

namespace RazorCrest
{
    [Serializable]
    public class Record
    {
        public string title;
        [TextArea(3, 8)] public string detail;
        public string link;
        public bool hideSubmenu;
    }

    [Serializable]
    public class RecordSection
    {
        public string title;
        [TextArea(2, 4)] public string introduction;
        public Record[] records;
    }

    [CreateAssetMenu(menuName = "Razor Crest/CV Profile")]
    public class RazorProfile : ScriptableObject
    {
        public string displayName = "";
        public string role = "";
        public RecordSection[] sections = new[]
        {
            new RecordSection { title = "Yetenekler", introduction = "", records = Array.Empty<Record>() },
            new RecordSection { title = "Deneyimler", introduction = "", records = Array.Empty<Record>() },
            new RecordSection { title = "İletişim", introduction = "", records = Array.Empty<Record>() }
        };
    }
}
