using hwl;
using Iva.Diagroot;
using IvaDiag.DataModel;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;

namespace IvaDiag.Activity
{
    public class RoutineParam
    {
        public Service Service;
        public IFrameFormatter FF;
        public string Param;
        public ByteConfig RespByteConfig;
    }

    public abstract class IRoutine : IDisposable
    {
        public int Retry = 0;
        public int RetryDelay_ms = 100;
        public virtual void Init(CommSession sess)
        {

        }

        public virtual bool ExecSync(CommSession sess)
        {
            return true;
        }
        public virtual bool ExecSync_WkUp(CommSession sess)
        {
            return true;
        }
        public virtual bool ExecSync2(CommSession sess)
        {
            return true;
        }
        public virtual bool ExecSyncEOL(CommSession sess)
        {
            return true;
        }
        public RoutineParam Param { get; set; }
        public ECUResponse Resp { get; protected set; }
        public virtual bool Stop()
        {
            return false;
        }
        public virtual void Dispose()
        {
            Stop();
        }

        public static bool ExecRtn(RtnGetVal rtn, CommSession sess, ECUVariant ecu,
            string ser, string param)
        {
            rtn.Param = new RoutineParam   //assigning param value here
            {
                FF = sess.ECU.FF,
                Service = Service.Get(ecu, ser, param)
            };

            return rtn.ExecSync(sess);
        }

        public static bool ExecRtn(RtnGetVal rtn, CommSession sess, Service ser)
        {
            rtn.Param = new RoutineParam
            {
                FF = sess.ECU.FF,
                Service = ser
            };
            return rtn.ExecSync(sess);
        }

        public static string GetHexString(IEnumerable<byte> bb, int count = int.MaxValue, int idx = 0, string delimiter = " ")
        {
            var bytePos = 0;
            var ret = new StringBuilder();
            foreach (var b in bb)
            {
                if (bytePos++ >= idx)
                {
                    ret.Append(b.ToString("X02"));
                    ret.Append(delimiter);
                    if (--count <= 0)
                        break;
                }
            }
            if (ret.Length <= 0)
                return "";
            return ret.ToString(0, ret.Length - delimiter.Length);
        }

        public virtual void SetValue(string v)
        {
            throw new NotImplementedException();
        }
    }

    public class RtnEmpty : IRoutine { }

    public class RtnHandShake : RtnGenSendRecv
    {

    }
    public delegate void IdxValchanged(int idx, string v);
    public delegate void StrValchanged(string item, string v);
    public class RtnDTCReadEnv : IRoutine
    {
        public Tuple<string, string, string>[] Result;
        string code;
        bool isHistory;
        public RtnDTCReadEnv(string c, bool isHistory)
        {
            code = c;
            this.isHistory = isHistory;
        }
        public override bool ExecSync(CommSession sess)
        {
            var ecu = sess.ECU.GetECU();
            Service ser = null;
            switch (ecu.DTCConfig.EnvReadType)
            {
                case "Type2":
                    var parts = code.Split('_');
                    var param = "$" + RtnDTCRead.DecodePCode(parts[0]).ToString("X04") + parts[1];
                    ser = isHistory ? sess.GetHistService(1, param) :
                            Service.Get(ecu, ecu.DTCConfig.EnvReadServices, param);
                    break;
                default:

                case "Type1":
                    ser = isHistory ? sess.GetHistService(1, RtnDTCRead.DecodePCode(code).ToString()) :
                            Service.Get(ecu, ecu.DTCConfig.EnvReadServices, RtnDTCRead.DecodePCode(code).ToString());
                    break;
            }
            var res = new List<Tuple<string, string, string>>();
            if (ser == null)
            {
                Result = res.ToArray();
                return true;
            }
            var resp = sess.ExecService(ser);
            if (!resp.IsPositive) return false;
            var dtcCfg = new DTCConfig(ecu.DTCConfig, ecu);
            var envList = dtcCfg.GetEnvDynList(code);
            if (envList == null) return false;
            if (envList.Length < 1) return false;
            var stPos = ser.ResByteConfig.iBytePos;
            for (int i = 0; i < envList.Length; i++)
            {
                var env = envList[i];
                if (env == null) continue;
                if (resp.Payload.Length > stPos + i)
                    env.Apply(resp.Payload, stPos + i);
                res.Add(new Tuple<string, string, string>(env.DispText, env.Value, env.Unit));
            }
            Result = res.ToArray();
            return true;
        }
    }
    public class RtnDTCRead : IRoutine
    {
        bool isHistory;
        public RtnDTCRead(bool isHistory)
        {
            this.isHistory = isHistory;
        }
        internal Tuple<string, string, string>[] Result;
        cDTCConfig cfg;
        public override bool ExecSync(CommSession sess)
        {
            cfg = sess.ECU.GetECU().DTCConfig;
            switch (cfg.ReadType)
            {
                case "Type3": //DTC+Sub Type 1 byte
                    {
                        var s = isHistory ? sess.GetHistService(0, "") :
                                    Service.Get(sess.ECU.GetECU(), cfg.ReadServices, "");
                        var r = sess.ExecService(s);
                        Result = ParseType3(s, r);
                    }
                    break;

                case "Type2": //DTC+Sub Type
                    {
                        var s = isHistory ? sess.GetHistService(0, "") :
                                    Service.Get(sess.ECU.GetECU(), cfg.ReadServices, "");
                        var r = sess.ExecService(s);
                        Result = ParseType2(s, r);
                    }
                    break;

                case "Type1":
                    {
                        var s = isHistory ? sess.GetHistService(0, "") :
                                    Service.Get(sess.ECU.GetECU(), cfg.ReadServices, "");
                        var r = sess.ExecService(s);
                        Result = ParseType1(s, r);
                    }
                    break;
                default:
                    throw new InvalidDataEntryException("Error in DTC Authoring");
            }
            return true;
        }

        private Tuple<string, string, string>[] ParseType1(Service s, ECUResponse r)
        {
            var ret = new List<Tuple<string, string, string>>();
            if (!r.IsPositive)
            {
                ret.Add(new Tuple<string, string, string>("----",
                    "DTC Reading Error: " + NegResp.Translate(r), ""));
                return ret.ToArray();
            }
            var resp = r.Payload;
            for (int i = 3; i < resp.Length - 3; i += 4)
            {
                var code = GetPCode(resp[i], resp[i + 1]);
                if (code == "U3FFF") break;
                ret.Add(new Tuple<string, string, string>(code,
                    cfg.GetDesc(code),
                    GetStatus(resp[i + 3])));
            }
            if (ret.Count == 0)
                ret.Add(new Tuple<string, string, string>(" ", "No DTCs", ""));
            return ret.ToArray();
        }

