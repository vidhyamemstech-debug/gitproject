using System;
using System.Collections.Generic;
using System.Text;

public static class HexLib
{
    static UInt16[] wCRCTable = new UInt16[]
    {
        0X0000, 0XC0C1, 0XC181, 0X0140, 0XC301, 0X03C0, 0X0280, 0XC241,
        0XC601, 0X06C0, 0X0780, 0XC741, 0X0500, 0XC5C1, 0XC481, 0X0440,
        0XCC01, 0X0CC0, 0X0D80, 0XCD41, 0X0F00, 0XCFC1, 0XCE81, 0X0E40,
        0X0A00, 0XCAC1, 0XCB81, 0X0B40, 0XC901, 0X09C0, 0X0880, 0XC841,
        0XD801, 0X18C0, 0X1980, 0XD941, 0X1B00, 0XDBC1, 0XDA81, 0X1A40,
        0X1E00, 0XDEC1, 0XDF81, 0X1F40, 0XDD01, 0X1DC0, 0X1C80, 0XDC41,
        0X1400, 0XD4C1, 0XD581, 0X1540, 0XD701, 0X17C0, 0X1680, 0XD641,
        0XD201, 0X12C0, 0X1380, 0XD341, 0X1100, 0XD1C1, 0XD081, 0X1040,
        0XF001, 0X30C0, 0X3180, 0XF141, 0X3300, 0XF3C1, 0XF281, 0X3240,
        0X3600, 0XF6C1, 0XF781, 0X3740, 0XF501, 0X35C0, 0X3480, 0XF441,
        0X3C00, 0XFCC1, 0XFD81, 0X3D40, 0XFF01, 0X3FC0, 0X3E80, 0XFE41,
        0XFA01, 0X3AC0, 0X3B80, 0XFB41, 0X3900, 0XF9C1, 0XF881, 0X3840,
        0X2800, 0XE8C1, 0XE981, 0X2940, 0XEB01, 0X2BC0, 0X2A80, 0XEA41,
        0XEE01, 0X2EC0, 0X2F80, 0XEF41, 0X2D00, 0XEDC1, 0XEC81, 0X2C40,
        0XE401, 0X24C0, 0X2580, 0XE541, 0X2700, 0XE7C1, 0XE681, 0X2640,
        0X2200, 0XE2C1, 0XE381, 0X2340, 0XE101, 0X21C0, 0X2080, 0XE041,
        0XA001, 0X60C0, 0X6180, 0XA141, 0X6300, 0XA3C1, 0XA281, 0X6240,
        0X6600, 0XA6C1, 0XA781, 0X6740, 0XA501, 0X65C0, 0X6480, 0XA441,
        0X6C00, 0XACC1, 0XAD81, 0X6D40, 0XAF01, 0X6FC0, 0X6E80, 0XAE41,
        0XAA01, 0X6AC0, 0X6B80, 0XAB41, 0X6900, 0XA9C1, 0XA881, 0X6840,
        0X7800, 0XB8C1, 0XB981, 0X7940, 0XBB01, 0X7BC0, 0X7A80, 0XBA41,
        0XBE01, 0X7EC0, 0X7F80, 0XBF41, 0X7D00, 0XBDC1, 0XBC81, 0X7C40,
        0XB401, 0X74C0, 0X7580, 0XB541, 0X7700, 0XB7C1, 0XB681, 0X7640,
        0X7200, 0XB2C1, 0XB381, 0X7340, 0XB101, 0X71C0, 0X7080, 0XB041,
        0X5000, 0X90C1, 0X9181, 0X5140, 0X9301, 0X53C0, 0X5280, 0X9241,
        0X9601, 0X56C0, 0X5780, 0X9741, 0X5500, 0X95C1, 0X9481, 0X5440,
        0X9C01, 0X5CC0, 0X5D80, 0X9D41, 0X5F00, 0X9FC1, 0X9E81, 0X5E40,
        0X5A00, 0X9AC1, 0X9B81, 0X5B40, 0X9901, 0X59C0, 0X5880, 0X9841,
        0X8801, 0X48C0, 0X4980, 0X8941, 0X4B00, 0X8BC1, 0X8A81, 0X4A40,
        0X4E00, 0X8EC1, 0X8F81, 0X4F40, 0X8D01, 0X4DC0, 0X4C80, 0X8C41,
        0X4400, 0X84C1, 0X8581, 0X4540, 0X8701, 0X47C0, 0X4680, 0X8641,
        0X8201, 0X42C0, 0X4380, 0X8341, 0X4100, 0X81C1, 0X8081, 0X4040
    };

