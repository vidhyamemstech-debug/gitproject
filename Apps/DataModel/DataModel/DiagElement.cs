using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;

namespace Iva.Diagroot
{
    public class InvalidDataEntryException : Exception
    {
        //string _msg;
        //39
        public InvalidDataEntryException(string msg, Exception inner) : base(msg, inner) { }
        public InvalidDataEntryException(string msg) : base(msg)
        {
            Debug.Print(msg);
            //StackFrame stackFrame = new System.Diagnostics.StackTrace(1).GetFrame(1);
            //string fileName = stackFrame.GetFileName();
            //string methodName = stackFrame.GetMethod().ToString();
            //int lineNumber = stackFrame.GetFileLineNumber();
            //_msg = string.Format("{0}({1}:{2})\n{3}", methodName, fileName, lineNumber, msg);
        }
        //public override string Message { get { return _msg; } }
    }

    public abstract class DiagElement : IDisposable
    {
        public virtual void Dispose() { }
        //public T[] MemberListCopy T(T[] src)
        //{

        //}
        public void MemberCopy(object src)
        {
            try
            {
                foreach (var elem in src.GetType().GetMembers())
                {
                    if (elem.MemberType != MemberTypes.Property) continue;
                    var p = this.GetType().GetProperty(elem.Name);
                    if (p == null) continue;
                    var v = p.GetValue(src, null);
                    p.SetValue(this, v, null);
                }
            }
            catch (Exception ex)
            {
                DBG.LogEx(this, ex);
            }
        }
        public void ThrowOnNull(object src)
        {
            try
            {
                foreach (var elem in src.GetType().GetMembers())
                {
                    if (elem.MemberType != MemberTypes.Property) continue;
                    var p = this.GetType().GetProperty(elem.Name);
                    if (p == null) continue;
                    var v = p.GetValue(src, null);
                    if (v == null)
                        throw new InvalidDataEntryException("E1: " + elem.Name + " is not authored properly");
                }
            }
            catch (ThreadAbortException) { throw; }
            catch (InvalidDataEntryException) { throw; }
            catch (Exception ex)
            {
                DBG.LogEx(this, ex);
            }
        }
        object CreateFromJson(string jsonFile, string json, Type t)
        {
            try
            {
                if (t == typeof(string))
                {
                    return json;
                }
                if (Activator.CreateInstance(t) is DiagElement o)
                {
                    o.ParseJson(jsonFile, json);
                    return o;
                }
            }
            catch (InvalidDataEntryException) { throw; }
            catch (Exception ex)
            {
                DBG.LogEx(this, ex);
            }
            return json;
        }

        private string GetJsonTextArr(string rootJs, string js, ref string jsfile)
        {
            if (js.StartsWith("[\r\n  \"@") || js.StartsWith("[\n  \"@"))
            {
                var parts = js.Split(new[] { ",", "\"", "\r", "\n", " ", "[", "]" }, StringSplitOptions.RemoveEmptyEntries);
                var ret = new StringBuilder("[");
                for (int i = 0; i < parts.Length - 1; i++)
                {
                    ret.Append(GetJsonTextArr(rootJs, parts[i], ref jsfile));
                    ret.Append(",");
                }
                ret.Append(GetJsonTextArr(rootJs, parts[parts.Length - 1], ref jsfile));
                ret.Append("]");
                return ret.ToString();
            }

            if (!js.StartsWith("@")) return js;

            jsfile = Path.GetFullPath(rootJs + "/../" + js.Substring(1));
            return CRYPT.Dec(jsfile);
        }

        public static Int64 ParseInt(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            return s.StartsWith("$") ?
                Int64.Parse(s.Substring(1), System.Globalization.NumberStyles.HexNumber) :
                Int64.Parse(s);
        }

        public static UInt64 ParseUInt(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            return s.StartsWith("$") ?
                UInt64.Parse(s.Substring(1), System.Globalization.NumberStyles.HexNumber) :
                UInt64.Parse(s);
        }

        public byte[] ParseInt(string s, int bitlen, bool lit)
        {
            var v = ParseUInt(s);

            if (bitlen <= 8)
                return new byte[1] { (byte)(v & 0xff) };
            if (lit)
            {
                if (bitlen <= 16)
                    return new byte[2] { (byte)(v & 0xff),
                        (byte)((v >> 8) & 0xff) };
                if (bitlen <= 24)
                    return new byte[3] { (byte)(v & 0xff),
                        (byte)((v >> 8) & 0xff),
                        (byte)((v >> 16) & 0xff) };
                if (bitlen <= 32)
                    return new byte[4] { (byte)(v & 0xff),
                        (byte)((v >> 8) & 0xff),
                        (byte)((v >> 16) & 0xff),
                        (byte)((v >> 24) & 0xff) };
                if (bitlen <= 64)
                    return new byte[8] { (byte)(v & 0xff),
                        (byte)((v >> 8) & 0xff),
                        (byte)((v >> 16) & 0xff),
                        (byte)((v >> 24) & 0xff),
                        (byte)((v >> 32) & 0xff),
                        (byte)((v >> 40) & 0xff),
                        (byte)((v >> 48) & 0xff),
                        (byte)((v >> 56) & 0xff) };
                return new byte[] { };
            }
            if (bitlen <= 16)
                return new byte[2] {
                    (byte)((v >> 8) & 0xff),
                    (byte)(v & 0xff)};
            if (bitlen <= 24)
                return new byte[3] {
                    (byte)((v >>16)& 0xff),
                    (byte)((v >> 8) & 0xff),
                    (byte)(v & 0xff)};
            if (bitlen <= 32)
                return new byte[4] {
                    (byte)((v >>24) & 0xff),
                    (byte)((v >>16) & 0xff),
                    (byte)((v >> 8) & 0xff),
                    (byte)(v & 0xff)};
            if (bitlen <= 64)
                return new byte[8] {
                    (byte)((v >>56) & 0xff),
                    (byte)((v >>48) & 0xff),
                    (byte)((v >>40) & 0xff),
                    (byte)((v >>32) & 0xff),
                    (byte)((v >>24) & 0xff),
                    (byte)((v >>16) & 0xff),
                    (byte)((v >> 8) & 0xff),
                    (byte)(v & 0xff)};
            return new byte[] { };
        }

