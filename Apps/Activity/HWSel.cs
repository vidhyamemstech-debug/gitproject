using hwl;
using System.IO;
using System.Reflection;

namespace IvaDiag.Activity
{
    public static class HWSel
    {
        public static string[] GetAvailableHwList()
        {
            return new[] {
                "IVAWLOBD",
                "Demo"
            };
        }

        static IHwLayer LoadPlugin(string name, string root = "")
        {
            try
            {
                var f = name + "Plugin.dll";

                if (root != "")
                    f = root + "/" + f;

                if (!File.Exists(f))
                {
                    f = name + "Plugin.dll";
                    var p = Path.GetFullPath(Assembly.GetExecutingAssembly().Location + "/../");
                    if (!File.Exists(p + f))
                    {
                        var p1 = Path.GetFullPath(p + "AppData/Dlls/" + f);
                        if (!File.Exists(p1))
                        {
                            p1 = Path.GetFullPath(p + "../../../AppData/Dlls/" + f);
                            if (!File.Exists(p1))
                                return null;
                            f = p1;
                        }
                        else
                            f = p1;
                    }
                    else
                        f = p + f;
                }
                var a = Assembly.LoadFile(f);
                if (a == null) return null;
                dynamic fact = a.CreateInstance("Factory");
                if (fact == null) return null;
                return (IHwLayer)fact.GetInst();
            }
            catch
            {
                return null;
            }
        }

        public static IHwLayer OpenHw(string name, string appData = "")
        {
            switch (name)
            {
                case "Demo":
                case "Demo Simulator": return new HwSim();
                default:
                    return LoadPlugin(name.Trim(), appData);
            }
        }
    }
}