        private Tuple<string, string, string>[] ParseType2(Service s, ECUResponse r)
        {
            var ret = new List<Tuple<string, string, string>>();
            if (!r.IsPositive)
            {
                ret.Add(new Tuple<string, string, string>("----",
                    "DTC Reading Error: " + NegResp.Translate(r), ""));
                return ret.ToArray();
            }
            var resp = r.Payload;
            for (int i = 3; i < resp.Length - 3; i += 4)
            {
                var code = GetPCode(resp[i], resp[i + 1]) + "_" + resp[i + 2].ToString("X02");
                if (code == "U3FFF_FF") break;
                ret.Add(new Tuple<string, string, string>(code,
                    cfg.GetDesc(code),
                    GetStatus(resp[i + 3])));
            }
            if (ret.Count == 0)
                ret.Add(new Tuple<string, string, string>(" ", "No DTCs", ""));
            return ret.ToArray();
        }

        private Tuple<string, string, string>[] ParseType3(Service s, ECUResponse r)
        {
            var ret = new List<Tuple<string, string, string>>();
            if (!r.IsPositive)
            {
                ret.Add(new Tuple<string, string, string>("----",
                    "DTC Reading Error: " + NegResp.Translate(r), ""));
                return ret.ToArray();
            }
            var resp = r.Payload;
            var byteLen = s.ResByteConfig.iBitLen / 8;
            if (byteLen <= 0)
                throw new InvalidDataEntryException("DTC ResByteConfig.iBitLen is 0");
            for (int i = s.ResByteConfig.iBytePos; i < resp.Length - s.ResByteConfig.iBytePos; i += byteLen)
            {
                var code = GetPCode(resp[i], resp[i + 1]);
                if (code == "U3FFF") break;
                ret.Add(new Tuple<string, string, string>(code,
                    cfg.GetDesc(code),
                    byteLen > 2 ? GetStatus(resp[i + 2]) : ""));
            }
            if (ret.Count == 0)
                ret.Add(new Tuple<string, string, string>(" ", "No DTCs", ""));
            return ret.ToArray();
        }

        private string GetStatus(byte v)
        {
            if ((v & 1) > 0) return "DTC1";
            if ((v & 2) > 0) return "DTC2";
            if ((v & 4) > 0) return "DTC4";
            if ((v & 8) > 0) return "DTC8";
            return "";
        }

        public static int DecodePCode(string code)
        {
            if (!int.TryParse(code.Substring(1), System.Globalization.NumberStyles.HexNumber, null, out int ret))
                return 0;
            switch (code[0])
            {
                case 'P': return ret;
                case 'B': return ret + 0x4000;
                case 'C': return ret + 0x8000;
                default: return ret + 0xC000;
            }
        }

        public static string GetPCode(byte v1, byte v2)
        {
            string ret = ((v1 * 256 + v2) & 0x3FFF).ToString("X04");

            switch (v1 >> 6)
            {
                case 0: return "P" + ret;
                case 1: return "C" + ret;
                case 2: return "B" + ret;
                default: return "U" + ret;
            }
        }
    }

    public class RtnIdent : IRoutine
    {
        Diagroot dr;
        public RtnIdent(Diagroot dr)
        {
            this.dr = dr;
        }
        public event IdxValchanged Valchanged;
        public override bool ExecSync(CommSession sess)
        {
            var idents = dr.ActiveECU.GetECU().Identification;
            var ecu = dr.ActiveECU;
            for (var i = 0; i < idents.Length; i++)
            {
                var p = idents[i];
                var r = RoutineFactory.Get(p.Routine);
                r.Param = new RoutineParam
                {
                    Param = p.RoutineParam,
                    RespByteConfig = new ByteConfig(p.RespByteConfig),
                    Service = Service.Get(ecu.GetECU(), p.ServiceName,
                                        p.RequestParam.ToString()),
                    FF = IFrameFormatter.Get(ecu.FrameFormatter, ecu.ECUId, ecu.TesterId)
                };
                r.ExecSync(sess);
                Valchanged(i, r.Resp.Result);
            }
            return true;
        }
        public override bool ExecSync_WkUp(CommSession sess)
        {
            var idents = dr.ActiveECU.GetECU().Identification;
            var ecu = dr.ActiveECU;
            for (var i = 0; i < idents.Length; i++)
            {
                var p = idents[i];
                var r = RoutineFactory.Get(p.Routine);
                r.Param = new RoutineParam
                {
                    Param = p.RoutineParam,
                    RespByteConfig = new ByteConfig(p.RespByteConfig),
                    Service = Service.Get(ecu.GetECU(), p.ServiceName,
                                        p.RequestParam.ToString()),
                    FF = IFrameFormatter.Get(ecu.FrameFormatter, ecu.ECUId, ecu.TesterId)
                };
                r.ExecSync(sess);
            }
            return true;
        }
    }

    public class RtnDiagSKGen : IRoutine
    {
        Service srvc;
        ECUVariant ecu;
        Diagroot dr;
        public RtnDiagSKGen(Diagroot dr, string srvc, string par)
        {
            this.dr = dr;
            ecu = dr.ActiveECU.GetECU();
            this.srvc = Service.Get(ecu, srvc, par);
        }

        public override bool ExecSync(CommSession sess)
        {
            var rtn = new RtnGetVal();

            #region DiagSession
            var diagS = ecu.GetCommParam(eCommParamType.ActuatorDiagSession);
            if (diagS != null && !ExecRtn(rtn, sess,
                Service.Get(ecu, diagS.Service, diagS.RequestParam)))
            {
                Resp = rtn.Resp;
                return false;
            }
            #endregion

            #region Seed&Key
            var skDllParam = ecu.GetCommParam(eCommParamType.ActuatorSKDll);
            if (skDllParam != null)
            {
                var SKDll = new SeedKeyLoader();
                SKDll.LoadDll(skDllParam);
                if (!SKDll.Execute(dr, out string msg, out ECUResponse resp))
                {
                    Resp = resp;
                    return false;
                }
            }
            #endregion
            var r = ExecRtn(rtn, sess, srvc);
            Resp = rtn.Resp;
            return r;
        }
    }

