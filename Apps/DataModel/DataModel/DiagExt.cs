using hwl;
using Iva.Diagroot;
using IvaDiag.ModelClass;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;


namespace IvaDiag.DataModel
{
    public enum eCommParamType
    {
        StartComm,
        HandShake,
        DiagSession,
        ReadInfoDiagSession,
        ActuatorDiagSession,
        ActuatorSKDll,
        SKDll1,
        DTCHistory
    }

    public class Diagroot : cDiagroot
    {
        public IHwLayer ActHw;
        public Vehicle ActiveVeh;
        public string ActiveOEM;
        public ECU ActiveECU;
        public void SelectECU(string ecu)
        {
            ActiveECU = ActiveVeh.GetECU(ecu);
        }

        public string[] GetOEMList()
        {
            var r = new List<string>();
            if (OEMList != null)
                foreach (var o in OEMList)
                    r.Add(o.DisplayText);
            return r.ToArray();
        }
        bool IsFlashingEnabled(string ecu)
        {
            foreach (var f in fl.Files)
                if (f.Ecu == ecu)
                    return true;
            return false;
        }
        FlashList fl;
        public string[] GetUniqueVehList(string oem)
        {
            fl = FlashList.GetInst(AppData.GetDiagRootFile() + "/../flashList.cfg");
            foreach (var o in OEMList)
            {
                if (o.DisplayText != oem) continue;
                var r = new HashSet<string>();// o.VehicleList.Length);
                foreach (var v in o.VehicleList)
                {
                    r.Add(v.ModelName + (IsFlashingEnabled(v.ModelName) ? ",f" : ""));
                }
                return r.ToArray();
            }
            return null;
        }

        private Vehicle[] GetVehicles()
        {
            return GetVehicles(ActiveOEM);
        }
        Dictionary<string, List<Vehicle>> _cacheVehOEM = null;
        private Vehicle[] GetVehicles(string oem)
        {
            if (_cacheVehOEM == null)
            {
                _cacheVehOEM = new Dictionary<string, List<Vehicle>>();
                var r = new List<Vehicle>();
                foreach (var o in OEMList)
                {
                    foreach (var v in o.VehicleList)
                    {
                        var rr = new Vehicle();
                        rr.MemberCopy(v);
                        r.Add(rr);
                    }
                    _cacheVehOEM.Add(o.DisplayText, r);
                }
            }
            if (_cacheVehOEM.ContainsKey(oem))
                return _cacheVehOEM[oem].ToArray();
            return null;
        }

        public void SelectVehicle(string veh, string year)
        {
            foreach (var v in GetVehicles())
            {
                if ((v.ModelName == veh))
                {
                    ActiveVeh = v;
                    return;
                }
            }
            ActiveVeh = null;
        }

        public string[] GetVehList()
        {
            return GetUniqueVehList(ActiveOEM);
        }


        public string[] GetModels(string veh)
        {
            var ret = new List<string>();
            foreach (var v in GetVehicles())
            {
                if (veh == v.ModelName)
                    ret.Add(v.ModelName);
            }
            return ret.ToArray();
        }

        public string[] GetModel(string veh)
        {
            var ret = new List<string>();
            foreach (var v in GetVehicles())
            {
                if (veh == v.ModelName)
                    ret.Add(v.ModelName);
            }
            return ret.ToArray();
        }

        public string[] GetImage(string veh)
        {
            var ret = new List<string>();
            foreach (var v in GetVehicles())
            {
                if (veh == v.ModelName)
                    ret.Add(Path.GetFullPath(AppData.GetVehImageFile(v.ImageFile)));
            }
            return ret.ToArray();
        }

        public string[] GetEcuImage(string ecu)
        {
            var ret = new List<string>();
            if (string.IsNullOrWhiteSpace(ecu)) return null;
            ret.Add(Path.GetFullPath(AppData.GetECUImageFile(ecu)));
            return ret.ToArray();
        }



        public string[] GetEcuList(string veh)
        {
            var ret = new List<string>();
            foreach (var v in GetVehicles())
            {
                if (veh == v.ModelName)
                    ret.Add(v.ECUList[0].ToString());
            }
            return ret.ToArray();
        }



        public string GetImagePath(string image)
        {
            if (string.IsNullOrWhiteSpace(image)) return null;
            return Path.GetFullPath(AppData.GetECUImageFile(image));
        }
    }
    public class FlashHex : DiagElement
    {
        public string Ecu { get; set; }
        public string Cfg { get; set; }
        public string Path { get; set; }
        public string[] Files { get; set; }
        public string[] Hash { get; set; }
    }

