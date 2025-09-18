using hwl;
using Iva.Diagroot;
using IvaDiag.Activity;
using IvaDiag.DataModel;
using System;
using System.Text;

namespace IvaDiag.UIFlow
{
    public abstract class IViewC3i : IUIView
    {
        public abstract View Content { get; }
        public bool IsLocked { get; private set; }
        public View SubList { get { return new View { ViewType = ViewType.Default }; } }
        public View MainList { get { return new View { ViewType = ViewType.Default }; } }

        public event UIEventHandler UIEvent = delegate { throw new NotImplementedException(); };
        public abstract void UpdateFields(string[] data, string err);

        public void HandleActivity(UIEvent ev, object data)
        {
            switch (ev)
            {
                case UIFlow.UIEvent.Act1: //Read
                    Reload();
                    break;
                case UIFlow.UIEvent.Act2: //write
                    var t = (Tuple<int, string[]>)data;
                    Write(t.Item1, t.Item2);
                    break;
            }
        }
        Diagroot dr;
        int InjCount;
        SplFnC3i_Param param;
        cCommParam skDllParam;
        string RtnType;

        public void Init(Diagroot dr, object view)
        {
            this.dr = dr;
            var ecu = dr.ActiveECU.GetECU();
            var fn = ecu.GetSplFunc(view.ToString());
            RtnType = fn.RoutineParam;
            param = new SplFnC3i_Param(fn.ViewParam);
            SKDll = new SeedKeyLoader();
            skDllParam = ecu.GetCommParam(param.SKDll);
            if (skDllParam != null)
                SKDll.LoadDll(skDllParam);
            InjCount = param.InjCount;
            InitUI(InjCount, param.iCodeLen, dr.GetImagePath(param.Image));
            Reload();
        }

        public abstract void InitUI(int count, int codeLen, string imagePath);

        SeedKeyLoader SKDll;
        string[] cachedStr;
        byte[] cachedBytes;
        int cachedOffset;
        public void Reload()
        {
            IsLocked = true;
            var sess = ECUSession.GetSession(dr.ActiveECU);
            var ecu = dr.ActiveECU.GetECU();

            #region StartDiag
            var parts = param.DiagSession.Split(':');
            if (parts.Length != 2)
                throw new InvalidDataEntryException("E28: " + "C3i-Diag Service");

            var srvcDiag = new RtnGenSendRecv
            {
                Param = new RoutineParam
                {
                    FF = sess.ECU.FF,
                    Service = Service.Get(ecu, parts[0], parts[1]),
                }
            };

            if (!srvcDiag.ExecSync(sess))
            {
                UpdateFields(null, "StartDiag Err: " + srvcDiag.Resp.Result);
                IsLocked = false;
                return;
            }

            #endregion

            #region Seed&Key
            if (skDllParam != null && !SKDll.Execute(dr, out string msg, out ECUResponse resp))
            {
                UpdateFields(null, msg);
                IsLocked = false;
                return;
            }
            #endregion

            #region ReadC3i
            var data = new string[InjCount];
            parts = param.Read.Split(':');
            //if (parts.Length != 2)
            //    throw new InvalidDataEntryException("E31: " + "C3i-Read Service");

            var req = parts.Length > 1 ? (UInt32)DiagElement.ParseInt(parts[1]) : 0;

            var srvcC3 = new RtnGenSendRecv
            {
                Param = new RoutineParam
                {
                    FF = sess.ECU.FF,
                }
            };
            switch (RtnType)
            {
                case "Type1": //Delphi Type
                    cachedStr = new string[InjCount];
                    for (int i = 0; i < InjCount; i++)
                    {
                        srvcC3.Param.Service = Service.Get(ecu, parts[0], (req + i).ToString());
                        if (!srvcC3.ExecSync(sess))
                        {
                            UpdateFields(null, "C3iRead Err: " + srvcC3.Resp.Result);
                            IsLocked = false;
                            return;
                        }
                        var v = GetInjString(srvcC3.Resp.Payload, 3);
                        data[i] = v;
                        cachedStr[i] = v;
                    }
                    break;
                case "Type2": //Bosch Type
                    if (param.iCodeLen != 7)
                    {
                        UpdateFields(null, "C3iRead Implemenation Codelen(" + param.iCodeLen + ") is not 7");
                        IsLocked = false;
                        return;
                    }
                    srvcC3.Param.Service = Service.Get(ecu, parts[0], req.ToString());
                    if (!srvcC3.ExecSync(sess))
                    {
                        UpdateFields(null, "C3iRead Err: " + srvcC3.Resp.Result);
                        IsLocked = false;
                        return;
                    }
                    cachedStr = new string[InjCount];
                    for (int i = 0; i < InjCount; i++)
                    {
                        var v = GetInjString2(srvcC3.Resp.Payload, 3 + (i * param.FrameLen));
                        data[i] = v;
                        cachedStr[i] = v;
                    }
                    break;
                case "Type3": //Delphi Type single request
                    srvcC3.Param.Service = Service.Get(ecu, parts[0], req.ToString());
                    if (!srvcC3.ExecSync(sess))
                    {
                        UpdateFields(null, "C3iRead Err: " + srvcC3.Resp.Result);
                        IsLocked = false;
                        return;
                    }
                    cachedStr = new string[InjCount];
                    cachedBytes = srvcC3.Resp.Payload;
                    cachedOffset = srvcC3.Param.Service.ResByteConfig.iBytePos;
                    for (int i = 0; i < InjCount; i++)
                    {
                        var v = GetInjString(cachedBytes,
                             cachedOffset + (i * param.FrameLen));
                        data[i] = v;
                        cachedStr[i] = v;
                    }
                    break;
                default:
                    UpdateFields(null, "C3iRead Invalid Type: " + RtnType);
                    IsLocked = false;
                    return;
            }
            #endregion

            UpdateFields(data, "Success");
            IsLocked = false;
        }

