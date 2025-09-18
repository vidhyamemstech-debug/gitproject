using hwl;
using Iva.Diagroot;
using System;

namespace IvaDiag.DataModel
{
    public class Service : cService
    {
        public byte[] Req { get; private set; }
        public string ReqParam
        {
            set
            {
                if (ReqByteConfig.aBytePos == null)
                {
                    Subst(value, ReqByteConfig.iBitLen, ReqByteConfig.ByteLen, ReqByteConfig.iBytePos);
                    return;
                }
                var p = value.Split(',');
                if (p.Length - 1 != ReqByteConfig.aBytePos.Length)
                    throw new InvalidDataEntryException("Count mismatch in Multi Service");
                Subst(p[0], ReqByteConfig.iBitLen, ReqByteConfig.ByteLen, ReqByteConfig.iBytePos);
                for (var i = 0; i < ReqByteConfig.aBytePos.Length; i++)
                {
                    Subst(p[i + 1], ReqByteConfig.aBitLen[i],
                        ReqByteConfig.aBitLen[i] / 8,
                        ReqByteConfig.aBytePos[i]);
                }
            }
        }
        void Subst(string v, int bitLen, int bytLen, int bytPos)
        {
            if (string.IsNullOrWhiteSpace(v)) return;
            var f = v.Trim().Contains(" ") ? ParseFrame(v) : ParseInt(v, bitLen, this.IsLit);
            if (bytLen < f.Length) return;
            for (int i = 0; i < bytLen; i++)
            {
                if (bytPos + i >= Req.Length)
                    throw new InvalidDataEntryException("E24: " + "Incorrect request config in service: " + ServiceName);
                Req[bytPos + i] = f[i];
            }
        }
        public bool IsLit;
        public Service(cService s, bool isLit)
        {
            IsLit = isLit;
            MemberCopy(s);
            ReParse();
        }

        public void ReParse()
        {
            ReqByteConfig = new ByteConfig(base.ReqByteConfig);
            ResByteConfig = new ByteConfig(base.ResByteConfig);
            Req = ParseFrame(RequestFrame, ReqByteConfig.iBitLen);
        }
        public new ByteConfig ReqByteConfig;
        public new ByteConfig ResByteConfig;

        public static Service Get(ECUVariant ecu, string service, string requestParam)
        {
            //var key = service + "_" + requestParam;
            //if (ecu.ServiceCache.ContainsKey(key))
            //{
            //    return ecu.ServiceCache[key];
            //}
            foreach (var s in ecu.ServiceList)
            {
                if (s.ServiceName == service)
                {
                    var r = new Service(s, ecu.IsLit) { ReqParam = requestParam };
                    //ecu.ServiceCache.Add(key, r);
                    return r;
                }
            }
            throw new InvalidDataEntryException("E25: " + "Service: " + service + " not present");
        }

        public void AppendReq(byte[] d, long idx, long len)
        {
            var r = new byte[Req.Length + len];
            Array.Copy(Req, r, Req.Length);
            Array.Copy(d, idx, r, Req.Length, len);
            Req = r;
        }

        //public void SetParam(byte[] data, long idx, long len)
        //{
        //	Array.Copy(data, idx, Req, ReqByteConfig.iBytePos, len);
        //}
    }

    public class ByteConfig : cByteConfig
    {
        public readonly int ByteLen;
        public readonly bool IsValid;
        public ByteConfig(cByteConfig src)
        {
            MemberCopy(src);
            ByteLen = iBitLen / 8;
            IsValid = true;
        }
    }

    public class CommData
    {
        public readonly ECU ECU;
        public readonly IFrameFormatter FF;
        public readonly eEndian Endian;
        public readonly bool HandShakeNeeded;
        public readonly int HandShakeDelay;
        public CommData(ECU ecu)
        {
            ECU = ecu;
            FF = IFrameFormatter.Get(ecu.FrameFormatter, ecu.ECUId, ecu.TesterId);
            Endian = (eEndian)Enum.Parse(typeof(eEndian), ecu.Endian);
            var p = ECU.GetECU().GetCommParam(eCommParamType.HandShake);
            if (p == null)
            {
                HandShakeNeeded = false;
                return;
            }
            HandShakeNeeded = true;
            if (!int.TryParse(p.RoutineParam, out HandShakeDelay))
                throw new InvalidDataEntryException("Handshake Delay not numeric");
        }

        public int GetRetryDelay()
        {
            return 1000;//TODO: Get from JSON
        }
    }
}