    public class RtnActuator : IRoutine
    {
        Diagroot dr;
        Actuator act;
        Actuator act2;
        readonly Action statusCallback;
        public bool IgnoreCommonDiagSession = false;
        public bool IgnoreCommonSKDLL = false;
        public RtnActuator(Diagroot dr, Actuator act, Action statusCallback)
        {
            this.statusCallback = statusCallback;
            this.dr = dr;
            this.act = act;
        }
        public RtnActuator(Diagroot dr, Actuator act, Actuator act2, Action statusCallback)
        {
            this.statusCallback = statusCallback;
            this.dr = dr;
            this.act = act;
            this.act2 = act2;
        }

        enum _exitReason { EXP, TIMER, MON, STOP };

        public bool AllowStop;
        string setVal;
        public override void SetValue(string v)
        {
            setVal = v;
            userFlag.Set();
        }
        bool ExecAuto_n(CommSession sess, dynamic p)   //EvacFill
        {

            var ecu = dr.ActiveECU.GetECU();
            var rtn = new RtnGetVal();
            p.Timer = (Convert.ToUInt32(act.time[0])) * p.conv;
            if (!IgnoreCommonDiagSession)
            {
                #region DiagSession
                var diagS = ecu.GetCommParam(eCommParamType.ActuatorDiagSession);

                if (diagS != null && !ExecRtn(rtn, sess, ecu, diagS.Service, diagS.RequestParam))
                {
                    act.Status = "Failed";
                    act.Result = rtn.Resp.Result;
                    Resp = rtn.Resp;
                    statusCallback();
                    return false;
                }
                #endregion
            }
            if (!IgnoreCommonSKDLL)
            {
                #region Seed&Key
                var skDllParam = ecu.GetCommParam(eCommParamType.ActuatorSKDll);
                if (skDllParam != null)
                {
                    var SKDll = new SeedKeyLoader();
                    SKDll.LoadDll(skDllParam);
                    if (!SKDll.Execute(dr, out string msg, out ECUResponse resp))
                    {
                        Resp = resp;
                        return false;
                    }
                }
                #endregion

                var t = p.GetType();
                AllowStop = (t != typeof(Actuator_START_TIMER_RES_Param)) && !string.IsNullOrEmpty(p.Services[(int)SerType.STOP]);
                bool monitor = t.ToString().Contains("MON") && !string.IsNullOrEmpty(p.Services[(int)SerType.MON]);
                bool isTimer = t.ToString().Contains("TIMER") && (p.Timer > 0);

                if (!ExecRtn(rtn, sess, ecu, p.Services[(int)SerType.START], p.Start))   //need to modify here
                {
                    act.Status = "Failed";
                    act.Result = rtn.Resp.Result;
                    Resp = rtn.Resp;
                    statusCallback();
                    return false;
                }

                _exitReason exitReason = _exitReason.EXP;
                DateTime ts = DateTime.Now;

                while (true)
                {
                    var diff = (DateTime.Now - ts).TotalMilliseconds;
                    // check for timer
                    if (isTimer && diff >= p.Timer)
                    {
                        exitReason = _exitReason.TIMER;
                        break;
                    }

                    if (monitor)
                    {
                        if (!ExecRtn(rtn, sess, ecu, p.Services[(int)SerType.MON], p.Mon))
                        {
                            act.Status = "Monitor: Failed";
                            act.Result = rtn.Resp.Result;
                            Resp = rtn.Resp;
                            statusCallback();
                            return false;
                        }
                        Debug.Print(rtn.Resp.Result);
                        if (rtn.Resp.Result != p.MonVal)
                        {
                            exitReason = _exitReason.MON;
                            break;
                        }
                    }
                    string s;
                    if (isTimer && !monitor)
                        s = "Remaining: " + ((p.Timer - diff) / 1000).ToString("0.0") + " s";
                    else if (monitor)
                        s = "Running: " + (diff / 1000).ToString("0.0") + " s";
                    else
                        s = "Started";

                    act.Status = s;
                    statusCallback();

                    if (userFlag.WaitOne(new TimeSpan(0, 0, 0, 0, 100)))
                    {
                        if (AllowStop || (!isTimer && !monitor))
                        {
                            exitReason = _exitReason.STOP;
                            break;
                        }
                    }
                }

                Resp = rtn.Resp;

                if (AllowStop)
                {
                    if (!ExecRtn(rtn, sess, ecu, p.Services[(int)SerType.STOP], p.Stop))
                    {
                        act.Status = "Failed";
                        act.Result = rtn.Resp.Result;
                        statusCallback();
                        return false;
                    }
                }

                if (!ExecRtn(rtn, sess, ecu, p.Services[(int)SerType.RES], p.Res))
                {
                    act.Status = "Get Result: Failed";
                    act.Result = rtn.Resp.Result;
                    //act.Result = "Exception";
                    statusCallback();
                    return false;
                }

                switch (exitReason)
                {
                    case _exitReason.MON:
                        act.Status = "Completed";
                        break;
                    case _exitReason.STOP:
                        act.Status = !isTimer && !monitor ? "Completed" : "Stopped";
                        act.Result = "Aborted by User";  // newly added
                        break;
                    case _exitReason.TIMER:
                        act.Status = monitor ? "Timeout[" + p.Timer + "]" : "Completed";
                        break;
                    default:
                        act.Status = "Unknown";
                        break;
                }
            }

            var resultCheck = !string.IsNullOrEmpty(p.ResVal);
            var resultMatch = rtn.Resp.Result == p.ResVal;
            act.Result = resultCheck ? (resultMatch ? "Success" : "Unsuccess") : rtn.Resp.Result;    //result value either success or 0
            statusCallback();
            return true;
        }
        bool ExecAuto(CommSession sess, dynamic p)
        {
            var ecu = dr.ActiveECU.GetECU();
            var rtn = new RtnGetVal();
            if (!IgnoreCommonDiagSession)
            {
                #region DiagSession
                var diagS = ecu.GetCommParam(eCommParamType.ActuatorDiagSession);

                if (diagS != null && !ExecRtn(rtn, sess, ecu, diagS.Service, diagS.RequestParam))
                {
                    act.Status = "Failed";
                    act.Result = rtn.Resp.Result;
                    Resp = rtn.Resp;
                    statusCallback();
                    return false;
                }
                #endregion
            }
            if (!IgnoreCommonSKDLL)
            {
                #region Seed&Key
                var skDllParam = ecu.GetCommParam(eCommParamType.ActuatorSKDll);
                if (skDllParam != null)
                {
                    var SKDll = new SeedKeyLoader();
                    SKDll.LoadDll(skDllParam);
                    if (!SKDll.Execute(dr, out string msg, out ECUResponse resp))
                    {
                        Resp = resp;
                        return false;
                    }
                }
            }

            #endregion

            var t = p.GetType();
            AllowStop = (t != typeof(Actuator_START_TIMER_RES_Param)) && !string.IsNullOrEmpty(p.Services[(int)SerType.STOP]);
            bool monitor = t.ToString().Contains("MON") && !string.IsNullOrEmpty(p.Services[(int)SerType.MON]);
            bool isTimer = t.ToString().Contains("TIMER") && (p.Timer > 0);

            if (!ExecRtn(rtn, sess, ecu, p.Services[(int)SerType.START], p.Start))   //need to modify here
            {
                act.Status = "Failed";
                act.Result = rtn.Resp.Result;
                Resp = rtn.Resp;
                statusCallback();
                return false;
            }

            _exitReason exitReason = _exitReason.EXP;
            DateTime ts = DateTime.Now;
            int retry_count = 0;
            while (true)
            {
                var diff = (DateTime.Now - ts).TotalMilliseconds;
                // check for timer
                if (isTimer && diff >= p.Timer)
                {
                    exitReason = _exitReason.TIMER;
                    break;
                }

                if (monitor)
                {
                    if (!ExecRtn(rtn, sess, ecu, p.Services[(int)SerType.MON], p.Mon))
                    {
                        if (retry_count++ >= 2)
                        {
                            act.Status = "Monitor: Failed";
                            act.Result = rtn.Resp.Result;
                            Resp = rtn.Resp;
                            statusCallback();
                            return false;
                        }
                    }
                    else
                    {
                        Debug.Print(rtn.Resp.Result);
                        if (rtn.Resp.Result != p.MonVal)
                        {
                            exitReason = _exitReason.MON;
                            break;
                        }
                    }
                }
                string s;
                if (isTimer && !monitor)
                    s = "Remaining: " + ((p.Timer - diff) / 1000).ToString("0.0") + " s";
                else if (monitor)
                    s = "Running: " + (diff / 1000).ToString("0.0") + " s";
                else
                    s = "Started";

                act.Status = s;
                statusCallback();

                if (userFlag.WaitOne(new TimeSpan(0, 0, 0, 0, 100)))
                {
                    if (AllowStop || (!isTimer && !monitor))
                    {
                        exitReason = _exitReason.STOP;
                        break;
                    }
                }
            }

            Resp = rtn.Resp;

            if (AllowStop)
            {
                if (!ExecRtn(rtn, sess, ecu, p.Services[(int)SerType.STOP], p.Stop))
                {
                    act.Status = "Failed";
                    act.Result = rtn.Resp.Result;
                    //act.Result = "Exception";
                    statusCallback();
                    return false;
                }
            }

            if (!ExecRtn(rtn, sess, ecu, p.Services[(int)SerType.RES], p.Res))
            {
                act.Status = "Get Result: Failed";
                act.Result = rtn.Resp.Result;
                // act.Result = "Exception";
                statusCallback();
                return false;
            }

            switch (exitReason)
            {
                case _exitReason.MON:
                    act.Status = "Completed";
                    break;
                case _exitReason.STOP:
                    act.Status = !isTimer && !monitor ? "Completed" : "Stopped";
                    act.Result = "Aborted by User";  // newly added
                    break;
                case _exitReason.TIMER:
                    act.Status = monitor ? "Timeout[" + p.Timer + "]" : "Completed";
                    break;
                default:
                    act.Status = "Unknown";
                    break;
            }


            var resultCheck = !string.IsNullOrEmpty(p.ResVal);
            var resultMatch = rtn.Resp.Result == p.ResVal;
            act.Result = resultCheck ? (resultMatch ? "Success" : "Unsuccess") : rtn.Resp.Result;    //result value either success or 0
            statusCallback();
            return true;

        }
        bool ExecAuto_EOL(CommSession sess, dynamic p)  //newly added   for EOL 
        {
            var ecu = dr.ActiveECU.GetECU();
            var rtn = new RtnGetVal();
            var time_conv = (Convert.ToUInt32(act.time[0])) * p.conv;
            act.time[0] = time_conv.ToString();
            p.Timer = (Convert.ToUInt32(act.time[0])) * 10;  //to convert into seconds
            if (!IgnoreCommonDiagSession)
            {
                #region DiagSession
                var diagS = ecu.GetCommParam(eCommParamType.ActuatorDiagSession);

                if (diagS != null && !ExecRtn(rtn, sess, ecu, diagS.Service, diagS.RequestParam))
                {
                    act.Status = "Failed";
                    act.Result = rtn.Resp.Result;
                    Resp = rtn.Resp;
                    statusCallback();
                    return false;
                }
                #endregion
            }
            if (!IgnoreCommonSKDLL)
            {
                #region Seed&Key
                var skDllParam = ecu.GetCommParam(eCommParamType.ActuatorSKDll);
                if (skDllParam != null)
                {
                    var SKDll = new SeedKeyLoader();
                    SKDll.LoadDll(skDllParam);
                    if (!SKDll.Execute(dr, out string msg, out ECUResponse resp))
                    {
                        Resp = resp;
                        return false;
                    }
                }
                #endregion
            }

            var t = p.GetType();
            AllowStop = (t != typeof(Actuator_START_TIMER_RES_Param)) && !string.IsNullOrEmpty(p.Services[(int)SerType.STOP]);
            bool monitor = t.ToString().Contains("MON") && !string.IsNullOrEmpty(p.Services[(int)SerType.MON]);
            bool isTimer = t.ToString().Contains("TIMER") && (p.Timer > 0);
            //var v = p.Start + ","+act.time[0];
            if (act.time.Count < 2)
            {
                if (!ExecRtn(rtn, sess, ecu, p.Services[(int)SerType.START], act.time[0]))   //FOR ONE TIMER VALUE
                {
                    act.Status = "Failed";
                    act.Result = rtn.Resp.Result;
                    Resp = rtn.Resp;
                    statusCallback();
                    return false;
                }
            }
            else
            {
                if (!ExecRtn(rtn, sess, ecu, p.Services[(int)SerType.START], p.Start + "," + act.time[0] + "," + p.Start + "," + act.time[1]))   //FOR 2 TIMER VALUE
                {
                    act.Status = "Failed";
                    act.Result = rtn.Resp.Result;
                    Resp = rtn.Resp;
                    statusCallback();
                    return false;
                }
            }

            _exitReason exitReason = _exitReason.EXP;
            DateTime ts = DateTime.Now;

            while (true)
            {
                var diff = (DateTime.Now - ts).TotalMilliseconds;
                // check for timer
                if (isTimer && diff >= p.Timer)
                {
                    exitReason = _exitReason.TIMER;
                    break;
                }

                if (monitor)
                {
                    if (!ExecRtn(rtn, sess, ecu, p.Services[(int)SerType.MON], p.Mon))
                    {
                        act.Status = "Monitor: Failed";
                        act.Result = rtn.Resp.Result;
                        Resp = rtn.Resp;
                        statusCallback();
                        return false;
                    }
                    Debug.Print(rtn.Resp.Result);
                    if (rtn.Resp.Result != p.MonVal)
                    {
                        exitReason = _exitReason.MON;
                        break;
                    }
                }
                string s;
                if (isTimer && !monitor)
                    s = "Remaining: " + ((p.Timer - diff) / 1000).ToString("0.0") + " s";
                else if (monitor)
                    s = "Running: " + (diff / 1000).ToString("0.0") + " s";
                else
                    s = "Started";

                act.Status = s;
                statusCallback();

                if (userFlag.WaitOne(new TimeSpan(0, 0, 0, 0, 100)))
                {
                    if (AllowStop || (!isTimer && !monitor))
                    {
                        exitReason = _exitReason.STOP;
                        break;
                    }
                }
            }

            Resp = rtn.Resp;

            if (AllowStop)
            {
                if (!ExecRtn(rtn, sess, ecu, p.Services[(int)SerType.STOP], p.Stop))
                {
                    act.Status = "Failed";
                    act.Result = rtn.Resp.Result;
                    // act.Result = "Exception";
                    statusCallback();
                    return false;
                }
            }

            if (!ExecRtn(rtn, sess, ecu, p.Services[(int)SerType.RES], p.Res))
            {
                act.Status = "Get Result: Failed";
                act.Result = rtn.Resp.Result;
                // act.Result = "Exception";
                statusCallback();
                return false;
            }

            switch (exitReason)
            {
                case _exitReason.MON:
                    act.Status = "Completed";
                    break;
                case _exitReason.STOP:
                    act.Status = !isTimer && !monitor ? "Completed" : "Stopped";
                    act.Result = "Aborted by User";  // newly added
                    break;
                case _exitReason.TIMER:
                    act.Status = monitor ? "Timeout[" + p.Timer + "]" : "Completed";
                    break;
                default:
                    act.Status = "Unknown";
                    break;
            }


            var resultCheck = !string.IsNullOrEmpty(p.ResVal);
            var resultMatch = rtn.Resp.Result == p.ResVal;
            act.Result = resultCheck ? (resultMatch ? "Success" : "Unsuccess") : rtn.Resp.Result;    //result value either success or 0
            statusCallback();
            return true;
        }
        bool ExecAuto(CommSession sess, dynamic p, dynamic p2)    //function Overload for 2 actuators    /evac
        {
            //exemann();  
            var ecu = dr.ActiveECU.GetECU();
            var rtn = new RtnGetVal();
            Debug.Print(act.time[0]); //debug
            p.Timer = (Convert.ToUInt32(act.time[0])) * 1000;
            p.Timer2 = (Convert.ToUInt32(act.time[1])) * 1000;
            p2.Timer = p.Timer2;   //pumpMotor Timer
            if (p2.Timer > p.Timer)
            {
                act.Status = "Timer error";
                statusCallback();
                return false;
            }

            if (!IgnoreCommonDiagSession)
            {
                #region DiagSession
                var diagS = ecu.GetCommParam(eCommParamType.ActuatorDiagSession);

                if (diagS != null && !ExecRtn(rtn, sess, ecu, diagS.Service, diagS.RequestParam))
                {
                    act.Status = "Failed";
                    act.Result = rtn.Resp.Result;
                    Resp = rtn.Resp;
                    statusCallback();
                    return false;
                }
                #endregion
            }
            if (!IgnoreCommonSKDLL)
            {
                #region Seed&Key
                var skDllParam = ecu.GetCommParam(eCommParamType.ActuatorSKDll);
                if (skDllParam != null)
                {
                    var SKDll = new SeedKeyLoader();
                    SKDll.LoadDll(skDllParam);
                    if (!SKDll.Execute(dr, out string msg, out ECUResponse resp))
                    {
                        Resp = resp;
                        return false;
                    }
                }
                #endregion
            }
            var t = p.GetType();
            AllowStop = (t != typeof(Actuator_START_TIMER_RES_Param)) && !string.IsNullOrEmpty(p.Services[(int)SerType.STOP]);
            bool monitor = t.ToString().Contains("MON") && !string.IsNullOrEmpty(p.Services[(int)SerType.MON]);
            bool isTimer = t.ToString().Contains("TIMER") && (p.Timer > 0);

            if (!ExecRtn(rtn, sess, ecu, p.Services[(int)SerType.START], p.Start + act.time[0] + act.time[1])) //Evac Fill start  
            {
                act.Status = "Failed";
                act.Result = rtn.Resp.Result;
                Resp = rtn.Resp;
                statusCallback();
                return false;
            }
            _exitReason exitReason = _exitReason.EXP;
            DateTime ts = DateTime.Now;
            int flag = 0;
            while (true)
            {
                var diff = (DateTime.Now - ts).TotalMilliseconds;
                if (diff >= p2.Timer && flag == 0)
                {
                    flag++;
                    if (!ExecRtn(rtn, sess, ecu, p2.Services[(int)SerType.START], p2.Start))  //pumpMotor start
                    {
                        act.Status = " pump Motor Turn ON failed";
                        act.Result = rtn.Resp.Result;
                        Resp = rtn.Resp;
                        statusCallback();
                        return false;
                    }
                }
                // check for timer
                if (isTimer && diff >= p.Timer)
                {
                    exitReason = _exitReason.TIMER;
                    break;
                }

                if (monitor)
                {
                    if (!ExecRtn(rtn, sess, ecu, p.Services[(int)SerType.MON], p.Mon))
                    {
                        act.Status = "Monitor: Failed";
                        act.Result = rtn.Resp.Result;
                        Resp = rtn.Resp;
                        statusCallback();
                        return false;
                    }

                    if (rtn.Resp.Result != p.MonVal)
                    {
                        exitReason = _exitReason.MON;
                        break;
                    }
                }
                string s;
                if (isTimer && !monitor)
                    s = "Remaining: " + ((p.Timer - diff) / 1000).ToString("0.0") + " s";
                else if (monitor)
                    s = "Running: " + (diff / 1000).ToString("0.0") + " s";
                else
                    s = "Started";

                act.Status = s;
                statusCallback();

                if (userFlag.WaitOne(new TimeSpan(0, 0, 0, 0, 100)))
                {
                    if (AllowStop || (!isTimer && !monitor))
                    {
                        exitReason = _exitReason.STOP;
                        break;
                    }
                }
            }

            Resp = rtn.Resp;

            if (AllowStop)
            {
                if (!ExecRtn(rtn, sess, ecu, p.Services[(int)SerType.STOP], p.Stop))
                {
                    act.Status = "Failed";
                    act.Result = rtn.Resp.Result;
                    //act.Result = "Exception";
                    statusCallback();
                    return false;
                }
            }

            if (!ExecRtn(rtn, sess, ecu, p.Services[(int)SerType.RES], p.Res))
            {
                act.Status = "Get Result: Failed";
                act.Result = rtn.Resp.Result;
                //act.Result = "Exception";
                statusCallback();
                return false;
            }
            if (!ExecRtn(rtn, sess, ecu, p2.Services[(int)SerType.STOP], p2.Stop))
            {
                act.Status = "Get Result: PumpMotor Failed";
                act.Result = rtn.Resp.Result;
                //act.Result = "Exception";
                statusCallback();
                return false;
            }
            switch (exitReason)
            {
                case _exitReason.MON:
                    act.Status = "Completed";
                    break;
                case _exitReason.STOP:
                    act.Status = !isTimer && !monitor ? "Completed" : "Stopped";
                    break;
                case _exitReason.TIMER:
                    act.Status = monitor ? "Timeout[" + p.Timer + "]" : "Completed";
                    break;
                default:
                    act.Status = "Unknown";
                    break;
            }


            var resultCheck = !string.IsNullOrEmpty(p.ResVal);
            var resultMatch = rtn.Resp.Result == p.ResVal;
            act.Result = resultCheck ? (resultMatch ? "Success" : "Unsuccess") : rtn.Resp.Result;
            statusCallback();
            return true;
        }

