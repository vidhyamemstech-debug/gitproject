using System.Collections.Generic;

namespace hwl
{
    public abstract class IFrameFormatter
    {
        static Dictionary<string, IFrameFormatter> _cache = new Dictionary<string, IFrameFormatter>();
        public static IFrameFormatter Get(string name, string ecuId, string testerId)
        {
            var k = name + "_" + ecuId + "_" + testerId;
            if (!_cache.ContainsKey(k))
            {
                switch (name)
                {
                    case "Type1": _cache.Add(k, new FFType1(ecuId, testerId)); break;
                    case "Type2": _cache.Add(k, new FFType2(ecuId, testerId)); break;
                    case "Type3": _cache.Add(k, new FFType3(ecuId, testerId)); break;
                    case "TypeKL4": _cache.Add(k, new FFTypeKL4(ecuId, testerId)); break;
                    default: _cache.Add(k, null); break;
                }
            }
            return _cache[k];
        }
        public abstract byte[] GetReq(byte[] r);
        public abstract ECUResponse GetResponse(byte[] r);
    }

    public static class NegResp
    {
        public static string Translate(ECUResponse resp)
        {
            if (resp.ErrType == ECUResponse.ErrorType.NegativeResponse)
                return "NRC[" + resp.ErrCode.ToString("X02") + "]: " + Translate(resp.ErrCode);
            return resp.ErrType + ": " + resp.ErrCode;
        }

        public static string Translate(byte neg)
        {
            switch (neg)
            {
                case 0x10: return "General Reject";
                case 0x11: return "Service Not Supported";
                case 0x12: return "subFunctionNotSupported";
                case 0x13: return "Invalid Format";
                case 0x14: return "Response Too Long";
                case 0x21: return "Busy Repeat Request";
                case 0x22: return "Conditions Not Correct";
                case 0x24: return "Request Sequence Error";
                case 0x31: return "Request Out Of Range";
                case 0x33: return "Security Access Denied";
                case 0x35: return "Invalid Key";
                case 0x36: return "Exceed Number Of Attempts";
                case 0x37: return "Required Time Delay Not Expired";
                case 0x70: return "Upload Download Not Accepted";
                case 0x71: return "Transfer Data Suspended";
                case 0x72: return "General Programming Failure";
                case 0x73: return "Wrong Block Sequence Counter";
                case 0x78: return "Response Pending";
                case 0x7E: return "SubFunction Not Supported In ActiveSession";
                case 0x7F: return "Service Not Supported In ActiveSession";
                case 0x81: return "Rpm Too High";
                case 0x82: return "Rpm Too Low";
                case 0x83: return "Engine Is Running";
                case 0x84: return "Engine Is Not Running";
                case 0x85: return "Engine Run Time Too Low";
                case 0x86: return "Temperature Too High";
                case 0x87: return "Temperature Too Low";
                case 0x88: return "Vehicle Speed Too High";
                case 0x89: return "Vehicle Speed Too Low";
                case 0x8A: return "Pedal Too High";
                case 0x8B: return "Pedal Too Low";
                case 0x8C: return "Transmission Not In Neutral";
                case 0x8D: return "Transmission Not In Gear";
                case 0x8F: return "Brake Pedal Not Pressed";
                case 0x90: return "Transmission Not In Park";
                case 0x91: return "Torque Converter Clutch Locked";
                case 0x92: return "Voltage Too High";
                case 0x93: return "Voltage Too Low";
            }
            return "$" + neg.ToString("X");
        }
    }

    public class FFType3 : FFType1
    {
        public FFType3(string ecuId, string testerId) : base(ecuId, testerId)
        {
        }
        public override byte[] GetReq(byte[] r)
        {
            if (r.Length < 8)
                Req = new byte[8];
            else
                Req = new byte[r.Length + 1];
            Req[0] = (byte)r.Length;
            for (int i = 0; i < r.Length; i++)
                Req[i + 1] = r[i];
            return Req;
        }
    }
    public class FFType1 : IFrameFormatter
    {
        private readonly string ecuId;
        private readonly string testerId;

        public FFType1(string ecuId, string testerId)
        {
            this.ecuId = ecuId;
            this.testerId = testerId;
        }
        protected byte[] Req;
        public override byte[] GetReq(byte[] r)
        {
            Req = new byte[r.Length + 1];
            Req[0] = (byte)r.Length;
            for (int i = 0; i < r.Length; i++)
                Req[i + 1] = r[i];
            return Req;
        }