        public void Write(int selInj, string[] data)
        {
            IsLocked = true;
            var sess = ECUSession.GetSession(dr.ActiveECU);
            var ecu = dr.ActiveECU.GetECU();

            #region StartDiag
            var parts = param.DiagSession.Split(':');
            //if (parts.Length != 2)
            //	throw new InvalidDataEntryException("E32: " + "C3i-Diag Service");

            var srvcDiag = new RtnGenSendRecv
            {
                Param = new RoutineParam
                {
                    FF = sess.ECU.FF,
                    Service = Service.Get(ecu, parts[0], parts.Length > 1 ? parts[1] : ""),
                }
            };

            if (!srvcDiag.ExecSync(sess))
            {
                UpdateFields(null, "StartDiag Err: " + srvcDiag.Resp.Result);
                IsLocked = false;
                return;
            }

            #endregion

            #region Seed&Key
            if (skDllParam != null && !SKDll.Execute(dr, out string msg, out ECUResponse resp))
            {
                UpdateFields(null, msg);
                IsLocked = false;
                return;
            }
            #endregion

            #region WriteC3i
            parts = param.Write.Split(':');
            var srvcC3 = new RtnGenSendRecv
            {
                Param = new RoutineParam
                {
                    FF = sess.ECU.FF,
                }
            };
            switch (RtnType)
            {
                case "Type1": //Delphi Type
                    for (int i = 0; i < InjCount; i++)
                    {
                        if ((selInj > 0) && ((i + 1) != selInj))
                            continue;
                        srvcC3.Param.Service = Service.Get(ecu, parts[0], "");
                        srvcC3.Param.Service.Req[2] = (byte)i;
                        FillInjBytes(data[i], srvcC3.Param.Service.Req, 3);
                        if (!srvcC3.ExecSync(sess))
                        {
                            UpdateFields(data, "Write[" + (i + 1) + "] Err:" + srvcC3.Resp.Result);
                            IsLocked = false;
                            return;
                        }
                    }
                    break;
                case "Type3": //Delphi Type BS4
                    srvcC3.Param.Service = Service.Get(ecu, parts[0], "");

                    for (var i = srvcC3.Param.Service.ReqByteConfig.iBytePos; i <= cachedOffset; i++)
                        srvcC3.Param.Service.Req[i] = cachedBytes[i];

                    for (int i = 0; i < InjCount; i++)
                    {
                        if ((selInj > 0) && ((i + 1) != selInj))
                        {
                            FillInjBytes(cachedStr[i], srvcC3.Param.Service.Req,
                                cachedOffset + (i * param.FrameLen));
                            continue;
                        }
                        FillInjBytes(data[i], srvcC3.Param.Service.Req,
                            cachedOffset + (i * param.FrameLen));
                    }
                    if (!srvcC3.ExecSync(sess))
                    {
                        UpdateFields(data, "Write Err:" + srvcC3.Resp.Result);
                        IsLocked = false;
                        return;
                    }
                    break;

                case "Type2": //Bosch Type
                    if (param.iCodeLen != 7)
                    {
                        UpdateFields(null, "C3iRead Implemenation Codelen(" + param.iCodeLen + ") is not 7");
                        IsLocked = false;
                        return;
                    }
                    srvcC3.Param.Service = Service.Get(ecu, parts[0], parts[1]);
                    for (int i = 0; i < InjCount; i++)
                    {
                        if ((selInj > 0) && ((i + 1) != selInj))
                        {
                            FillInjBytes2(cachedStr[i], srvcC3.Param.Service.Req,
                                3 + (i * param.FrameLen));
                            continue;
                        }
                        FillInjBytes2(data[i], srvcC3.Param.Service.Req,
                            3 + (i * param.FrameLen));
                    }
                    if (!srvcC3.ExecSync(sess))
                    {
                        UpdateFields(data, "Write Err:" + srvcC3.Resp.Result);
                        IsLocked = false;
                        return;
                    }
                    break;
            }
            #endregion

            UpdateFields(data, "Success");
            IsLocked = false;
        }
        public void Stop()
        {
        }
        const string Map1 = "0123456789ABCDEFGHJKLMNPRSTUWXYZ";
        public string GetInjString(byte[] b, int idx)
        {
            var res = "";
            if (b.Length < (idx + param.iCodeLen))
                return "-check the service-";
            for (int i = 0; i < param.iCodeLen; i++)
            {
                var v = b[idx + i] & 0x1F;
                res += Map1[v];
            }
            return res;
        }
        public void FillInjBytes(string inj, byte[] b, int idx)
        {
            for (int i = 0; i < param.iCodeLen; i++)
            {
                var c = inj[i];
                var v = Map1.IndexOf(c);
                if (v < 0)
                    throw new InvalidDataEntryException("Invalid Char: " + c);
                b[idx + i] = (byte)v;
            }
        }