        bool ExecMan(CommSession sess, Actuator_START_STOP_SET_Param p)
        {
            var ecu = dr.ActiveECU.GetECU();
            var rtn = new RtnGetVal();
            if (!IgnoreCommonDiagSession)
            {
                #region DiagSession
                var diagS = ecu.GetCommParam(eCommParamType.ActuatorDiagSession);

                if (diagS != null && !ExecRtn(rtn, sess, ecu, diagS.Service, diagS.RequestParam))
                {
                    act.Status = "Failed";
                    act.Result = rtn.Resp.Result;
                    Resp = rtn.Resp;
                    statusCallback();
                    return false;
                }
                #endregion
            }
            if (!IgnoreCommonSKDLL)
            {
                #region Seed&Key
                var skDllParam = ecu.GetCommParam(eCommParamType.ActuatorSKDll);
                if (skDllParam != null)
                {
                    var SKDll = new SeedKeyLoader();
                    SKDll.LoadDll(skDllParam);
                    if (!SKDll.Execute(dr, out string msg, out ECUResponse resp))
                    {
                        Resp = resp;
                        return false;
                    }
                }
                #endregion
            }
            AllowStop = true;
            var s = p.Services[(int)SerType.START];
            if (s != "-" && !ExecRtn(rtn, sess, ecu, s, p.Start))
            {
                act.Status = "Failed";
                act.Result = rtn.Resp.Result;
                Resp = rtn.Resp;
                statusCallback();
                return false;
            }

            act.Status = "Waiting for user input";
            act.Result = "Running";
            statusCallback();
            stopped = false;
            var t = p.Conv.Split(':');
            double res = 1;
            double off = 0;
            if (t.Length > 1)
            {
                double.TryParse(t[0], out res);
                double.TryParse(t[1], out off);
            }
            while (true)
            {
                if (!userFlag.WaitOne(10))
                {
                    statusCallback();
                    continue;
                }

                if (stopped)
                    break;
                Resp = rtn.Resp;
                s = p.Services[(int)SerType.SET];

                if (!double.TryParse(setVal, out var d))
                {
                    act.Status = "SET: Failed";
                    act.Result = "Invalid input";
                    statusCallback();
                    continue;
                }
                var sv = (d * res) + off;
                Debug.Print("SET: " + sv);
                if (s != "-" && !ExecRtn(rtn, sess, ecu, s, p.SET + "," + sv.ToString("0")))
                {
                    act.Status = "SET: Failed";
                    act.Result = "Exception";
                    Resp = rtn.Resp;
                    statusCallback();
                    return false;
                }
                act.Status = "SET: OK";
                statusCallback();
            }

            Resp = rtn.Resp;
            s = p.Services[(int)SerType.STOP];
            if (s != "-" && !ExecRtn(rtn, sess, ecu, s, p.Stop))
            {
                act.Status = "Failed";
                act.Result = "Exception";
                Resp = rtn.Resp;
                statusCallback();
                return false;
            }

            act.Status = "Completed";
            act.Result = "Success";
            statusCallback();
            return true;
        }

