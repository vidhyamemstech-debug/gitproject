using System.Collections.Generic;

namespace IvaDiag.UIFlow
{
    public static class Translator
    {
        public enum Lang { Eng }
        static Lang curLang = Lang.Eng;
        public static void SetLang(Lang lang) { curLang = lang; }
        public static string[] GetFunctionArray(string f)
        {
            var ret = new List<string>();
            foreach (var s in f.Split(','))
                switch (s)
                {
                    case "Ident": ret.Add("Read Info"); break;
                    case "DynVal": ret.Add("Dynamic Values"); break;
                    case "SplFn": ret.Add("Special Functions"); break;
                    case "DTCHistory": ret.Add("DTC History"); break;
                    case "Report": ret.Add("Generate Report"); break;
                    case "Record": ret.Add("Record"); break;
                    default: ret.Add(s); break;
                }
            return ret.ToArray();
        }
    }
}