        const string Map2 = "ABCDEFGHIKLMNOPRSTUVWXYZ12345678";
        class AlgStep
        {
            public int BytPos; public int Shift; public bool Take;
        }
        public static string GetInjString2(byte[] b, int idx)
        {
            AlgStep[] alg =
                new AlgStep[] {
                new AlgStep{BytPos=0, Shift= 3, Take=true },//1
				new AlgStep{BytPos=0, Shift=-2, Take=false},
                new AlgStep{BytPos=1, Shift= 6, Take=true },//2
				new AlgStep{BytPos=1, Shift= 1, Take=true },//3
				new AlgStep{BytPos=1, Shift=-4, Take=false},
                new AlgStep{BytPos=2, Shift= 4, Take=true },//4
				new AlgStep{BytPos=2, Shift=-1, Take=false},
                new AlgStep{BytPos=3, Shift= 7, Take=true },//5
				new AlgStep{BytPos=3, Shift= 2, Take=true },//6
				new AlgStep{BytPos=4, Shift= 3, Take=true },//7
                };
            var res = new StringBuilder();
            if (b.Length < (idx + 5))
                return "-check the service-";
            int store = 0;
            foreach (var a in alg)
            {
                var v = b[idx + a.BytPos];
                var v1 = a.Shift >= 0 ? v >> a.Shift : v << -a.Shift;
                if (a.Take)
                {
                    res.Append(Map2[(store + v1) & 0x1F]);//00011111
                    store = 0;
                    continue;
                }
                store = v1;
            }
            return res.ToString();
        }

        public static void FillInjBytes2(string inj, byte[] b, int idx)
        {
            int bitIdx = 8;
            int bytIdx = idx;
            b[bytIdx] = 0;
            for (int i = 0; i < 6; i++)
            {
                bitIdx -= 5;
                var v = Map2.IndexOf(inj[i]);
                //Debug.Print("v[{0}]: {1:X02}", i, v);
                //Debug.Print("Bit: {0}, Byt: {1}", bitIdx, bytIdx);
                if (bitIdx < 0)
                {
                    b[bytIdx++] |= (byte)(v >> -bitIdx);
                    //Debug.Print("B[{1}]: {0:X02}", b[bytIdx-1], bytIdx - 1);
                    bitIdx += 8;
                    b[bytIdx] = (byte)(v << bitIdx);
                    //Debug.Print("Bit: {0}, Byt: {1}", bitIdx, bytIdx);
                    continue;
                }
                b[bytIdx] |= (byte)(v << bitIdx);
                //Debug.Print("Bit: {0}, Byt: {1}", bitIdx, bytIdx);
                //Debug.Print("B[{1}]: {0:X02}", b[bytIdx], bytIdx);
            }
            var v2 = Map2.IndexOf(inj[6]);
            b[4] = (byte)(v2 << 3);
        }
    }
}