        public override ECUResponse GetResponse(byte[] r)
        {
            var ret = new ECUResponse();
            if (r == null)
            {
                ret.ErrType = ECUResponse.ErrorType.Timeout;
                return ret;
            }

            //var hdr = new byte[1];
            //hdr[0] = r[0];
            //ret.Header = hdr;
            int len = r[0];
            int idx = 1;
            if (len == 255)
            {
                len = (r[1] * 256) + r[2];
                idx += 2;
            }
            var payload = new byte[len];
            if (r.Length < payload.Length)
            {
                ret.ErrCode = (byte)payload.Length;
                ret.ErrType = ECUResponse.ErrorType.CorruptResponse;
                return ret;
            }

            for (var i = 0; i < payload.Length; i++)
                payload[i] = r[idx++];

            ret.Payload = payload;

            if (payload[0] == (Req[1] + 0x40))
            {
                ret.IsPositive = true;
                return ret;
            }

            if (payload[0] == 0x7f && payload.Length > 2)
            {
                ret.ErrCode = payload[2];
                if (ret.ErrCode == 0x78)
                    ret.ErrType = ECUResponse.ErrorType.ResponsePending;
                else
                    ret.ErrType = ECUResponse.ErrorType.NegativeResponse;
                ret.Result = NegResp.Translate(ret);
            }
            else
            {
                ret.ErrCode = payload[0];
                ret.ErrType = ECUResponse.ErrorType.InvalidResponse;
            }
            return ret;
        }
    }
    public class FFTypeKL4 : IFrameFormatter
    {
        private readonly string ecuId;
        private readonly string testerId;

        public FFTypeKL4(string ecuId, string testerId)
        {
            this.ecuId = ecuId;
            this.testerId = testerId;
        }
        byte[] Req = null;
        public override byte[] GetReq(byte[] r)
        {
            Req = r;
            return r;
        }

        public override ECUResponse GetResponse(byte[] r)
        {
            var ret = new ECUResponse();
            if (r == null || r.Length < 4)
            {
                ret.ErrType = ECUResponse.ErrorType.Timeout;
                return ret;
            }

            int len = r[0] & (~0xC0);
            int idx = 3;
            if (len == 0)
            {
                len = r[idx];
                idx = 4;
            }
            var payload = new byte[len];
            if (idx + r.Length < payload.Length)
            {
                ret.ErrCode = (byte)payload.Length;
                ret.ErrType = ECUResponse.ErrorType.CorruptResponse;
                return ret;
            }

            for (var i = 0; i < payload.Length; i++)
                payload[i] = r[idx++];

            ret.Payload = payload;

            if (payload[0] == (Req[0] + 0x40))
            {
                ret.IsPositive = true;
                return ret;
            }

            if (payload[0] == 0x7f && payload.Length > 2)
            {
                ret.ErrCode = payload[2];
                if (ret.ErrCode == 0x78)
                    ret.ErrType = ECUResponse.ErrorType.ResponsePending;
                else
                    ret.ErrType = ECUResponse.ErrorType.NegativeResponse;
                ret.Result = NegResp.Translate(ret);
            }
            else
            {
                ret.ErrCode = payload[0];
                ret.ErrType = ECUResponse.ErrorType.InvalidResponse;
            }
            return ret;
        }
    }

    public class FFType2 : IFrameFormatter
    {
        private readonly string ecuId;
        private readonly string testerId;

        public FFType2(string ecuId, string testerId)
        {
            this.ecuId = ecuId;
            this.testerId = testerId;
        }

        public override byte[] GetReq(byte[] r)
        {
            return r;
        }

        public override ECUResponse GetResponse(byte[] r)
        {
            var ret = new ECUResponse();
            if (r == null)
            {
                ret.ErrType = ECUResponse.ErrorType.Timeout;
                return ret;
            }
            if (r.Length < 5)
            {
                ret.ErrType = ECUResponse.ErrorType.InvalidResponse;
                return ret;
            }
            var hdr = new byte[4];
            for (var i = 0; i < 4; i++)
                hdr[i] = r[i];
            //ret.Header = hdr;
            var payload = new byte[r.Length - 4];
            for (var i = 0; i < payload.Length; i++)
                payload[i] = r[i + 4];
            ret.Payload = payload;
            ret.IsPositive = true;
            return ret;
        }
    }
}