        AutoResetEvent userFlag = new AutoResetEvent(false);
        bool stopped;
        public override bool Stop()
        {
            stopped = true;
            userFlag.Set();
            return false;
        }

        public override bool ExecSync(CommSession sess)
        {
            userFlag.Reset();
            var param = act.GetRoutineParam();
            if (param is Actuator_START_STOP_SET_Param)
                return ExecMan(sess, (Actuator_START_STOP_SET_Param)param);
            if (param is Actuator_START_STOP_TIMER_RES_Param_new)
            {
                return ExecAuto_n(sess, param);
            }
            return ExecAuto(sess, param);
        }
        public override bool ExecSync2(CommSession sess)
        {
            userFlag.Reset();
            var param = act.GetRoutineParam();
            var param2 = act2.GetRoutineParam();
            if (param is Actuator_START_STOP_SET_Param)
                return ExecMan(sess, (Actuator_START_STOP_SET_Param)param);
            return ExecAuto(sess, param, param2);
        }
        public override bool ExecSyncEOL(CommSession sess)
        {
            userFlag.Reset();
            var param = act.GetRoutineParam();
            if (param is Actuator_START_STOP_SET_Param)
                return ExecMan(sess, (Actuator_START_STOP_SET_Param)param);
            return ExecAuto_EOL(sess, param);
        }
    }


