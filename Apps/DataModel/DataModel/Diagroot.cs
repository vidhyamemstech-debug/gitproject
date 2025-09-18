using System.Collections.Generic;

namespace Iva.Diagroot
{
#pragma warning disable IDE1006 // Naming Styles

    public class cDiagroot : DiagElement
    {
        public cHistory[] History { get; set; }
        public cOEM[] OEMList { get; set; }
        public string[] SupHW { get; set; }
    }
    public class cHistory : DiagElement
    {
        public string Author { get; set; }
        public string Date { get; set; }
        public string Comments { get; set; }
    }
    public class cOEM : DiagElement
    {
        public string DisplayText { get; set; }
        public cVehicle[] VehicleList { get; set; }
    }
    public class cVehicle : DiagElement
    {
        public string VariantName { get; set; }
        public string ModelName { get; set; }
        public string[] ECUList { get; set; }
        public string ModelYear { get; set; }
        public string Type { get; set; }
        public string ImageFile { get; set; }
    }
    public class cECU : DiagElement
    {
        public string ECUName { get; set; }
        public cECUVariant[] VariantList { get; set; }
        public string Endian { get; set; }
        public string FrameFormatter { get; set; }
        public string ECUId { get; set; }
        public string TesterId { get; set; }
        public string Baudrate { get; set; }
        public string ECUFamily { get; set; }
        public string VisibleFunctions { get; set; }
    }
    public class cByteConfig : DiagElement
    {
        public cByteConfig()
        {
        }
        public int iBytePos;
        public int iBitLen;
        public int iBitPos;
        public int[] aBytePos;
        public int[] aBitLen;
        public int[] aBitPos;
        public string _BytePos;
        public int BytePosMax;
        public string BytePos
        {
            get
            {
                return _BytePos;
            }
            set
            {
                _BytePos = value;
                if (value == null) return;
                var p = value.Split(',');
                iBytePos = int.Parse(p[0]);
                BytePosMax = iBytePos;
                if (p.Length > 1) aBytePos = new int[p.Length - 1];
                for (var i = 1; i < p.Length; i++)
                {
                    var v = int.Parse(p[i]);
                    aBytePos[i - 1] = v;
                    if (BytePosMax < v)
                        BytePosMax = v;
                }
            }
        }
        public string _BitLen;
        public string BitLen
        {
            get
            {
                return _BitLen;
            }
            set
            {
                _BitLen = value;
                if (value == null) return;
                var p = value.Split(',');
                iBitLen = int.Parse(p[0]);
                if (p.Length > 1) aBitLen = new int[p.Length - 1];
                for (var i = 1; i < p.Length; i++)
                    aBitLen[i - 1] = int.Parse(p[i]);
            }
        }
        public string _BitPos;
        public string BitPos
        {
            get
            {
                return _BitPos;
            }
            set
            {
                _BitPos = value;
                if (value == null) return;
                var p = value.Split(',');
                iBitPos = int.Parse(p[0]);
                if (p.Length > 1) aBitPos = new int[p.Length - 1];
                for (var i = 1; i < p.Length; i++)
                    aBitPos[i - 1] = int.Parse(p[i]);
            }
        }
    }

    public class cFrame : DiagElement
    {
        public int Len { get; set; }
        public byte[] Data { get; set; }
    }
    public class cRoutine : DiagElement
    {
        public string Name { get; set; }
    }
    public class cFormula : DiagElement
    {
        public float m { get; set; }
        public float c { get; set; }
    }
    public class cDTC : DiagElement
    {
        public string Text { get; set; }
        public string Code { get; set; }
        public string EnvMap { get; set; }
        public string SubType { get; set; }
    }
    public class cDTCConfig : DiagElement
    {
        public cDTCConfig()
        {
            //int x = 1;
        }
        public string EnvReadType { get; set; }
        public string ReadServices { get; set; }
        public string CodeType { get; set; }
        public string ReadType { get; set; }
        public string EnvReadServices { get; set; }
        public string EraseServices { get; set; }
        public string EraseType { get; set; }
        public cDTC[] CodeList { get; set; }

