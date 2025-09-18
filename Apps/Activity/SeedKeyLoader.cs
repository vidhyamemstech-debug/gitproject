using hwl;
using Iva.Diagroot;
using IvaDiag.DataModel;
using System;
using System.Reflection;
using System.Text;
using System.Threading;

namespace IvaDiag.Activity
{
    public class SeedKeyLoader
    {
        Assembly asm;
        Assembly asm2;
        public string func;
        cCommParam param;

        public bool LoadDll(cCommParam p)
        {
            try
            {
                if (p == null)
                    throw new InvalidDataEntryException("SeedKeyLoader cCommParam is null");
                param = p;
                var parts = param.RoutineParam.Split(',');
                var dll = AppData.GetDllRoot() + "/" + parts[0].Trim() + ".dll";
                if (parts.Length > 1)
                    func = parts[1].Trim();
                else
                    func = "ComputeUnlockKey";
                asm2 = Assembly.LoadFile(AppData.GetDllRoot() + "/BouncyCastle.Crypto.dll");
                asm = Assembly.LoadFile(dll);
                return true;
            }
            catch (ThreadAbortException) { throw; }
            catch (Exception ex) { DBG.LogEx(this, ex); }
            return false;
        }

        public static string GetKey(cCommParam param, string s)
        {
            var ldr = new SeedKeyLoader();
            ldr.LoadDll(param);
            if (param.Routine == "SKDllLoader1")
            {
                if (!UInt32.TryParse(s.ToString(), out UInt32 seed))
                {
                    return "SKGetSeed Err: Invalid Seed";
                }
                return ldr.GetKey(seed).ToString();
            }
            else if (param.Routine == "SKDllLoader2")
            {
                if (!UInt64.TryParse(s.ToString(), out UInt64 seed))
                {
                    return "SKGetSeed Err: Invalid Seed";
                }
                var bb = HexLib.GetBytesU64BE(seed);
                var k = ldr.GetKey8(bb);
                UInt64 key = HexLib.ParseU64BE(k, 0);
                return key.ToString();
            }
            else
            {
                return "SKGetSeed Err: Invalid Routine: " + param.Routine;
            }
        }
        public static string GetKey(cCommParam param, byte[] seed)
        {
            var ldr = new SeedKeyLoader();
            ldr.LoadDll(param);
            if (param.Routine == "SKDllLoader1")
            {
                var s = HexLib.ParseU32LE(seed, 0);
                return ldr.GetKey(s).ToString();
            }
            if (param.Routine == "SKDllLoader2")
            {
                var k = ldr.GetKey8(seed);
                var key = new StringBuilder();
                for (var i = 0; i < 8; i++)
                    key.Append(k[i].ToString("X02") + " ");
                return key.ToString().Trim();
            }
            throw new InvalidDataEntryException("Invalid Seed&Key routine: " + param.Routine);
        }

        public UInt32 GetKey(UInt32 seed)
        {
            try
            {
                var alg = asm.CreateInstance("Security_access_algo.SecurityAccessUnlocker");
                var m = alg.GetType().GetMethod(func);
                var r = m.Invoke(alg, new object[] { seed });
                return (UInt32)r;
            }
            catch (ThreadAbortException) { throw; }
            catch
            {
                throw new InvalidDataEntryException("Seed and Key dll error");
            }
        }

        public byte[] GetKey8(byte[] seed)
        {
            try
            {
                var alg = asm.CreateInstance("Security_access_algo.SecurityAccessUnlocker");
                var m = alg.GetType().GetMethod(func);
                //var r = new Security_access_algo.SecurityAccessUnlocker().GetKey8(seed);
                var r = m.Invoke(alg, new object[] { seed });
                return (byte[])r;
            }
            catch (ThreadAbortException) { throw; }
            catch (Exception ex)
            {
                throw new InvalidDataEntryException(ex.Message);
            }
        }

        public bool Execute(Diagroot dr, out string msg, out ECUResponse resp)
        {
            var sess = ECUSession.GetSession(dr.ActiveECU);
            var ecu = dr.ActiveECU.GetECU();
            var parts = param.Service.Split(',');
            var skSrvsParam = param.RequestParam.Split(',');
            if (parts.Length != 2)
                throw new InvalidDataEntryException("E29: " + "Seed Key Service");
            if (skSrvsParam.Length != 2)
                throw new InvalidDataEntryException("E30: " + "Seed Key Params");

            var srvcSK = new RtnGetVal
            {
                Param = new RoutineParam
                {
                    FF = sess.ECU.FF,
                    Service = Service.Get(ecu, parts[0], skSrvsParam[0]),
                }
            };
            if (!srvcSK.ExecSync(sess))
            {
                resp = srvcSK.Resp;
                msg = "SKGetSeed Err: " + srvcSK.Resp.Result;
                return false;
            }
            if (param.Routine == "SKDllLoader1")
            {
                if (!UInt32.TryParse(srvcSK.Resp.Result, out UInt32 seed))
                {
                    resp = srvcSK.Resp;
                    msg = "SKGetSeed Err: Invalid Seed";
                    return false;
                }
                var key = GetKey(seed);
                srvcSK.Param.Service = Service.Get(ecu, parts[1], key.ToString());
            }
            else if (param.Routine == "SKDllLoader2")
            {
                var seed = new byte[8];
                for (var i = 0; i < 8; i++)
                    seed[i] = srvcSK.Resp.Payload[i + 2];
                var k = GetKey8(seed);
                var key = new StringBuilder();
                for (var i = 0; i < 8; i++)
                    key.Append(k[i].ToString("X02") + " ");
                srvcSK.Param.Service = Service.Get(ecu, parts[1], key.ToString().Trim());
            }
            else
            {
                msg = "SKGetSeed Err: Invalid Routine: " + param.Routine;
                resp = srvcSK.Resp;
                return false;
            }
            if (!srvcSK.ExecSync(sess))
            {
                resp = srvcSK.Resp;
                msg = "SKSetKey Err: " + srvcSK.Resp.Result;
                return false;
            }

            msg = "SKSetKey Success";
            resp = srvcSK.Resp;
            return true;
        }
    }
}
