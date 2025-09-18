using Iva.Diagroot;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Iva.AutoUpdate
{
    public class FilesList : DiagElement
    {
        [JsonIgnore]
        public readonly bool IsValid;
        public FilesList(string file, string json)
        {
            try { IsValid = ParseJson(file, json); } catch { }
            if (Files == null) return;
            FilterList();
        }

        void FilterList()
        {
            var l = new Dictionary<string, FileJson>();
            var r = new List<FileJson>();
            foreach (var f in Files)
            {
                if (!l.ContainsKey(f.Name))
                {
                    l.Add(f.Name, f);
                    r.Add(f);
                    continue;
                }
                if (f.Hash == "-")
                    l[f.Name].Hash = "-";
            }
            Files = r.ToArray();
        }

        public FileJson[] Files { get; set; }

        internal bool CheckHash(string path, FileJson s)
        {
            var sName = s.Name.EndsWith(".jsonx") ? s.Name.Substring(0, s.Name.Length - 6) : s.Name;
            var f = path + "/" + sName;
            if (s.Hash == "-")
            {
                SafeDelete(f);
                return true;
            }
            if (!File.Exists(f)) return false;
            var h = Hash.GetHash(f);
            return s.Hash == h;
        }

        private void SafeDelete(string f)
        {
            try
            {
                if (f.EndsWith("/*") || f.EndsWith("\\*"))
                {
                    var p = f.Substring(f.Length - 2);
                    if (Directory.Exists(p))
                    {
                        var fl = new List<string>();
                        foreach (var t in Directory.EnumerateDirectories(p))
                            fl.Add(t);
                        foreach (var t in fl)
                            SafeDelete(t + "/*");

                        fl.Clear();
                        foreach (var t in Directory.EnumerateFiles(p))
                            fl.Add(t);
                        foreach (var t in fl)
                            SafeDelete(t);
                        Directory.Delete(p);
                    }
                    return;
                }
                if (File.Exists(f))
                    File.Delete(f);
            }
            catch (ThreadAbortException) { throw; }
            catch { }
        }
    }

    public class VerJson : DiagElement
    {
        [JsonIgnore]
        public readonly bool IsValid = false;
        public VerJson(string file, string json)
        {
            try { IsValid = ParseJson(file, json); } catch { }
        }
        public string Ver { get; set; }
        public string Dir { get; set; }
    }
    public class FileJson : DiagElement
    {
        public string Name { get; set; }
        public string Hash { get; set; }
    }
}