    public static int GetArrLen(object[] arr)
    {
        if (arr == null) return 0;
        return arr.Length;
    }

    public static string GetHexString(uint v)
    {
        throw new NotImplementedException();
    }

    public static string GetHexString(IEnumerable<byte> bb, int count = int.MaxValue, int idx = 0)
    {
        var ret = new StringBuilder();
        foreach (var b in bb)
        {
            if (idx > 0) { idx--; continue; }
            ret.Append(b.ToString("X02"));
            ret.Append(' ');
            if (--count <= 0)
                break;
        }
        if (ret.Length <= 0)
            return "";
        return ret.ToString(0, ret.Length - 1);
    }

    public static Int64 ParseHexFrame(string s)
    {
        var bb = GetHex(s);
        Int64 r = 0;
        foreach (var b in bb)
        {
            r *= 0x100;
            r += b;
        }
        return r;
    }

    public static Int64 ParseInt(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return 0;
        return s.StartsWith("$") ?
            Int64.Parse(s.Substring(1), System.Globalization.NumberStyles.HexNumber) :
            Int64.Parse(s);
    }

    public static UInt16 GetModBusRTUCs(byte[] bb, int len = -1, int idx = 0)
    {
        byte nTemp;
        UInt16 wCRCWord = 0xFFFF;
        var wLength = len > 0 ? len : bb.Length - idx;
        for (int i = 0; i < wLength; i++)
        {
            nTemp = (byte)(bb[i + idx] ^ wCRCWord);
            wCRCWord >>= 8;
            wCRCWord ^= wCRCTable[nTemp];
        }
        return wCRCWord;
    }

    public static void FillModBusRTUCs(byte[] bb)
    {
        int wLength = bb.Length - 2;
        ushort wCRCWord = GetModBusRTUCs(bb, wLength);
        bb[wLength + 1] = (byte)(wCRCWord >> 8);
        bb[wLength] = (byte)wCRCWord;
    }


    public static bool IsHex(string s, out string res)
    {
        var t = s.ToLowerInvariant().Trim();

        if (t.StartsWith("0x"))
            t = t.Remove(0, 2);
        res = t;
        foreach (var c in t)
            if (!IsHex(c))
                return false;
        return true;
    }

    public static bool IsHex(char c)
    {
        if (c >= '0' && c <= '9')
            return true;
        if (c >= 'a' && c <= 'f')
            return true;
        return false;
    }

    public static byte GetNibChar(int b)
    {
        if (b < 10)
            return (byte)(b + 0x30);
        return (byte)(b - 10 + 0x41);
    }

