using System;
using System.Collections.Generic;

/* Unmerged change from project 'data'
Before:
using System.Text;
using System.Collections.Generic;
After:
using System.Globalization;
using System.IO;
*/

/* Unmerged change from project 'AutoUpdate'
Before:
using System.Text;
using System.Collections.Generic;
After:
using System.Globalization;
using System.IO;
*/
using System.IO;
using System.Management;
using System.Reflection;

/* Unmerged change from project 'data'
Before:
using System.Globalization;
using System.Reflection;
using System;
After:
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
*/

/* Unmerged change from project 'AutoUpdate'
Before:
using System.Globalization;
using System.Reflection;
using System;
After:
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
*/
using System.Security.Cryptography;
using System.Text;

public class HD
{
    public static string GetIntSno()
    {
        var dbg = new StringBuilder();
        try
        {
            ManagementObjectSearcher moSearcher = new
                ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive");
            foreach (ManagementObject wmi_HD in moSearcher.Get())
            {
                var Model = wmi_HD["Model"].ToString();  //Model Number
                var Type = wmi_HD["InterfaceType"].ToString();  //Interface Type
                var SerialNo = wmi_HD["SerialNumber"].ToString().Trim(); //Serial Number
                if (Type == "IDE" || Type == "SCSI")
                    return Hash.GetHash(Encoding.ASCII.GetBytes(SerialNo));
            }
            foreach (ManagementObject wmi_HD in moSearcher.Get())
            {
                var Model = wmi_HD["Model"].ToString();  //Model Number
                var Type = wmi_HD["InterfaceType"].ToString();  //Interface Type
                var SerialNo = wmi_HD["SerialNumber"].ToString().Trim(); //Serial Number
                dbg.AppendLine(Model + ", " + Type + ", " + SerialNo);
            }
        }
        catch (Exception ex)
        {
            dbg.AppendLine("Ex: " + ex.Message + " run winmgmt /resetrepository");
        }
        File.WriteAllText(Assembly.GetExecutingAssembly().Location + @"\..\dbg.log", dbg.ToString());
        return "Please call support.. Incompatible System";
    }