    public class RtnDID : RtnDynVal
    {
        cCommParam did;
        List<DynVal> dyns;
        public override event StrValchanged Valchanged;
        public RtnDID(cCommParam did, List<DynVal> dyns) : base(null)
        {
            this.did = did;
            this.dyns = dyns;
        }
        Service didRead = null;
        CommSession sess;
        public override void Init(CommSession sess)
        {
            this.sess = sess;
            var ecu = sess.ECU.GetECU();
            var ss = did.Service.Split(',');
            var didInit = Service.Get(ecu, ss[0], did.RoutineParam);
            var fr = new StringBuilder(DiagElement.GetHex(didInit.Req));
            int respIndex = 3;
            foreach (var d in this.dyns)
            {
                fr.Append(" " + d.ReqParam.Replace("$", ""));
                fr.Append(" 01");
                var len = (d.ResByteConfig.iBitLen / 8);
                if (len == 0) len = 1;
                fr.Append(" " + len.ToString("X02"));
                d.ResByteConfig.iBytePos = respIndex;
                respIndex += len;
            }
            didInit.RequestFrame = fr.ToString();
            didInit.ReParse();
            if (ss.Length > 2)
            {
                var didStop = Service.Get(ecu, ss[2], did.RoutineParam);
                sess.ExecService(didStop);
            }
            var resp = sess.ExecService(didInit);
            if (!resp.IsPositive)
            {

            }
            didRead = Service.Get(ecu, ss[1], did.RoutineParam);
        }