    public static byte[] GetHex(string str)
    {
        var ret = new List<byte>();
        var s = str.Replace(" ", "");
        for (int i = 0; i < s.Length; i += 2)
            ret.Add(byte.Parse(s[i].ToString() + s[i + 1].ToString(),
                    System.Globalization.NumberStyles.HexNumber));
        return ret.ToArray();
    }
    public static bool GetHex(string txt, ref byte[] b)
    {
        var ss = txt.Split(' ');
        var ret = new List<byte>();
        foreach (var s in ss)
        {
            if (!IsHex(s, out string t))
                return false;
            if (t.Length % 2 == 1)
                t = "0" + t;
            ret.AddRange(GetHex(t));
        }
        b = ret.ToArray();
        return true;
    }
    public static byte[] GetHexBytes(string hexblock)
    {
        var tt = hexblock.Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
        var ss = tt.Split(' ');
        var ret = new List<byte>();
        foreach (var s in ss)
        {
            if (s == "")
                continue;
            if (!IsHex(s, out string t))
                return null;
            if (t.Length % 2 == 1)
                t = "0" + t;
            ret.AddRange(GetHex(t));
        }
        return ret.ToArray();
    }
    public static byte[] GetBytesU32LE(uint v)
    {
        var r = new byte[4];
        r[0] = (byte)(v & 0xff);
        r[1] = (byte)((v >> 8) & 0xff);
        r[2] = (byte)((v >> 16) & 0xff);
        r[3] = (byte)((v >> 24) & 0xff);
        return r;
    }
    public static byte[] GetBytesU32BE(uint v)
    {
        var r = new byte[4];
        r[3] = (byte)(v & 0xff);
        r[2] = (byte)((v >> 8) & 0xff);
        r[1] = (byte)((v >> 16) & 0xff);
        r[0] = (byte)((v >> 24) & 0xff);
        return r;
    }
    public static byte[] GetBytesU64LE(UInt64 v)
    {
        var r = new byte[8];
        r[0] = (byte)(v & 0xff);
        r[1] = (byte)((v >> 8) & 0xff);
        r[2] = (byte)((v >> 16) & 0xff);
        r[3] = (byte)((v >> 24) & 0xff);
        r[4] = (byte)((v >> 32) & 0xff);
        r[5] = (byte)((v >> 40) & 0xff);
        r[6] = (byte)((v >> 48) & 0xff);
        r[7] = (byte)((v >> 56) & 0xff);
        return r;
    }
    public static byte[] GetBytesU64BE(UInt64 v)
    {
        var r = new byte[8];
        r[7] = (byte)(v & 0xff);
        r[6] = (byte)((v >> 8) & 0xff);
        r[5] = (byte)((v >> 16) & 0xff);
        r[4] = (byte)((v >> 24) & 0xff);
        r[3] = (byte)((v >> 32) & 0xff);
        r[2] = (byte)((v >> 40) & 0xff);
        r[1] = (byte)((v >> 48) & 0xff);
        r[0] = (byte)((v >> 56) & 0xff);
        return r;
    }
    public static byte[] GetBytesU16LE(uint v)
    {
        var r = new byte[2];
        r[0] = (byte)(v & 0xff);
        r[1] = (byte)((v >> 8) & 0xff);
        return r;
    }
    public static UInt16 ParseU16LE(byte[] v, int idx)
    {
        int r = v[idx];
        r += v[idx + 1] * 0x100;
        return (UInt16)r;
    }
    public static UInt32 ParseU32LE(byte[] v, int idx)
    {
        int r = v[idx];
        r += v[idx + 1] * 0x100;
        r += v[idx + 2] * 0x10000;
        r += v[idx + 3] * 0x1000000;
        return (UInt32)r;
    }
    public static UInt32 ParseU32BE(byte[] v, int idx)
    {
        int r = v[idx + 3];
        r += v[idx + 2] * 0x100;
        r += v[idx + 1] * 0x10000;
        r += v[idx + 0] * 0x1000000;
        return (UInt32)r;
    }
    public static UInt64 ParseU64BE(byte[] v, int idx)
    {
        UInt64 r = ParseU32BE(v, idx + 4);
        r += (UInt64)ParseU32BE(v, idx) * 0x100000000;
        return r;
    }
    public static UInt64 ParseU64LE(byte[] v, int idx)
    {
        UInt64 r = ParseU32LE(v, idx);
        r += (UInt64)ParseU32LE(v, idx + 4) * 0x100000000;
        return r;
    }
}