    //public static string GetSno()
    //{
    //    ManagementObjectSearcher moSearcher = new
    //        ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive");
    //    var ret = new StringBuilder();
    //    foreach (ManagementObject wmi_HD in moSearcher.Get())
    //    {
    //        var Model = wmi_HD["Model"].ToString();  //Model Number
    //        var Type = wmi_HD["InterfaceType"].ToString();  //Interface Type
    //        var SerialNo = wmi_HD["SerialNumber"].ToString().Trim(); //Serial Number
    //        ret.Append((Type == "IDE" ? Enc(SerialNo) : ("X" + Enc(SerialNo))) + ",");
    //    }
    //    return ret.ToString();
    //}
    static void Add(StringBuilder r, int v)
    {
        r.Append(((byte)v).ToString("X02"));
    }
    static int GetNib(char c)
    {
        if (c >= 'A')
            return c - 'A' + 10;
        return c - '0';
    }
    static byte Get(char[] r, int idx)
    {
        return (byte)(GetNib(r[idx]) * 16 + GetNib(r[idx + 1]));
    }
    public static string Enc(string s)
    {
        var ret = new StringBuilder();
        var rand = new byte[s.Length + 1];
        byte b;
        RandomNumberGenerator.Create().GetNonZeroBytes(rand);
        var salt = rand[0];
        Add(ret, salt);
        b = (byte)((s.Length >> 8) ^ 0x34);
        Add(ret, b ^ salt);
        b = (byte)((s.Length >> 0) ^ 0x72);
        Add(ret, b ^ salt);

        for (var i = 0; i < s.Length; i++)
        {
            Add(ret, s[i] ^ salt ^ rand[i + 1]);
            ret.Append(rand[i + 1].ToString("X02"));
        }
        return ret.ToString();
    }
    public static string Dec(string s)
    {
        var ret = new List<byte>();
        var c = s.ToCharArray();
        byte b;
        if ((s.Length & 1) == 1) return "";
        var salt = Get(c, 0);
        b = Get(c, 2);
        var l1 = b ^ salt ^ 0x34;
        b = Get(c, 4);
        var l2 = b ^ salt ^ 0x72;
        var l = l1 * 256 + l2;
        if (l != ((s.Length / 4) - 1)) return "";
        for (int i = 6; i < s.Length; i += 4)
        {
            b = Get(c, i);
            var b1 = Get(c, i + 2);
            ret.Add((byte)(b ^ salt ^ b1));
        }
        return Encoding.ASCII.GetString(ret.ToArray());
    }
    static bool Compare(byte[] l, byte[] r, int count)
    {
        for (int i = 0; i < count; i++)
            if (l[i] != r[i]) return false;
        return true;
    }
    public static byte[] EncDec(byte[] s)
    {
        var md5 = MD5.Create("MD5");
        var rand = new byte[] { 30, 81, 20, 43, 14, 95, 56, 27, 68, 79, 0, 0, 0 };
        rand[rand.Length - 1] = (byte)(s.Length >> 16);
        rand[rand.Length - 2] = (byte)(s.Length >> 8);
        rand[rand.Length - 3] = (byte)(s.Length >> 0);
        var sig = md5.ComputeHash(rand);
        byte[] r;
        int k = 0;
        if (Compare(s, sig, 4))
        {
            //dec
            r = new byte[s.Length - 4];
            for (int i = 4; i < s.Length; i++)
            {
                r[i - 4] = (byte)(s[i] ^ sig[k++]);
                if (k >= sig.Length) k = 0;
            }
            return r;
        }
        //enc
        r = new byte[s.Length + 4];
        rand[rand.Length - 1] = (byte)(r.Length >> 16);
        rand[rand.Length - 2] = (byte)(r.Length >> 8);
        rand[rand.Length - 3] = (byte)(r.Length >> 0);
        var sig1 = md5.ComputeHash(rand);
        for (int i = 0; i < 4; i++)
            r[i] = sig1[i];
        for (int i = 4; i < r.Length; i++)
        {
            r[i] = (byte)(s[i - 4] ^ sig1[k++]);
            if (k >= sig1.Length) k = 0;
        }
        return r;
    }
}
class CRYPT
{
    const byte Ver = 1;
    static byte mix(byte b1)
    {
        return (byte)(b1 ^ c1[idx1++ % c1.Length] ^ c2[idx2++ % c2.Length]);
    }
    static int idx1;
    static int idx2;
    static byte[] c1 = new byte[5];
    static byte[] c2 = new byte[9];
    public static byte[] EncDec(byte[] payload)
    {
        var r = Dec(payload);
        if (r == null)
            return Enc(payload);
        return r;
    }
    public static byte[] Enc(string s)
    {
        return Enc(Encoding.ASCII.GetBytes(s));
    }
    public static byte[] Enc(byte[] payload)
    {
        var r = new List<byte>();
        var md5 = MD5.Create("MD5");
        var cip = md5.ComputeHash(payload);
        for (var i = 0; i < c1.Length; i++)
            c1[i] = cip[i];
        for (var i = 0; i < c2.Length; i++)
            c2[i] = cip[i + c1.Length];

        idx1 = 0;
        idx2 = 0;
        r.Add(0);
        r.Add(mix(24));
        r.Add(mix(2));
        r.Add(mix(80));
        r.Add(mix(Ver));
        r.Add(mix((byte)payload.Length));
        r.Add(mix((byte)(payload.Length >> 8)));
        r.Add(mix((byte)(payload.Length >> 16)));
        foreach (var b in c1)
            r.Add(b);
        foreach (var b in c2)
            r.Add(b);
        foreach (var b in payload)
            r.Add(mix(b));
        return r.ToArray();
    }