        public static string GetHex(byte[] bb)
        {
            var r = new StringBuilder();
            foreach (var b in bb)
                r.Append(b.ToString("X02") + " ");
            return r.ToString();
        }

        public byte[] ParseFrame(string hex, int bitLen = 0)
        {
            var ret = new List<byte>();
            var parts = hex.Split(' ', ',', ';');
            foreach (var h in parts)
            {

                var bb = h.Trim();
                if (bb.Length > 2)
                {
                    if (bb == "...")
                    {
                        if (bitLen > 8)
                            ret.AddRange(new byte[bitLen / 8]);
                        return ret.ToArray();
                    }
                    if (h.Length % 2 == 1)
                        bb = "0" + h;
                }
                for (var i = 0; i < bb.Length; i += 2)
                {
                    var t = bb.Substring(i, 2);
                    try { ret.Add(byte.Parse(t, System.Globalization.NumberStyles.HexNumber)); }
                    catch (ThreadAbortException) { throw; }
                    catch { /* ignore */}
                }
            }
            return ret.ToArray();
        }
        public new virtual string ToString()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented);
        }
        protected string JSONFile;
        public string JSON;
        public bool ParseJson(string jsonFile, string jsonText)
        {
            try
            {
                JSONFile = jsonFile;
                JSON = jsonText ?? CRYPT.Dec(jsonFile);
                var obj = JsonConvert.DeserializeObject(JSON) as JObject;
                foreach (var elem in this.GetType().GetMembers())
                {
                    try
                    {
                        if (elem.MemberType != MemberTypes.Property) continue;
                        if (!obj.ContainsKey(elem.Name)) continue;
                        var prop = this.GetType().GetProperty(elem.Name);
                        if (!prop.CanWrite) continue;

                        var jsFile = jsonFile;
                        var jsValue = obj[elem.Name];
                        var tgtType = ((PropertyInfo)elem).PropertyType;
                        var jsText = GetJsonTextArr(jsonFile, jsValue.ToString(), ref jsFile);

                        if (tgtType.IsArray)
                        {
                            var arr = JsonConvert.DeserializeObject(jsText) as JArray;
                            if (arr.Count == 0)
                                continue;
                            var len = arr[arr.Count - 1].ToString() == "{}" ? arr.Count - 1 : arr.Count;
                            if (len == 0)
                                continue;
                            var lst = Array.CreateInstance(tgtType.GetElementType(), len);
                            for (int i = 0; i < len; i++)
                            {
                                var e = CreateFromJson(jsFile, arr[i].ToString(), tgtType.GetElementType());
                                lst.SetValue(e, i);
                            }
                            prop.SetValue(this, lst, null);
                            continue;
                        }
                        if (tgtType == typeof(int))
                        {
                            prop.SetValue(this, int.Parse(jsValue.ToString()), null);
                            continue;
                        }
                        if (tgtType == typeof(long))
                        {
                            prop.SetValue(this, long.Parse(jsValue.ToString()), null);
                            continue;
                        }
                        if (tgtType == typeof(bool))
                        {
                            prop.SetValue(this, bool.Parse(jsValue.ToString()), null);
                            continue;
                        }
                        if (tgtType == typeof(DateTime))
                        {
                            prop.SetValue(this, DateTime.Parse(jsValue.ToString()), null);
                            continue;
                        }
                        var v = CreateFromJson(jsFile, jsText, tgtType);
                        prop.SetValue(this, v, null);
                    }
                    catch (InvalidDataEntryException ex)
                    {
                        var child = ex.Message.Split(':')[2].Trim();
                        throw new InvalidDataEntryException("E2: " + "Invalid entry in: " + elem.Name + "/" + child);
                    }
                    catch (Exception ex)
                    {
                        DBG.LogEx(this, ex);
                        throw new InvalidDataEntryException("E3: " + "Invalid entry in: " + elem.Name, ex);
                    }
                }

                return true;
            }
            catch (Newtonsoft.Json.JsonReaderException ex) { throw new InvalidDataEntryException(ex.Message); }
            catch (InvalidDataEntryException) { throw; }
            catch (Exception ex)
            {
                DBG.LogEx(this, ex);
            }
            return false;
        }

        public static string[] SplitTrim(string inp, char delim = ':')
        {
            if (inp == "-")
                return new string[] { null, null };
            var r = inp.Split(delim);
            var ret = new string[r.Length];
            for (var i = 0; i < ret.Length; i++)
                ret[i] = r[i].Trim();
            return ret;
        }
    }
}