using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;

namespace IvaDiag.Sim
{
    public class DemoSim
    {
        DemoData demoData = new DemoData();
        byte[] klHdr = new byte[] { 0, 0 };
        int off;
        public bool KLine
        {
            set
            {
                off = value ? 0 : 1;
            }
        }
        public void Stop()
        {
            demoData.Stop();
        }
        bool? enabled;
        FileStream logFS;
        void Log(string hdr, string txt)
        {
            if (!enabled.HasValue)
            {
                enabled = false;
                if (File.Exists("DemoLog"))
                {
                    logFS = File.Open("DemoLog_" + DateTime.Now.ToString("yyMMdd-hhmmss") + ".log",
                        FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
                    enabled = true;
                }
            }
            if (!enabled.Value) return;
            var s = DateTime.Now.ToString("O") + " " + hdr + txt + Environment.NewLine;
            var b = Encoding.ASCII.GetBytes(s);
            logFS.Seek(0, SeekOrigin.End);
            logFS.Write(b, 0, b.Length);
        }
        public bool rawMode = false;
        public byte[] GetResponse(byte[] v)
        {
            Log("rx: ", HexLib.GetHexString(v));
            //var req = v;
            //if (req.Length > 8)
            //{
            //    var mulitFrame = new List<byte>();
            //    mulitFrame.Add(0x10);
            //    mulitFrame.Add(req[0]);
            //    for (int i = 1; i < req.Length; i++)
            //    {
            //        if (i % 7 == 0)
            //            mulitFrame.Add((byte)(0x20 + (i / 7)));
            //        mulitFrame.Add(req[i]);
            //    }
            //    req = mulitFrame.ToArray();
            //}

            foreach (var i in demoData.GetItems())
            {
                if (i.Match(v, off))
                {
                    var ret = new List<byte>();
                    var res = i.GetRes();
                    if (rawMode)
                        return res;
                    ret.Add((byte)res.Length);
                    if (off == 0) ret.AddRange(klHdr);
                    ret.AddRange(res);
                    var r = ret.ToArray();
                    Log("tx: ", HexLib.GetHexString(r));
                    return r;
                }
            }
            return null;
            //return new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
        }

        public void WaitForLoad()
        {
            demoData.Loaded.WaitOne();
        }
    }
    public static class AppData
    {
        static AppData()
        {
            const string AppName = "EV-Diag";
            const string AndrRoot = "/storage/emulated/0/Android/data/";
            const string IOSRoot = "/storage/emulated/0/Android/data/";


            if (Directory.Exists(AndrRoot)) // Android
            {
                root = Path.GetFullPath(AndrRoot + "/" + AppName + "/SimData/");
            }
            else if (Directory.Exists(IOSRoot))
            {
                root = Path.GetFullPath(IOSRoot + "/" + AppName + "/SimData/");
            }
            else // windows
            {
                root = Path.GetFullPath(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
                        + "/" + AppName + "/SimData/");

            }
            if (!Directory.Exists(root))
                throw new Exception("Simdata Missing");
        }
        public static string root;
        public static string GetDemoLogFile()
        {
            return root + "DemoSim.log";
        }
        public static string GetDemoDataFile()
        {
            return root + "DemoSim.json";
        }
    }

    public enum SimItemType { Plain, Rand }
    public class SimByte
    {
        public byte GetByte()
        {
            if (IsRand)
                return (byte)new Random().Next();
            return _b;
        }
        byte _b;
        public readonly bool IsRand;
        public readonly bool IsValid;
        public SimByte(string s)
        {
            try
            {
                if (s == "$$")
                    IsRand = true;
                else
                    _b = byte.Parse(s, System.Globalization.NumberStyles.HexNumber);
            }
            catch
            {
                return;
            }
            IsValid = true;
        }
    }
    public class SimItem
    {
        SimItemType _type;
        SimByte[] req;
        SimByte[] res;
        public override string ToString()
        {
            var r = new StringBuilder();
            foreach (var b in req)
                r.Append(b.GetByte().ToString("X02") + " ");
            r.Append(" =>");
            foreach (var b in res)
                r.Append(" " + b.GetByte().ToString("X02"));
            return r.ToString();
        }
        public readonly bool IsValid;
        public SimItem(List<string> l)
        {
            try
            {
                if (l.Count < 3) return;
                _type = (SimItemType)Enum.Parse(typeof(SimItemType), l[0]);
                var parts = l[1].Split(',', ' ');
                var ll = new List<SimByte>();
                foreach (var p in parts)
                {
                    var b = new SimByte(p);
                    if (b.IsValid)
                        ll.Add(b);
                }
                req = ll.ToArray();

                parts = l[2].Split(',', ' ');
                ll = new List<SimByte>();
                foreach (var p in parts)
                {
                    if (string.IsNullOrWhiteSpace(p)) continue;
                    var b = new SimByte(p.Trim());
                    if (b.IsValid)
                        ll.Add(b);
                }
                res = ll.ToArray();
            }
            catch
            {
                return;
            }
            IsValid = true;
        }

        internal bool Match(byte[] v, int off)
        {
            if (v.Length < req.Length + off) return false;
            for (int i = 0; i < req.Length; i++)
            {
                if (v[i + off] != req[i].GetByte())
                    return false;
            }
            return true;
        }

        internal byte[] GetRes()
        {
            var ret = new byte[res.Length];
            for (int i = 0; i < res.Length; i++)
                ret[i] = res[i].GetByte();
            return ret;
        }
    }
    public class DemoJSON
    {
        public List<List<string>> root;
    }
    public class DemoData
    {
        public SimItem[] GetItems() { lock (ItemLock) { return Items; } }
        SimItem[] Items;
        object ItemLock = new object();
        AutoResetEvent stop = new AutoResetEvent(false);
        public void Stop()
        {
            stop.Set();
        }
        public AutoResetEvent Loaded = new AutoResetEvent(false);
        public DemoData()
        {
            new Thread(/*Handled*/() =>
            {
                var file = AppData.GetDemoDataFile();
                var ts = DateTime.Now;
                while (true)
                {
                    try
                    {
                        if (ts == File.GetLastWriteTime(file))
                        {
                            if (stop.WaitOne(500))
                                return;
                            continue;
                        }
                        ts = File.GetLastWriteTime(file);
                        var json = CRYPT.Dec(file);
                        var data = JsonConvert.DeserializeObject<DemoJSON>(json);
                        var l = new List<SimItem>();
                        foreach (var d in data.root)
                        {
                            var s = new SimItem(d);
                            if (s.IsValid)
                                l.Add(s);
                        }
                        lock (ItemLock)
                            Items = l.ToArray();
                    }
                    catch (ThreadAbortException) { return; }
                    catch (Exception) { throw; }
                    Loaded.Set();
                    Thread.Sleep(500);
                }
            })
            { Name = "ProcDemoDataMonitor" }.Start();
        }
    }
}