    public class FlashList : DiagElement
    {
        public FlashList() { }
        static FlashList inst = null;
        public static string FlashBasePath;
        public static FlashList GetInst(string f)
        {
            if (inst == null)
            {
                FlashBasePath = Path.GetDirectoryName(f) + "/FlashData/";
                inst = new FlashList(f);
            }
            return inst;
        }
        public FlashList(string f)
        {
            if (!File.Exists(f))
            {
                var v = @"{Files:[
				{'Ecu':'BS6-P15-Bosch','Cfg':'ecu.cfg', 'Path': 'MD1CS018_AL_P15', 'Files':['307TB2350.hex', '307TB2350_2.hex']}
				]}";
                ParseJson(null, v);
                return;
            }
            ParseJson(f, null);
        }
        public FlashHex[] Files { get; set; }
        public string[] GetFileNames(string ecu)
        {
            foreach (var v in Files)
            {
                if (v.Ecu == ecu)
                    return v.Files;
            }
            return null;
        }

        public string GetCfgFile(string ecu, string f)
        {
            foreach (var v in Files)
            {
                if (v.Ecu == ecu)
                    return v.Cfg;
            }
            return null;
        }

        public string GetHexFile(string ecu, string f)
        {
            foreach (var v in Files)
            {
                if (v.Ecu == ecu)
                    return FlashBasePath + v.Path + "/" + f;
            }
            return null;
        }
    }
    public class Vehicle : cVehicle
    {
        public string Mileage;
        public string RegNo;

        public ECU GetECU(string e)
        {
            var r = new cECU();
            var json = AppData.GetECUJsonFile(e);
            if (r.ParseJson(json, null))
            {
                var ecu = new ECU();
                ecu.MemberCopy(r);
                return ecu;
            }
            return null;
        }

        public string GetImageFile()
        {
            return AppData.GetVehImageFile(ImageFile);
        }

        public IEnumerable<MenuItems> GetMenuList()
        {
            throw new NotImplementedException();
        }
    }

    public class ECU : cECU
    {
        public ECU() { IsLit = base.Endian == "Lit"; }
        public CommData Comm;
        ECUVariant _variant;
        public readonly bool IsLit;

        public ECUVariant GetECU()
        {
            if (_variant == null)
            {
                _variant = new ECUVariant();
                _variant.MemberCopy(base.VariantList[0]);
                _variant.IsLit = base.Endian == "Lit";
                try
                {
                    _variant.InitCache();
                }
                catch (InvalidDataEntryException) { throw; }
                catch (Exception ex)
                {
                    DBG.LogEx(this, ex);
                    throw new InvalidDataEntryException("E4: " + "Data loading error: " + ex.Message);
                }
                Comm = new CommData(this);
            }
            return _variant;
        }
        IFrameFormatter _ff;
        public IFrameFormatter FF
        {
            get
            {
                if (_ff == null)
                    _ff = IFrameFormatter.Get(FrameFormatter, ECUId, TesterId);
                return _ff;
            }
        }

    }

    public enum EGroupType
    {
        DynVal,
        Actuator,
        Adjustment,
        SplFunc,
        RepDynVal,
        RecDynVal
    }
    public class SplFnDPF_Case : DiagElement
    {
        public string CaseName { get; set; }
        public int CaseNo { get; set; }
        public string[] Dyns { get; set; }
    }

    public class SplFnDPF_Param : DiagElement
    {
        public string DiagSession { get; set; }
        public string SKDll { get; set; }
        public SplFnDPF_Case[] Cases { get; set; }
        public string[] Dyns { get; set; }
        public string WriteSrvc { get; set; }
        public int CodeLen { get; set; }

        public SplFnDPF_Param(string s)
        {
            if (s != "")
            {
                ParseJson("", s.Replace("'", "\""));
                return;
            }
            DiagSession = "";
            Cases = new SplFnDPF_Case[]
            {
                new SplFnDPF_Case{CaseName="Readout of values from the ECU",         CaseNo=7 },
                new SplFnDPF_Case{CaseName="ECU replacement without value transfer", CaseNo=1 },
                new SplFnDPF_Case{CaseName="ECU replacement with value transfer",    CaseNo=2 },
                new SplFnDPF_Case{CaseName="Particulate filter replacement",         CaseNo=3 },
                new SplFnDPF_Case{CaseName="Oxidation catalyst replacement",         CaseNo=17},
                new SplFnDPF_Case{CaseName="Reset values for monitoring efficiency", CaseNo=15},
            };
            Dyns = new[]
            {
                "DPFPFltLd_facPOpOilAshSum_mp",
                "DPFPFltRgn_lSum_mp",
                "DPFPFltRgn_tiTmrLstRgn_mp",
                "DPFPFltRgn_tiOp_mp",
                "DPFPFltLd_tiOpPFltEEP_mp",
                "DPFPFltLd_mOilAshEGSum",
                "DPFPFltRgn_qFlTot_mp",
                "DPFPFltLd_mSotSimNoCont",
                "DPFPFltLd_mSotSimCont",
                "DPFPFltRgn_qFl_mp",
                "DPFPFltRgn_ctRgnSuc",
                "DPFPFltRgn_ctRgnDem_mp",
                "DPFPFltRgn_stRgnNoCmpln",
                "DPFPFltRgn_stPrvRgnEEP_mp",
                "DPFPFltRgn_ctRgnSucPart",
                "DPFPFltLd_facCatCritDrvCyclEEP",
                "DPFPFltRgn_rTimeRgn",
                "DPFPFltRgn_tiTmrLckRgn",
                "DPFPFltRgn_lLckRgn",
                "DPFPFlt_mSotSimRgnEndEEP_mp",
                "DPFPFltRgn_tiWaitSum_mp",
                "DPFPFltLd_facFstLd",
                "DPFPFlt_cntrRgnDmdDrvr",
                "DPFPFlt_cntrRgnDmdDrvrOilChg",
                "DPFPFltRgn_numSot_mp Value",
                "DPFPFltRgn_lSumRefDeepRgn",
                "DPFPFltRgn_qFlRefDeepRgn",
                "DPFPFltRgn_tiOpRefDeepRgn",
            };
        }
    }
    public class SplFnC3i_Param : DiagElement
    {
        public string Image { get; set; }
        public int InjCount { get; set; }
        public string SKDll { get; set; }
        public string DiagSession { get; set; }
        public string Read { get; set; }
        public string Write { get; set; }
        public string CodeLen { get; set; }
        public int FrameLen { get; set; } = 8;
        public readonly int iCodeLen;
        public SplFnC3i_Param(string s)
        {
            ParseJson("", s.Replace("'", "\""));
            ThrowOnNull(this);
            iCodeLen = int.Parse(CodeLen);
        }
    }
    public class SplFnEvacFill_Param : DiagElement
    {
        public string Actuator { get; set; }
        public string PreCond { get; set; }
        public string DynVals { get; set; }
        public string Ident { get; set; }
        public string Result { get; set; }
        public string Delay { get; set; }
        public string SKDll { get; set; }
        public string Parameter { get; set; }
        public SplFnEvacFill_Param(string s)
        {
            ParseJson("", s.Replace("'", "\""));
        }
    }
    public class SplFnSPCS_Param : DiagElement
    {
        public string Actuator { get; set; }
        public string PreCond { get; set; }
        public int InjCount { get; set; }
        public int ArrCount { get; set; }
        public string MDP { get; set; }
        public string Delay { get; set; }
        public string SKDll { get; set; }
        public SplFnSPCS_Param(string s)
        {
            ParseJson("", s.Replace("'", "\""));
        }
    }

    public class SplFnGenRtn_Param : DiagElement
    {
        public string Image { get; set; }
        public string Text { get; set; }
        public string Actuator { get; set; }
        public string PreCond { get; set; }
        public string DynVals { get; set; }
        public string Result { get; set; }
        public string Delay { get; set; }
        public string SKDll { get; set; }
        public string DiagSession { get; set; }
        public SplFnGenRtn_Param(string s)
        {
            ParseJson("", s.Replace("'", "\""));
        }
    }

    public abstract class IRoutineParam : DiagElement
    {
        public readonly string[] Services = new string[4];
        public string Start { get; protected set; }
        public string Res { get; private set; }
        public string ResVal { get; protected set; }
        public string UIParam;
        public static double ApplyConv(string conv, string v)
        {
            var t = conv.Split(':');
            var r = double.Parse(t[0]);
            var f = double.Parse(t[1]);
            return (double.Parse(v) * r) + f;
        }

        public static double ApplyEnum(DynVal d, string v)
        {
            var t = d.Ecu.GetEnumNumber(d.Enum, v);
            return t;
        }

        protected void ParseRes(string[] parts, int idx)
        {
            if (parts.Length > 1 + idx)
                ResVal = parts[1 + idx];
            Res = parts[0 + idx];
        }

        public static string ApplySplConv(string splType, string v)
        {
            switch (splType)
            {
                case "#VIN":
                    var b = Encoding.ASCII.GetBytes(v);
                    return GetHex(b);
            }
            return "0";
        }
    }

    public enum SerType
    {
        START = 0, STOP = 1, RES = 2, MON = 3, ON = 2, OFF = 3, SET = 2
    }
    /// <summary>
    /// Parameter formats [Service,StartParam,StopParam,ResultParam,Timer], 
    /// [Start:Param,Stop:Param,Result:Param,Timer]
    /// </summary>
    public class Actuator_START_STOP_TIMER_RES_Param : IRoutineParam
    {
        public readonly string Stop;
        public readonly UInt32 Timer;

        public Actuator_START_STOP_TIMER_RES_Param(string param)
        {
            var parts = param.Split(',');
            var r = SplitTrim(parts[0]);
            if (r.Length == 1)
            { //simple setting
                if (parts.Length != 5)
                    throw new InvalidDataEntryException("E5: " + "Invalid No of Params:Actuator_START_STOP_TIMER_RES_Param");
                //for (var i = 1; i < 3; i++)
                //{
                //    if (parts[i].Contains(":"))
                //        throw new InvalidDataEntryException("E6: " + "Inconsistent Params:Actuator_START_STOP_TIMER_RES_Param");
                //}
                for (var i = 0; i < Services.Length; i++)
                    Services[i] = r[0];
                Start = parts[1];
                Stop = parts[2];
                ParseRes(SplitTrim(parts[3]), 0);
                Timer = (UInt32)ParseInt(parts[4]);
            }
            else
            {
                if (parts.Length != 4)
                    throw new InvalidDataEntryException("E7: " + "Invalid No of Params:Actuator_START_STOP_TIMER_RES_Param");
                //for (var i = 1; i < 3; i++)
                //{
                //    if (!parts[i].Contains(":"))
                //        throw new InvalidDataEntryException("E8: " + "Inconsistent Params:Actuator_START_STOP_TIMER_RES_Param");
                //}
                Services[(int)SerType.START] = r[0]; Start = r[1];
                r = SplitTrim(parts[1]); Services[(int)SerType.STOP] = r[0]; Stop = r[1];
                r = SplitTrim(parts[2]); Services[(int)SerType.RES] = r[0]; ParseRes(r, 1);
                Timer = (UInt32)ParseInt(parts[3]);
            }
        }
    }

    /// <summary>
    /// Parameter formats [Service,StartParam,StopParam,ResultParam], 
    /// [Start:Param,Stop:Param,Result:Param]
    /// </summary>
    public class Actuator_START_STOP_RES_Param : IRoutineParam
    {
        public readonly string Stop;
        public Actuator_START_STOP_RES_Param(string param)
        {
            var parts = param.Split(',');
            var r = SplitTrim(parts[0]);
            if (r.Length == 1)
            {
                if (parts.Length != 4)
                    throw new InvalidDataEntryException("E9: " + "Invalid No of Params:Actuator_START_STOP_RES_Param");
                //for (var i = 1; i < 3; i++)
                //{
                //    if (parts[i].Contains(":"))
                //        throw new InvalidDataEntryException("E10: " + "Inconsistent Params:Actuator_START_STOP_RES_Param");
                //}
                for (var i = 0; i < Services.Length; i++)
                    Services[i] = r[0];
                Start = parts[1];
                Stop = parts[2];
                ParseRes(SplitTrim(parts[3]), 0);
            }
            else
            {
                if (parts.Length != 3)
                    throw new InvalidDataEntryException("E11: " + "Invalid No of Params:Actuator_START_STOP_RES_Param");
                //for (var i = 1; i < 3; i++)
                //{
                //    if (!parts[i].Contains(":"))
                //        throw new InvalidDataEntryException("E12: " + "Inconsistent Params:Actuator_START_STOP_RES_Param");
                //}
                Services[(int)SerType.START] = r[0]; Start = r[1];
                r = SplitTrim(parts[1]); Services[(int)SerType.STOP] = r[0]; Stop = r[1];
                r = SplitTrim(parts[2]); Services[(int)SerType.RES] = r[0]; ParseRes(r, 1);
            }
        }
    }

    /// <summary>
    /// Parameter formats [DynVal,WriteSrvc,WriteParam,UIParam], 
    /// </summary>
    public class Adjustment_Type1 : IRoutineParam
    {
        public readonly string DynVal;
        public readonly string WriteSrvc;
        public readonly string WriteParam;
        public readonly string Conv;
        public Adjustment_Type1(string param)
        {
            var parts = param.Split(',');
            if (parts.Length < 5)
                throw new InvalidDataEntryException("E9: " + "Invalid No of Params:Adjustment_Type1");
            DynVal = parts[0].Trim();
            WriteSrvc = parts[1].Trim();
            WriteParam = parts[2].Trim();
            UIParam = parts[3].Trim();
            Conv = parts[4].Trim();
            //var r = SplitTrim(parts[2]);
        }
    }

    /// <summary>
    /// Parameter formats [Service,StartParam,ResultParam,Timer], 
    /// [Start:Param,Result:Param,Timer]
    /// </summary>
    public class Actuator_START_TIMER_RES_Param : IRoutineParam
    {
        public readonly UInt32 Timer;
        public Actuator_START_TIMER_RES_Param(string param)
        {
            var parts = param.Split(',');

            var r = SplitTrim(parts[0]);
            if (r.Length == 1)
            {
                if (parts.Length != 4)
                    throw new InvalidDataEntryException("E13: " + "Invalid No of Params:Actuator_START_TIMER_RES_Param");
                //for (var i = 1; i < 2; i++)
                //{
                //    if (parts[i].Contains(":"))
                //        throw new InvalidDataEntryException("E14: " + "Inconsistent Params:Actuator_START_TIMER_RES_Param");
                //}
                for (var i = 0; i < Services.Length; i++)
                    Services[i] = r[0];
                Start = parts[1];
                ParseRes(SplitTrim(parts[2]), 0);
                Timer = (UInt32)ParseInt(parts[3]);
            }
            else
            {
                if (parts.Length != 3)
                    throw new InvalidDataEntryException("E15: " + "Invalid No of Params:Actuator_START_TIMER_RES_Param");
                //for (var i = 1; i < 2; i++)
                //{
                //    if (!parts[i].Contains(":"))
                //        throw new InvalidDataEntryException("E16: " + "Inconsistent Params:Actuator_START_TIMER_RES_Param");
                //}
                Services[(int)SerType.START] = r[0]; Start = r[1];
                r = SplitTrim(parts[1]); Services[(int)SerType.RES] = r[0]; ParseRes(r, 1);
                Timer = (UInt32)ParseInt(parts[2]);
            }
        }
    }

    /// <summary>
    /// Parameter formats [Service,StartParam,StopParam,ResultParam,MonParam:Val,Timer], 
    /// [Start:Param,Stop:Param,Result:Param,Mon:Param:val,Timer]
    /// </summary>
    public class Actuator_START_MON_STOP_TIMER_RES_Param : IRoutineParam
    {
        public readonly string Mon;
        public readonly string MonVal;
        public readonly string Stop;
        public readonly UInt32 Timer;

        public Actuator_START_MON_STOP_TIMER_RES_Param(string param)
        {
            var parts = param.Split(',');
            var r = SplitTrim(parts[0]);
            if (r.Length == 1)
            {
                if (parts.Length != 6)
                    throw new InvalidDataEntryException("E17: " + "Invalid No of Params:Actuator_START_MON_STOP_TIMER_RES_Param");
                //for (var i = 1; i < 3; i++)
                //{
                //    if (parts[i].Contains(":"))
                //        throw new InvalidDataEntryException("E18: " + "Inconsistent Params:Actuator_START_MON_STOP_TIMER_RES_Param");
                //}
                for (var i = 0; i < Services.Length; i++)
                    Services[i] = r[0];
                Start = parts[1];
                Stop = parts[2];
                ParseRes(SplitTrim(parts[3]), 0);
                r = SplitTrim(parts[4]);
                Mon = r[0];
                MonVal = ParseInt(r[1]).ToString();
                Timer = (UInt32)ParseInt(parts[5]);
            }
            else
            {
                if (parts.Length != 5)
                    throw new InvalidDataEntryException("E19: " + "Invalid No of Params:Actuator_START_MON_STOP_TIMER_RES_Param");
                //for (var i = 1; i < 4; i++)
                //{
                //    if (!parts[i].Contains(":"))
                //        throw new InvalidDataEntryException("E20: " + "Inconsistent Params:Actuator_START_MON_STOP_TIMER_RES_Param");
                //}
                Services[(int)SerType.START] = r[0]; Start = r[1];
                r = SplitTrim(parts[1]); Services[(int)SerType.STOP] = r[0]; Stop = r[1];
                r = SplitTrim(parts[2]); Services[(int)SerType.RES] = r[0]; ParseRes(r, 1);
                r = SplitTrim(parts[3]); Services[(int)SerType.MON] = r[0]; Mon = r[1];
                MonVal = ParseInt(r[2]).ToString();
                Timer = (UInt32)ParseInt(parts[4]);
            }
        }
    }

    /// <summary>
    /// Parameter format [Start:Param,Stop:Param,SET:Param:Val,Min:Max:STEP:Format:Unit]
    /// </summary>
    public class Actuator_START_STOP_SET_Param : IRoutineParam
    {
        public readonly string SET;
        public readonly string Stop;
        public readonly string Conv;

        public Actuator_START_STOP_SET_Param(string param)
        {
            var parts = param.Split(',');
            if (parts.Length != 5)
                throw new InvalidDataEntryException("E19: " + "Invalid No of Params:Actuator_START_STOP_SET_Param");
            var r = SplitTrim(parts[0]); Services[(int)SerType.START] = r[0]; Start = r[1];
            r = SplitTrim(parts[1]); Services[(int)SerType.STOP] = r[0]; Stop = r[1];
            r = SplitTrim(parts[2]); Services[(int)SerType.SET] = r[0]; SET = r[1];
            UIParam = parts[3].Trim();
            Conv = parts[4].Trim();
        }
    }


    public class Adjustment : cActuator
    {
        public Adjustment_Type1 GetRoutineParam()
        {
            try
            {
                switch (Routine)
                {
                    case "Adjustment_Type1":
                        return new Adjustment_Type1(Param);
                }
            }
            catch (InvalidDataEntryException e)
            {
                throw new InvalidDataEntryException(e.Message + " in Adjustment: " + this.Mnemonic);
            }
            catch (Exception ex)
            {
                DBG.LogEx(this, ex);
                throw new InvalidDataEntryException("E22: " + "Invalid parameter for Actuator: " + this.Mnemonic);
            }
            return null;
        }
        public Adjustment(cActuator src)
        {
            MemberCopy(src);
        }
    }

    public class Actuator : cActuator
    {
        public string Status = "Not Tested";
        public string Result;
        public IRoutineParam GetRoutineParam()
        {
            try
            {
                switch (Routine)
                {
                    case "Actuator_START_STOP_RES":
                        return new Actuator_START_STOP_RES_Param(Param);
                    case "Actuator_START_TIMER_RES":
                        return new Actuator_START_TIMER_RES_Param(Param);
                    case "Actuator_START_STOP_TIMER_RES":
                        return new Actuator_START_STOP_TIMER_RES_Param(Param);
                    case "Actuator_START_MON_STOP_TIMER_RES":
                        return new Actuator_START_MON_STOP_TIMER_RES_Param(Param);
                    case "Actuator_START_STOP_SET":
                        return new Actuator_START_STOP_SET_Param(Param);
                }
            }
            catch (InvalidDataEntryException e)
            {
                throw new InvalidDataEntryException(e.Message + " in Actuator: " + this.Mnemonic);
            }
            catch (Exception ex)
            {
                DBG.LogEx(this, ex);
                throw new InvalidDataEntryException("E22: " + "Invalid parameter for Actuator: " + this.Mnemonic);
            }
            return null;
        }
        public Actuator(cActuator src)
        {
            MemberCopy(src);
        }
    }

    public class ECUVariant : cECUVariant
    {
        public Dictionary<EGroupType, Dictionary<string, List<string>>> Menu = new Dictionary<EGroupType, Dictionary<string, List<string>>>();
        public Dictionary<string, List<string>> Data = new Dictionary<string, List<string>>();
        public Dictionary<string, DynVal> DynList = new Dictionary<string, DynVal>();
        public Dictionary<string, Actuator> ActList = new Dictionary<string, Actuator>();
        public Dictionary<string, Adjustment> AdjList = new Dictionary<string, Adjustment>();
        public string[] GetL1Menu(EGroupType t)
        {
            if (!Menu.ContainsKey(t)) return null;
            return Menu[t].Keys.ToArray();
        }

        public Dictionary<string, DynVal> GetRecDynVals()
        {
            if (!Menu.ContainsKey(EGroupType.RecDynVal)) return null;
            if (Menu[EGroupType.RecDynVal] == null) return null;
            var ret = new Dictionary<string, DynVal>();
            foreach (var dd in Data)
            {
                if (!dd.Key.StartsWith("RecDynVal"))
                    continue;
                foreach (var d in dd.Value)
                {
                    var k = d.ToUpperInvariant();
                    if (DynList.ContainsKey(k))
                    {
                        var t = DynList[k];
                        if (!ret.ContainsKey(t.Mnemonic))
                            ret.Add(t.Mnemonic, t);
                    }
                }
            }
            return ret;
        }
        public Dictionary<string, DynVal> GetRepDynVals()
        {
            if (!Menu.ContainsKey(EGroupType.RepDynVal)) return null;
            if (Menu[EGroupType.RepDynVal] == null) return null;
            var ret = new Dictionary<string, DynVal>();
            foreach (var dd in Data)
            {
                if (!dd.Key.StartsWith("RepDynVal"))
                    continue;
                foreach (var d in dd.Value)
                {
                    var k = d.ToUpperInvariant();
                    if (DynList.ContainsKey(k))
                    {
                        var t = DynList[k];
                        if (!ret.ContainsKey(t.Mnemonic))
                            ret.Add(t.Mnemonic, t);
                    }
                }
            }
            return ret;
        }
        public string[] GetDataList(EGroupType t, string l1, string l2)
        {
            return Data[t + l1 + l2].ToArray();
        }
        public string[] GetL2List(EGroupType t, string l1)
        {
            return Menu[t][l1].Distinct().ToArray();
        }
        Dictionary<string, Service> _ServiceCache;
        public bool IsLit;

        public Dictionary<string, Service> ServiceCache
        {
            get
            {
                if (_ServiceCache == null)
                {
                    _ServiceCache = new Dictionary<string, Service>();
                    foreach (var s in ServiceList)
                        _ServiceCache.Add(s.ServiceName, new Service(s, IsLit));
                }
                return _ServiceCache;
            }
        }
        public List<string> GetSplFuncGroup()
        {
            var r = new List<string>();
            foreach (var s in SplFuncList)
            {
                if (!s.Name.Contains(";")) continue;
                var n = s.Name.Split(';')[0].Trim();
                if (r.Contains(n)) continue;
                r.Add(n);
            }
            return r;
        }
        public List<string> GetIdentCodes()
        {
            var ret = new List<string>();
            foreach (var v in Identification)
                ret.Add(v.CodeName);
            return ret;
        }

        public void InitCache()
        {
            foreach (var c in Group)
            {
                if (c.ItemType == null) continue;
                if (!Enum.TryParse(c.ItemType, out EGroupType t))
                    throw new InvalidDataEntryException("GroupType " + c.ItemType + " is not valid");
                if (!Menu.ContainsKey(t))
                    Menu.Add(t, new Dictionary<string, List<string>>());
                var l = Menu[t];
                if (!l.ContainsKey(c.Level1))
                    l.Add(c.Level1, new List<string>());
                l[c.Level1].Add(c.Level2);
                var k = t + c.Level1 + c.Level2;
                if (!Data.ContainsKey(k))
                    Data.Add(k, new List<string>());
                Data[k].Add(c.Mnemonic);
            }

            foreach (var d in DynValList)
            {
                if (d.Mnemonic == null) continue;
                var mne = d.Mnemonic.ToUpperInvariant();
                if (DynList.ContainsKey(mne)) continue;
                DynList.Add(mne, new DynVal(d, this));
            }
            foreach (var d in ActuatorList)
            {
                if (d.Mnemonic == null) continue;
                var mne = d.Mnemonic.ToUpperInvariant();
                if (ActList.ContainsKey(mne)) continue;
                ActList.Add(mne, new Actuator(d));
            }
            if (AdjustmentList != null)
                foreach (var d in AdjustmentList)
                {
                    if (d.Mnemonic == null) continue;
                    var mne = d.Mnemonic.ToUpperInvariant();
                    if (AdjList.ContainsKey(mne)) continue;
                    AdjList.Add(mne, new Adjustment(d));
                }
        }

        public DynVal GetDynValPar(string mne)
        {
            mne = mne.ToUpperInvariant();
            if (!DynList.ContainsKey(mne)) return null;
            return DynList[mne];
        }
        public Actuator GetActuator(string mne)
        {
            mne = mne.ToUpperInvariant();
            if (!ActList.ContainsKey(mne)) return null;
            return ActList[mne];
        }
        public Adjustment GetAdjustment(string mne)
        {
            mne = mne.ToUpperInvariant();
            if (!AdjList.ContainsKey(mne)) return null;
            return AdjList[mne];
        }
        public cCommParam GetCommParam(string type)
        {
            foreach (var p in CommParam)
                if (p.ParamType == type)
                    return p;
            return null;
        }
        public cCommParam GetCommParam(eCommParamType type)
        {
            return GetCommParam(type.ToString());
        }

        Dictionary<string, Dictionary<long, string>> enumCache;
        internal long GetEnumNumber(string swt, string v)
        {
            if (enumCache == null)
                GetEnumText(swt, 0);

            var sw = enumCache[swt];
            foreach (var kv in sw)
            {
                if (kv.Value == v)
                    return kv.Key;
            }
            return 0;
        }

        internal string GetEnumText(string swt, long v)
        {
            if (enumCache == null)
            {
                enumCache = new Dictionary<string, Dictionary<long, string>>();

                foreach (var p in EnumList)
                {
                    if (enumCache.ContainsKey(p.Name)) continue;
                    var en = new Dictionary<long, string>();
                    foreach (var s in p.KeyValues.Split(','))
                    {
                        var kv = s.Trim().Split(':');
                        if (kv.Length != 2) continue;
                        var l = long.Parse(kv[1].Trim());
                        if (en.ContainsKey(l)) continue;
                        en.Add(l, kv[0].Trim());
                    }
                    enumCache.Add(p.Name, en);
                }
            }
            if (!enumCache.ContainsKey(swt)) return "";
            var sw = enumCache[swt];
            if (!sw.ContainsKey(v)) return "";
            return sw[v];
        }

        public string[] GetSplFuncList()
        {
            var ret = new List<string>();
            foreach (var sp in SplFuncList)
                ret.Add(sp.Name);
            return ret.ToArray();
        }

        public cSplFunc GetSplFunc(string splFn)
        {
            foreach (var sp in SplFuncList)
            {
                var n = sp.Name.Contains(";") ? sp.Name.Split(';')[1].Trim() : sp.Name;
                if (n == splFn)
                    return sp;
            }
            return null;
        }
    }
    public class DTCConfig : cDTCConfig
    {
        ECUVariant ecu;
        public DTCConfig(cDTCConfig cfg, ECUVariant ecu)
        {
            MemberCopy(cfg);
            this.ecu = ecu;
        }
        public DynVal[] GetEnvDynList(string code)
        {
            var ret = new List<DynVal>();
            foreach (var c in CodeList)
            {
                if (c.Code == code)
                {
                    foreach (var m in EnvMap)
                    {
                        if (m.Id == c.EnvMap)
                        {
                            foreach (var d in m.List)
                                ret.Add(ecu.GetDynValPar(d));
                            return ret.ToArray();
                        }
                    }
                }
            }
            return null;
        }
    }
    public class DynVal : cDynVal
    {
        public string Value { get; private set; }
        public readonly ECUVariant Ecu;
        public readonly bool IsEnum;
        readonly float factor = 1;
        readonly float offset = 0;
        public readonly string Enum;
        readonly bool signed = false;
        readonly public string SplType = null;
        public DynVal(cDynVal d, ECUVariant ecu)
        {
            try
            {
                this.Ecu = ecu;
                Value = "0";
                MemberCopy(d);
                this.isLit = ecu.IsLit;
                ResByteConfig = new ByteConfig(base.ResByteConfig);
                if (BitMask.StartsWith("#"))
                {
                    SplType = BitMask;
                    return;
                }
                if (BitMask.StartsWith("-"))
                {
                    signed = true;
                    BitMask = BitMask.Substring(1);
                }
                iBitMask = ParseInt(BitMask);
                if (iBitMask == 0) iBitMask = -1;
                IsEnum = Unit.StartsWith("Enum");
                if (IsEnum)
                {
                    var sp = Unit.Split(',', ';');
                    Enum = sp[0];
                    Unit = sp.Length > 1 ? sp[1] : "";
                }
                var parts = Formula.Split(',');
                if (parts.Length == 2)
                {
                    factor = float.Parse(parts[0]);
                    offset = float.Parse(parts[1]);
                }
            }
            catch (Exception ex)
            {
                DBG.LogEx(this, ex);
                throw new InvalidDataEntryException("E23: " + "Invalid DynVal Entry: " + d.Mnemonic);
            }
        }

        public new ByteConfig ResByteConfig;
        public Int64 iBitMask = -1;
        public int New;
        readonly bool isLit = false;
        public bool Apply(byte[] b, bool storeFrame = false)
        {
            return Apply(b, 0, storeFrame);
        }
        public byte[] Frame { get; private set; }
        public bool Apply(byte[] frame, int idx, bool storeFrame = false)
        {
            if (frame == null) return false;
            if (!ResByteConfig.IsValid) return false;
            if (storeFrame)
                Frame = frame;
            if (SplType != null)
                return ApplySplType(frame, idx);
            try
            {
                Int64 v = 0;
                if (ResByteConfig.iBitLen <= 8)
                {
                    if ((idx + ResByteConfig.BytePosMax) >= frame.Length) return false;
                    v = frame[idx + ResByteConfig.iBytePos];
                }
                else if (ResByteConfig.iBitLen <= 16)
                {
                    if (ResByteConfig.aBytePos != null)
                    {
                        if (ResByteConfig.aBytePos.Length < 1)
                            throw new InvalidDataEntryException("Multiple Bytepos len is less than 2");
                        if ((idx + ResByteConfig.BytePosMax) >= frame.Length) return false;
                        v = frame[idx + ResByteConfig.iBytePos];
                        v *= 256;
                        v += frame[idx + ResByteConfig.aBytePos[0]];
                    }
                    else
                    {
                        if ((idx + ResByteConfig.BytePosMax + 1) >= frame.Length) return false;
                        if (!isLit)
                        {
                            v = frame[idx + ResByteConfig.iBytePos];
                            v *= 256;
                            v += frame[idx + ResByteConfig.iBytePos + 1];
                        }
                        else
                        {
                            v = frame[idx + ResByteConfig.iBytePos + 1];
                            v *= 256;
                            v += frame[idx + ResByteConfig.iBytePos];
                        }
                    }
                }
                else if (ResByteConfig.iBitLen <= 24)
                {
                    if (ResByteConfig.aBytePos != null)
                    {
                        if (ResByteConfig.aBytePos.Length < 2)
                            throw new InvalidDataEntryException("Multiple Bytepos len is less than 3");
                        if ((idx + ResByteConfig.BytePosMax) >= frame.Length) return false;
                        v = frame[idx + ResByteConfig.iBytePos];
                        v *= 256;
                        v += frame[idx + ResByteConfig.aBytePos[0]];
                        v *= 256;
                        v += frame[idx + ResByteConfig.aBytePos[1]];
                    }
                    else
                    {
                        if ((idx + ResByteConfig.BytePosMax + 2) >= frame.Length) return false;
                        if (!isLit)
                        {
                            v = frame[idx + ResByteConfig.iBytePos];
                            v *= 256;
                            v += frame[idx + ResByteConfig.iBytePos + 1];
                            v *= 256;
                            v += frame[idx + ResByteConfig.iBytePos + 2];
                        }
                        else
                        {
                            v = frame[idx + ResByteConfig.iBytePos + 2];
                            v *= 256;
                            v += frame[idx + ResByteConfig.iBytePos + 1];
                            v *= 256;
                            v += frame[idx + ResByteConfig.iBytePos];
                        }
                    }
                }
                else if (ResByteConfig.iBitLen <= 32)
                {
                    if (ResByteConfig.aBytePos != null)
                    {
                        if (ResByteConfig.aBytePos.Length < 3)
                            throw new InvalidDataEntryException("Multiple Bytepos len is less than 4");
                        if ((idx + ResByteConfig.BytePosMax) >= frame.Length) return false;
                        v = frame[idx + ResByteConfig.iBytePos];
                        v *= 256;
                        v += frame[idx + ResByteConfig.aBytePos[0]];
                        v *= 256;
                        v += frame[idx + ResByteConfig.aBytePos[1]];
                        v *= 256;
                        v += frame[idx + ResByteConfig.aBytePos[2]];
                    }
                    else
                    {
                        if ((idx + ResByteConfig.BytePosMax + 3) >= frame.Length) return false;
                        if (!isLit)
                        {
                            v = frame[idx + ResByteConfig.iBytePos];
                            v *= 256;
                            v += frame[idx + ResByteConfig.iBytePos + 1];
                            v *= 256;
                            v += frame[idx + ResByteConfig.iBytePos + 2];
                            v *= 256;
                            v += frame[idx + ResByteConfig.iBytePos + 3];
                        }
                        else
                        {
                            v = frame[idx + ResByteConfig.iBytePos + 3];
                            v *= 256;
                            v += frame[idx + ResByteConfig.iBytePos + 2];
                            v *= 256;
                            v += frame[idx + ResByteConfig.iBytePos + 1];
                            v *= 256;
                            v += frame[idx + ResByteConfig.iBytePos];
                        }
                    }
                }
                else
                {
                    Value = "Unsupported bit len";
                    return false;
                }

                v &= iBitMask;

                if (signed)
                {
                    var sb = 1 << (ResByteConfig.iBitLen - 1);
                    if ((v & sb) != 0)
                        v -= sb * 2;
                }

                if (ResByteConfig.iBitPos > 0)
                    v >>= ResByteConfig.iBitPos;
                if (ResByteConfig.iBitLen % 8 != 0)
                    v &= (1 << ResByteConfig.iBitLen) - 1;
                float f = (v * factor) + offset;
                string val;
                if (IsEnum)
                {
                    val = Ecu.GetEnumText(Enum, (long)f);
                }
                else
                {
                    try
                    {
                        val = f.ToString(DispFmt);
                    }
                    catch { val = f.ToString(); }
                }
                Value = val;
                return true;
            }
            catch (ThreadAbortException) { throw; }
            catch (Exception ex)
            {
                DBG.LogEx(this, ex);
            }
            return false;
        }

        private bool ApplySplType(byte[] frame, int idx)
        {
            switch (SplType)
            {
                case "#VIN":
                    Value = Encoding.ASCII.GetString(frame,
                        ResByteConfig.iBytePos, ResByteConfig.ByteLen);
                    return true;
            }
            Value = "Invalid";
            return false;
        }

        public void Reverse(byte[] req, string v)
        {
            var d = double.Parse(v);
            d -= offset;
            d /= factor;
            var t = (UInt32)d;
            if (ResByteConfig.iBitLen <= 8)
            {
                req[ResByteConfig.iBytePos] = (byte)t;
                return;
            }
            if (ResByteConfig.iBitLen <= 16)
            {
                if (isLit)
                {
                    req[ResByteConfig.iBytePos] = (byte)t;
                    req[ResByteConfig.iBytePos + 1] = (byte)(t / 0x100);
                    return;
                }
                req[ResByteConfig.iBytePos + 1] = (byte)t;
                req[ResByteConfig.iBytePos] = (byte)(t / 0x100);
                return;
            }
            if (ResByteConfig.iBitLen <= 24)
            {
                if (isLit)
                {
                    req[ResByteConfig.iBytePos] = (byte)t;
                    req[ResByteConfig.iBytePos + 1] = (byte)(t / 0x100);
                    req[ResByteConfig.iBytePos + 2] = (byte)(t / 0x10000);
                    return;
                }
                req[ResByteConfig.iBytePos + 2] = (byte)t;
                req[ResByteConfig.iBytePos + 1] = (byte)(t / 0x100);
                req[ResByteConfig.iBytePos] = (byte)(t / 0x10000);
                return;
            }
            if (ResByteConfig.iBitLen <= 32)
            {
                if (isLit)
                {
                    req[ResByteConfig.iBytePos] = (byte)t;
                    req[ResByteConfig.iBytePos + 1] = (byte)(t / 0x100);
                    req[ResByteConfig.iBytePos + 2] = (byte)(t / 0x10000);
                    req[ResByteConfig.iBytePos + 3] = (byte)(t / 0x1000000);
                    return;
                }
                req[ResByteConfig.iBytePos + 3] = (byte)t;
                req[ResByteConfig.iBytePos + 2] = (byte)(t / 0x100);
                req[ResByteConfig.iBytePos + 1] = (byte)(t / 0x10000);
                req[ResByteConfig.iBytePos] = (byte)(t / 0x1000000);
                return;
            }
            throw new NotImplementedException();
        }
    }


    public class Edituple<T1, T2>
    {
        public T1 Item1;
        public T2 Item2;
        public Edituple(T1 t1, T2 t2)
        {
            Item1 = t1;
            Item2 = t2;
        }
    }
    public class Edituple<T1, T2, T3>
    {
        public T1 Item1;
        public T2 Item2;
        public T3 Item3;
        public Edituple(T1 t1, T2 t2, T3 t3)
        {
            Item1 = t1;
            Item2 = t2;
            Item3 = t3;
        }
    }
}