    public static string Dec(string file)
    {
        var s = File.ReadAllBytes(file);
        var t = File.ReadAllText(file);
        var r = Dec(s);
        if (r != null)
            return Encoding.ASCII.GetString(r);
        return Encoding.ASCII.GetString(s);
    }

    public static byte[] Dec(byte[] s)
    {
        var r = new List<byte>();
        var hdr = new byte[3];
        var idx = 0;
        idx1 = 0;
        idx2 = 0;
        if (s.Length < 8 + c1.Length + c2.Length)
            return null;
        if (s[idx++] != 0) return null;
        for (var i = 0; i < hdr.Length; i++)
            hdr[i] = s[idx++];
        var ver = s[idx++];
        var ll = new byte[3];
        for (var i = 0; i < ll.Length; i++)
            ll[i] = s[idx++];
        for (var i = 0; i < c1.Length; i++)
            c1[i] = s[idx++];
        for (var i = 0; i < c2.Length; i++)
            c2[i] = s[idx++];

        if (mix(hdr[0]) != 24)
            return null;
        if (mix(hdr[1]) != 2)
            return null;
        if (mix(hdr[2]) != 80)
            return null;
        if (Ver != mix(ver))
        {
            switch (ver)
            {
                default:
                    return null;
            }
        }

        var l = (int)mix(ll[0]);
        l += mix(ll[1]) << 8;
        l += mix(ll[2]) << 16;
        if (l != s.Length - c1.Length - c2.Length - 8)
            return null;
        for (var i = idx; i < s.Length; i++)
            r.Add(mix(s[i]));
        return r.ToArray();
    }

    internal static void EncFile(string f)
    {
        var fs = File.OpenRead(f);
        var sig = fs.ReadByte();
        fs.Close();
        if (sig == 0)
            return;
        var ts = new FileInfo(f).LastWriteTimeUtc;
        var b = File.ReadAllBytes(f);
        var s = Enc(b);
        File.WriteAllBytes(f, s);
        new FileInfo(f).LastWriteTimeUtc = ts;
    }

    internal static void EncFile2(string f)
    {
        var fs = File.OpenRead(f);
        var sig = fs.ReadByte();
        fs.Close();
        if (sig == 0)
            return;
        var ts = new FileInfo(f).LastWriteTimeUtc;
        var b = File.ReadAllBytes(f);
        var s = Enc(b);
        File.WriteAllBytes(f, s);
        new FileInfo(f).LastWriteTimeUtc = ts;
        SafeMove(f, f + ".jsonx");
    }

    private static void SafeMove(string f, string v)
    {
        if (File.Exists(v))
            File.Delete(v);
        File.Move(f, v);
    }

    internal static void Dec2(string f)
    {
        var fs = File.OpenRead(f);
        var sig = fs.ReadByte();
        fs.Close();
        if (sig != 0)
            return;
        var ts = new FileInfo(f).LastWriteTimeUtc;
        var b = File.ReadAllBytes(f);
        var s = EncDec(b);
        File.WriteAllBytes(f, s);
        new FileInfo(f).LastWriteTimeUtc = ts;
    }

    internal static byte[] GetDec2(string f)
    {
        var fs = File.OpenRead(f);
        var sig = fs.ReadByte();
        fs.Close();
        if (sig != 0)
            return null;
        var ts = new FileInfo(f).LastWriteTimeUtc;
        var b = File.ReadAllBytes(f);
        return EncDec(b);
    }
}

static class Hash
{
    public static string GetString(byte[] arr)
    {
        var ret = new StringBuilder();
        foreach (var b in arr)
            ret.Append(b.ToString("X02"));
        return ret.ToString();
    }
    public static string GetHash(string file)
    {
        var alg = MD5.Create();
        var f = File.OpenRead(file);
        var hash = alg.ComputeHash(f);
        f.Close();
        return GetString(hash);
    }
    public static string GetHash(byte[] b)
    {
        var alg = MD5.Create();
        var hash = alg.ComputeHash(b);
        return GetString(hash);
    }
}
