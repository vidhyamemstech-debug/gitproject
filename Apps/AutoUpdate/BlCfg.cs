using System;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading;

namespace Iva.AutoUpdate
{
    public class BlCfg
    {
        public static int WarningDays = 15;
        public readonly ICredentials Cred;
        public string BaseURL = "http://ivatechnos.in/al/Aibond/do";
        public string LocalPath;
        public readonly string AppExe = "ECUDiag.exe";
        public BlCfg()
        {
            LocalPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location).Replace("http:", "https:");
            AppExe = Path.Combine(LocalPath, AppExe);
            var f = LocalPath + "/bl.cfg";
            LicLogFile = LocalPath + "/lic.log";
            Cred = null;// new NetworkCredential("dtvsdiag", "Dtvsdiag@123");
            //LicLog("Cfg file: " + f);
            try
            {
                if (File.Exists(f))
                {
                    var b = File.ReadAllBytes(f);
                    if (b[0] != '[')
                        b = HD.EncDec(b);
                    if (b[0] != '[')
                        return;
                    var s = Encoding.ASCII.GetString(b, 1, b.Length - 2);
                    var parts = s.Split(',');
                    if (parts.Length != 4)
                    {
                        if (parts.Length == 5)// LicLog
                        {
                            if (parts[4] == "no")
                                LicLogFile = "";
                        }
                        else
                            return;
                    }
                    //LicLog("Cfg Load success: " + f);
                    WarningDays = int.Parse(parts[0]);
                    BaseURL = parts[1];
                    if (!BaseURL.EndsWith("/"))
                        BaseURL += "/";
                    if (parts.Length > 3 && parts[2] != "" && parts[3] != "")
                        Cred = new NetworkCredential(parts[2], parts[3]);
                }
            }
            catch (ThreadAbortException) { throw; }
            catch (Exception ex)
            {
                LicLog(ex.Message);
            }
        }
        string LicLogFile;
        public static void LicLog(string msg)
        {
            //if (inst == null) inst = new BlCfg();
            //if (inst.LicLogFile == "") return;
            try
            {
                var lp = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                File.AppendAllText(lp + "/lic.log", DateTime.Now.ToString("O") + ": " + msg + Environment.NewLine);
            }
            catch (ThreadAbortException) { throw; }
            catch { }
        }
    }
}