        public override bool ExecSync(CommSession sess)
        {
            var Resp = sess.ExecService(didRead);
            foreach (var d in dyns)
            {
                if (d.Apply(Resp.Payload))
                {
                    Valchanged?.Invoke(d.Mnemonic, d.Value);
                    Resp.Result = d.Value;
                }
            }
            return true;
        }
    }

    public class RtnDynVal : IRoutine
    {
        private readonly IEnumerable<DynVal> actList;
        private readonly bool storeFrame = false;
        public RtnDynVal() { }
        public RtnDynVal(List<DynVal> dynList, bool storeFrame = false)
        {
            this.storeFrame = storeFrame;
            this.actList = dynList;
        }
        public RtnDynVal(IEnumerable<DynVal> actList, bool storeFrame = false)
        {
            this.storeFrame = storeFrame;
            this.actList = actList;
        }
        public virtual event StrValchanged Valchanged;
        List<RtnDID> didRtns;
        Dictionary<string, Tuple<Service, List<DynVal>>> curList;
        public override void Init(CommSession sess)
        {
            curList = new Dictionary<string, Tuple<Service, List<DynVal>>>();
            var ecu = sess.ECU.GetECU();
            var didList = new Dictionary<cCommParam, List<DynVal>>();
            foreach (var d in actList)
            {
                var did = ecu.GetCommParam(d.Service);
                if (did != null)
                {
                    if (!didList.ContainsKey(did))
                        didList.Add(did, new List<DynVal>());
                    didList[did].Add(d);
                    continue;
                }
                var k = d.Service + "_" + d.ReqParam;
                var s = Service.Get(ecu, d.Service, d.ReqParam);
                if (!curList.ContainsKey(k))
                    curList.Add(k, new Tuple<Service, List<DynVal>>(s, new List<DynVal>()));
                curList[k].Item2.Add(d);
            }
            didRtns = null;
            if (didList.Count > 0)
            {
                didRtns = new List<RtnDID>();
                foreach (var kv in didList)
                {
                    var dd = new RtnDID(kv.Key, kv.Value);
                    didRtns.Add(dd);
                    dd.Init(sess);
                    dd.Valchanged += Valchanged;
                }
            }
        }

        public override bool ExecSync(CommSession sess)
        {
            if (didRtns != null)
            {
                foreach (var did in didRtns)
                    did.ExecSync(sess);
            }

            if (curList == null) // take from routine parameter
            {
                curList = new Dictionary<string, Tuple<Service, List<DynVal>>>();
                var ecu = sess.ECU.GetECU();
                var d = ecu.GetDynValPar(Param.Param);
                if (d == null)
                    throw new InvalidDataEntryException("DynVal: " + Param.Param + " in Ident not Available");
                var k = Param.Service.ServiceName;
                var s = Param.Service;
                curList.Add(k, new Tuple<Service, List<DynVal>>(s, new List<DynVal>()));
                curList[k].Item2.Add(d);
            }
            foreach (var kv in curList)
            {
                Resp = sess.ExecService(kv.Value.Item1);
                foreach (var d in kv.Value.Item2)
                {
                    if (d.Apply(Resp.Payload, storeFrame))
                    {
                        Valchanged?.Invoke(d.Mnemonic, d.Value);
                        Resp.Result = d.Value;
                    }
                    else
                    {
                        Valchanged?.Invoke(d.Mnemonic, Resp.Result);
                    }
                }
            }
            return true;
        }
    }

    public class RtnReadRaw : RtnGenSendRecv
    {
        public override bool ExecSync(CommSession sess)
        {
            var r = base.ExecSync(sess);
            if (!r) return false;
            switch (Param.Param)
            {
                case "Type1":
                default:
                    var bc = Param.Service.ResByteConfig;
                    if (Resp.Payload.Length < (bc.ByteLen - bc.iBytePos))
                        return false;
                    break;
            }
            return r;
        }
    }
    public class RtnReadASCII : RtnReadRaw
    {
        public override bool ExecSync(CommSession sess)
        {
            if (!base.ExecSync(sess)) return false;
            var bc = Param.RespByteConfig;
            if (Resp.Payload.Length < bc.ByteLen + bc.iBytePos) return false;
            if (Resp.Payload[bc.iBytePos] == 0)
            {
                Resp.Result = "";
                return true;
            }
            var len = 0;
            for (var i = 0; i < bc.ByteLen; i++, len++)
                if (Resp.Payload[i + bc.iBytePos] == 0)
                    break;
            Resp.Result = len == 0 ? "" : Encoding.ASCII.GetString(Resp.Payload, bc.iBytePos, len);
            return true;
        }
    }