        public cEnvMap[] EnvMap { get; set; }

        public string EnvEol { get; set; }
        public string LinkPath { get; set; } = "dtcLink";
        public string GetLinkPath()
        {
            return JSONFile + "/../" + LinkPath;
        }
        public string GetDesc(string code)
        {
            foreach (var c in CodeList)
                if (code == c.Code)
                    return c.Text;
            return "UNKNOWN";
        }
    }
    public class cIdent : DiagElement
    {
        public string Routine { get; set; }
        public string RoutineParam { get; set; }
        public string CodeName { get; set; }
        public string ServiceName { get; set; }
        public string RequestParam { get; set; }
        public cByteConfig RespByteConfig { get; set; }
    }
    public class cSplFunc : DiagElement
    {
        public string Name { get; set; }
        public string Routine { get; set; }
        public string RoutineParam { get; set; }
        public string View { get; set; }
        public string ViewParam { get; set; }
    }
    public class cDTCErase : DiagElement
    {
        public cService Service { get; set; }
        public cRoutine Routine { get; set; }
        public int Config { get; set; }
    }
    public class cEnum : DiagElement
    {
        public cEnum()
        {
            DBG.Halt = 1;
        }
        public string Name { get; set; }
        public string KeyValues { get; set; }
    }
    public class cStringTable : DiagElement
    {
        public Dictionary<int, string> KeyValues { get; set; }
    }
    public class cActuator : DiagElement
    {
        public string Mnemonic { get; set; }
        public string Text { get; set; }
        public string Routine { get; set; }
        public string Param { get; set; }
    }
    public class cDynVal : DiagElement
    {
        public cDynVal()
        {
            DBG.Halt = 1;
        }
        public string DispText { get; set; }
        public string Service { get; set; }
        public string ReqParam { get; set; }
        public cByteConfig ResByteConfig { get; set; }
        public string Formula { get; set; }
        public string Unit { get; set; }
        public string Mnemonic { get; set; }
        public string BitMask { get; set; }
        public string DispFmt { get; set; }
    }

    public class cService : DiagElement
    {
        public string ServiceName { get; set; }
        public string RequestFrame { get; set; }
        public cByteConfig ReqByteConfig { get; set; }
        public cByteConfig ResByteConfig { get; set; }
        public int RxTout { get; set; } = 500;
    }

    public class cECUVariant : DiagElement
    {
        public cECUVariant()
        {
            DBG.Halt = 1;
        }
        public cService[] ServiceList { get; set; }
        public cIdent[] Identification { get; set; }
        public cDynVal[] DynValList { get; set; }
        public cDTCConfig DTCConfig { get; set; }
        public cActuator[] ActuatorList { get; set; }
        public cActuator[] AdjustmentList { get; set; }
        public cSplFunc[] SplFuncList { get; set; }
        public cGroupItem[] Group { get; set; }
        public cCommParam[] CommParam { get; set; }
        public cEnum[] EnumList { get; set; }
    }

    public enum eEndian
    {
        Big,
        Lit
    }

    public enum eECUFamily
    {
        Engine,
        ABS,
        Airbag,
        Gearbox
    }

    public class cGroupItem : DiagElement
    {
        public string ItemType { get; set; }
        public string Level1 { get; set; }
        public string Level2 { get; set; }
        public string Mnemonic { get; set; }
    }

    public class cCommParam : DiagElement
    {
        public string ParamType { get; set; }
        public string Service { get; set; }
        public string RequestParam { get; set; }
        public string Routine { get; set; }
        public string RoutineParam { get; set; }
    }

    public class cEnvMap : DiagElement
    {
        public string Id { get; set; }
        public string[] List { get; set; }
    }
}
#pragma warning restore IDE1006 // Naming Styles