    public class RtnReadHEX : RtnReadRaw
    {
        public override bool ExecSync(CommSession sess)
        {
            if (!base.ExecSync(sess)) return false;
            var bc = Param.RespByteConfig;
            if (Resp.Payload.Length < bc.ByteLen + bc.iBytePos) return false;
            if (Resp.Payload[bc.iBytePos] == 0)
            {
                Resp.Result = "";
                return true;
            }
            var len = bc.ByteLen;
            string delimiter = " ";
            if (Param.Param.Contains(","))
                delimiter = Param.Param.Split(',')[1];
            Resp.Result = len == 0 ? "" : GetHexString(Resp.Payload, len, bc.iBytePos, delimiter);
            return true;
        }
    }
    /// <summary>
    /// Parse Date from ECU
    /// h-hex, d-bcd
    /// hY hd hm
    /// </summary>
    public class RtnReadDate : RtnReadRaw
    {
        class DateInp
        {
            public static int BCD(int x)
            {
                int r = (x >> 8) * 100;
                r += x & 0xf;
                return r;
            }
            public static DateTime Parse(string fmt, byte[] b, int idx)
            {
                var fmts = fmt.Split(' ');
                int yh = 20;
                int yl = 0, dd = 0, mm = 0;
                for (int i = 0; i < fmts.Length; i++)
                {
                    switch (fmts[i])
                    {
                        case "dYH": yh = BCD(b[idx++]); break;
                        case "hYH": yh = b[idx++]; break;
                        case "dYL": yl = BCD(b[idx++]); break;
                        case "hYL": yl = b[idx++]; break;
                        case "dM": mm = BCD(b[idx++]); break;
                        case "hM": mm = b[idx++]; break;
                        case "dD": dd = BCD(b[idx++]); break;
                        case "hD": dd = b[idx++]; break;
                        default:
                            throw new InvalidDataEntryException("E26: " + "Wrong format in RtnReadDate");
                    }
                }
                int yy = yh * 100 + yl;
                return new DateTime(yy, mm, dd);
            }
        }
        public override bool ExecSync(CommSession sess)
        {
            if (!base.ExecSync(sess)) return false;
            var bc = Param.RespByteConfig;
            try
            {
                var parts = Param.Param.Split(',', ';');
                if (parts.Length != 2)
                    throw new InvalidDataEntryException("E27: " + "Wrong argument in RtnReadDate");
                var d = DateInp.Parse(parts[0], Resp.Payload, bc.iBytePos);
                Resp.Result = d.ToString(parts[1]);
            }
            catch (ArgumentOutOfRangeException)
            {
                Resp.Result = "----";
            }
            catch (ThreadAbortException) { throw; }
            catch (InvalidDataEntryException) { throw; }
            catch (Exception ex) { DBG.LogEx(this, ex); }
            return true;
        }
    }

    public static class RoutineFactory
    {
        public static IRoutine Get(string r)
        {
            switch (r)
            {
                case "GenSendRecv":
                    return new RtnGenSendRecv();
                case "ReadASCII":
                    return new RtnReadASCII();
                case "ReadDate":
                    return new RtnReadDate();
                case "HandShake":
                    return new RtnHandShake();
                case "DynVal":
                    return new RtnDynVal();
                case "RtnReadHEX":
                    return new RtnReadHEX();
            }
            return new RtnEmpty();
        }

        public static IRoutine Get(ECU ecu, cCommParam p)
        {
            var r = Get(p.Routine);
            r.Param = new RoutineParam
            {
                Param = p.RoutineParam,
                Service = Service.Get(ecu.GetECU(), p.Service, p.RequestParam),
                FF = IFrameFormatter.Get(ecu.FrameFormatter, ecu.ECUId, ecu.TesterId)
            };
            return r;
        }

        public static IRoutine Get(ECU ecu, cIdent p)
        {
            var r = Get(p.Routine);
            r.Param = new RoutineParam
            {
                Param = p.RoutineParam,
                RespByteConfig = new ByteConfig(p.RespByteConfig),
                Service = Service.Get(ecu.GetECU(), p.ServiceName, p.RequestParam.ToString()),
                FF = IFrameFormatter.Get(ecu.FrameFormatter, ecu.ECUId, ecu.TesterId)
            };
            return r;
        }
    }

    public class RtnGenSendRecv : IRoutine
    {
        public override bool ExecSync(CommSession sess)
        {
            int retry = Retry + 1;
            while (retry-- > 0)
            {
                Resp = sess.Hw.GetECUResponse(new ECURequest(Param.FF, Param.Service.Req));
                if (Resp == null)
                    return false;
                if (Resp.IsPositive)
                    return true;
                Resp.Result = NegResp.Translate(Resp);
                if (Resp.ErrType == ECUResponse.ErrorType.NegativeResponse)
                    return false;
                Thread.Sleep(RetryDelay_ms);
            }
            return false;
        }
    }

    public class RtnGetVal : IRoutine
    {
        public static UInt32 Parse(byte[] b, int idx, int len, bool isLit)
        {
            if (len <= 8)
                return b[idx];
            UInt32 ret = 0;
            if (!isLit)
            {
                for (int i = 0; i < len / 8; i++)
                {
                    ret <<= 8;
                    ret += b[idx + i];
                }
                return ret;
            }

            for (int i = (len / 8) - 1; i >= 0; i--)
            {
                ret <<= 8;
                ret += b[idx + i];
            }
            return ret;
        }
        public override bool ExecSync(CommSession sess)
        {
            int retry = Retry + 1;
            while (retry-- > 0)
            {
                Resp = sess.Hw.GetECUResponse(new ECURequest(Param.FF, Param.Service.Req));
                if (Resp.IsPositive)
                {
                    var stPos = Param.Service.ResByteConfig.iBytePos;
                    var bitLen = Param.Service.ResByteConfig.iBitLen;
                    if (Resp.Payload.Length >= stPos + (bitLen / 8))
                        Resp.Result = Parse(Resp.Payload, stPos, bitLen, sess.ECU.IsLit).ToString();
                    else
                        Resp.Result = "??";
                    return true;
                }

                Resp.Result = NegResp.Translate(Resp);
                if (Resp.ErrType == ECUResponse.ErrorType.NegativeResponse)
                    return false;

                Thread.Sleep(RetryDelay_ms);
            }
            Resp.Result = NegResp.Translate(Resp);
            return false;
        }
    }
}