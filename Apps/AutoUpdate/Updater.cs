using Iva.Diagroot;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security;
using System.Text;
using System.Threading;

namespace Iva.AutoUpdate
{
    public class Lic : DiagElement
    {
        public string Name { get; set; }
        public string Password { get; set; }
        public string Company { get; set; }
        public string Location { get; set; }
        public string StartDate { get; set; }
        public bool Expired { get; set; }
        public string Duration { get; set; }
        public string OfflineDuration { get; set; }
        public DateTime ValidFrom { get { try { return DateTime.Parse(StartDate); } catch { return new DateTime(9999, 1, 1); } } }
        public DateTime LastRun;
        public DateTime ValidTill { get { int d = 0; int.TryParse(Duration, out d); return ValidFrom.AddDays(d); } }
        public DateTime OfflineTill { get { int d = 0; int.TryParse(OfflineDuration, out d); return LastRun.AddDays(d); } }
        internal bool IsValid = false;
        public const int PartsLen = 10;
        public const char Delim = '\t';
        internal bool Parse(string[] parts)
        {
            IsValid = false;
            if (parts.Length != PartsLen) return false;
            if (!DateTime.TryParse(parts[1], out LastRun)) return false;
            StartDate = parts[2];
            Duration = parts[3];
            OfflineDuration = parts[4];
            if (!DateTime.TryParse(parts[5], out var srvDate)) return false;
            ServerDate = srvDate;
            Name = parts[6];
            Company = parts[7];
            Location = parts[8];
            Password = parts[9];
            IsValid = true;
            return true;
        }

        internal string Serialize(string sno)
        {
            return sno
                + Delim + DateTime.Now.ToString("O")
                + Delim + StartDate
                + Delim + Duration
                + Delim + OfflineDuration
                + Delim + ServerDate.ToString("O")
                + Delim + Name
                + Delim + Company
                + Delim + Location
                + Delim + Password
                ;
        }
        public DateTime ServerDate { get; set; }
    }
    public class WebRespData : DiagElement { }
    public class WebResp : DiagElement
    {
        public string c { get; set; }
        public string d { get; set; }
        public string r { get; set; }
        public string o { get; set; }
    }
    public class WebLink
    {
        BlCfg cfg;
        static string id;
        static string hid = "";
        public WebLink(BlCfg cfg)
        {
            this.cfg = cfg;
            if (hid == "")
                hid = HD.GetIntSno();
        }
        public WebResp Resp;
        public Lic GetLic(string p)
        {
            try
            {
                id = "AIBPC" + Hash.GetHash(Encoding.ASCII.GetBytes(hid + p));
                Resp = Get("lic", p);
                if (Resp == null) return null;
                var r = new Lic();
                r.IsValid = true;
                r.Expired = true;
                r.ServerDate = ParseDate(Resp.d).ToLocalTime();
                if (Resp.o == "") return r;
                r.ParseJson(null, Encoding.ASCII.GetString(Crypt.B64Dec(Resp.o)));
                return r;
            }
            catch (ThreadAbortException) { throw; }
            catch { return null; }
        }
        DateTime ParseDate(string d)
        {
            var p = d.Split(',');
            var r = new DateTime(
                year: int.Parse(p[0]),
                month: int.Parse(p[1]),
                day: int.Parse(p[2]),
                hour: int.Parse(p[3]),
                minute: int.Parse(p[4]),
                second: int.Parse(p[5])
                );
            return r.AddSeconds(int.Parse(p[6]));
        }
        public byte[] GetFile(string f)
        {
            Resp = Get("gf", f);
            if (Resp == null) return null;
            if (Resp.o == "") return null;
            var r = Crypt.B64Dec(Resp.o, 0x55);
            return r;
        }
        public WebResp Get(string cmd, string p)
        {
            try
            {
                var s = "{\"c\":\"" + cmd + "\"";
                s += ",\"id\":\"" + id + "\"";
                s += ",\"p\":\"" + p + "\"";
                s += "}";
                var c = Crypt.B64Enc(Encoding.ASCII.GetBytes(s));
                var cli = new WebClient { Credentials = cfg.Cred };
                var v = cfg.BaseURL;
                cli.Headers.Add("Content-Type:application/x-www-form-urlencoded");
                var rr = cli.UploadString(v, "POST", "c=" + c);
                var bb = Crypt.B64Dec(rr);
                var j = Encoding.ASCII.GetString(bb);
                var r = new WebResp();
                r.ParseJson(null, j);
                return r;
            }
            catch (Exception ex)
            {
                Debug.Print(ex.Message);
                return null;
            }

        }

        public void DownloadFile(string srv, string loc)
        {
            var r = GetFile(srv);
            if (r == null) throw new ExecutionEngineException();
            File.WriteAllBytes(loc, r);
            if (File.Exists(loc))
            {
                var file = new FileStream(loc, FileMode.Open, FileAccess.Read);
                file.Close();
            }
        }
    }
    public class AndrUpdater : xUpdater
    {
        public Lic LocalLic;
        public WebLink WL;
        string userParam;
        public void ReloadLic()
        {
            var l = WL.GetLic(userParam);
            if (l == null) return;
            SrvLic = l;
            LocalLic = l;
            SettingsManager.Default.SaveSetting("locLic", Crypt.B64Enc(Encoding.ASCII.GetBytes(LocalLic.ToString())));
        }
        public AndrUpdater(BlCfg cfg)
        {
            Cfg = cfg;
            Load();
        }
        public override Result CheckUpdate(Action<Exception> showErr)
        {
            if (!LoadVer())
                return Result.NotReachable;

            var lv = Cfg.LocalPath + "/ver.json";
            if (!File.Exists(lv))
                return Result.NewVersion;

            locVer = new VerJson(lv, null);
            LocalVersion = locVer.Ver;

            if (ServerVersion == LocalVersion)
                return Result.SameVersion;
            return Result.NewVersion;
        }
        void Load(Func<string, int, bool> cb = null)
        {
            var lv = Cfg.LocalPath + "/ver.json";
            if (File.Exists(lv))
            {
                locVer = new VerJson(lv, null);
                LocalVersion = locVer.Ver;
            }

            WL = new WebLink(Cfg);
            var upd = SettingsManager.Default.GetSetting("LastUpdate", "");

            if (upd == "")
            {
                SrvLic = WL.GetLic(userParam);
                LocalLic = SrvLic;
                if (LocalLic != null && !LocalLic.Expired)
                {
                    SettingsManager.Default.SaveSetting("locLic", Crypt.B64Enc(Encoding.ASCII.GetBytes(LocalLic.ToString())));
                    return;
                }
            }
            var loc = SettingsManager.Default.GetSetting("locLic", "");
            var ll = Encoding.ASCII.GetString(Crypt.B64Dec(loc));
            if (ll.StartsWith("{"))
            {
                LocalLic = new Lic();
                LocalLic.ParseJson(null, ll);
                LocalLic.IsValid = true;
            }
            else
            {
                SrvLic = WL.GetLic(userParam);
                LocalLic = SrvLic;
                if (LocalLic == null)
                {
                    LocalLic = new Lic();
                    LocalLic.IsValid = false;
                    LzyLoad();
                    return;
                }
                SettingsManager.Default.SaveSetting("locLic", Crypt.B64Enc(Encoding.ASCII.GetBytes(LocalLic.ToString())));
                Wait4Server.Set();
                return;
            }

            if (SrvLic == null)
                LzyLoad();
        }

        public AndrUpdater() : this("aibond,demo," + Environment.MachineName + "," + Environment.UserName) { }
        private AndrUpdater(string userParam, Func<string, int, bool> cb = null)
        {
            this.userParam = userParam;
            Cfg = new BlCfg()
            {
                BaseURL = "http://ivatechnos.in/al/Aibond/do",
                LocalPath = Path.GetFullPath(Assembly.GetEntryAssembly().Location + "//..")
            };
            Load(cb);
        }
        internal override void Start(Action<int> prog,
            Func<string, bool> conf,
            Action<Exception> showErr,
            Action<bool> res)
        {
            new Thread(() =>
            {
                Update((msg, p) =>
                {
                    if (p >= 0 && p <= 100)
                    {
                        prog(p);
                        return true;
                    }
                    if (p == 101)
                    {
                        res(true);
                        return true;
                    }
                    if (p == -1)
                    {
                        res(false);
                        return true;
                    }
                    if (p == -2)
                    {
                        return conf(msg);
                    }
                    return false;
                });
            })
            { Name = "UpdateProc" }.Start();
        }
        public AutoResetEvent Wait4Server = new AutoResetEvent(false);
        public void Update(Func<string, int, bool> cb)
        {
            if (!LoadVer())
            {
                cb?.Invoke("Not able to get version from server", -1);
                return;
            }
            var res = WL.GetFile(srvVer.Dir + "/index.json");
            if (res == null)
            {
                cb?.Invoke("Not able to get index from server", -1);
                return;
            }

            var r = CRYPT.Dec(res);
            var ss = (r == null) ? Encoding.ASCII.GetString(res) : Encoding.ASCII.GetString(r);

            srvList = new FilesList("", ss);
            if (!srvList.IsValid)
            {
                cb?.Invoke("Invalid index from server", -1);
                return;
            }

            var ll = Cfg.LocalPath + "/index.json";

            locList = new FilesList(ll, null);
            if ((locVer != null && locVer.IsValid) && locList.IsValid)
                LocalVersion = locVer.Ver;

            for (int i = 0; i < srvList.Files.Length; i++)
            {
                var s = srvList.Files[i];
                if (!locList.CheckHash(Cfg.LocalPath, s))
                {
                    int retry = 5;
                    while (true)
                    {
                        try
                        {
                            var srv = srvVer.Dir + "/" + s.Name;
                            var jsonx = s.Name.EndsWith(".jsonx");
                            var sName = jsonx ? s.Name.Substring(0, s.Name.Length - 6) : s.Name;
                            var loc = Cfg.LocalPath + "/" + sName;
                            if (sName == "Newtonsoft.Json.dll")
                            {
                                if (Debugger.IsAttached)
                                    break;
                                loc += ".new";
                            }
                            if (sName == "ECUDiagAutoUpdate.exe")
                            {
                                if (Debugger.IsAttached)
                                    break;
                                loc += ".exe";
                            }
                            var dir = Path.GetDirectoryName(loc);
                            if (!Directory.Exists(dir))
                                Directory.CreateDirectory(dir);
                            WL.DownloadFile(srv, loc);
                            if (jsonx)
                                CRYPT.Dec2(loc);
                            break;
                        }
                        catch (Exception ex)
                        {
                            DBG.LogEx(this, ex);
                        }
                        if (--retry <= 0)
                        {
                            if (cb == null)
                                break;
                            if (cb("Error downloading, Do you want to retry", -2))
                                retry = 5;
                            else
                            {
                                cb("Downloading Aborted", -1);
                                return;
                            }
                        }
                    }
                }
                cb?.Invoke("Downloading", 100 * (i + 1) / srvList.Files.Length);
            }
            File.WriteAllText(Cfg.LocalPath + "/ver.json", srvVer.ToString());
            File.WriteAllBytes(Cfg.LocalPath + "/index.json", CRYPT.Enc(srvList.ToString()));
            LocalVersion = ServerVersion;
            cb?.Invoke("Download success", 101);
            SettingsManager.Default.SaveSetting("LastUpdate", DateTime.Now.ToString("O"));
        }
        private bool LoadVer()
        {
            var res = WL.GetFile("ver.json");
            if (res == null)
            {
                return false;
            }
            srvVer = new VerJson(null, Encoding.ASCII.GetString(res));
            ServerVersion = srvVer.Ver;
            return true;
        }
        static bool lazyLoaded = false;
        void LzyLoad()
        {
            if (lazyLoaded) return;
            lazyLoaded = true;
            new Thread(() =>
            {
                while (true)
                {
                    SrvLic = WL.GetLic(userParam);
                    if (SrvLic == null)
                    {
                        Thread.Sleep(1000);
                        continue;
                    }
                    if (!SrvLic.IsValid)
                    {
                        Thread.Sleep(1000);
                        continue;
                    }
                    LocalLic = SrvLic;
                    SettingsManager.Default.SaveSetting("locLic", Crypt.B64Enc(Encoding.ASCII.GetBytes(LocalLic.ToString())));

                    LoadVer();
                    Wait4Server.Set();
                    return;
                }
            })
            { Name = "SrvLicProc" }.Start();
        }
    }
    public class xUpdater
    {
        public BlCfg Cfg;
        public static Lic SrvLic;

        protected VerJson srvVer;
        protected FilesList srvList;
        protected FilesList locList;
        WebClient cli = null;
        protected xUpdater() { }
        protected xUpdater(BlCfg cfg)
        {
            this.Cfg = cfg;
            //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11;
            //const SslProtocols _Tls12 = (SslProtocols)0x00000C00;
            //const SecurityProtocolType Tls12 = (SecurityProtocolType)_Tls12;
            //ServicePointManager.SecurityProtocol = Tls12;
            var lv = cfg.LocalPath + "/ver.json";
            locVer = new VerJson(lv, null);
            LocalVersion = locVer.Ver;
            //BlCfg.LicLog("Updater Load success");
        }
        protected VerJson locVer;
        public string LocalVersion { get; internal set; }
        public string ServerVersion { get; internal set; }
        public bool LoadSrvLic(string key)
        {
            //BlCfg.LicLog("inside LoadSrvLic");
            cli?.Dispose();
            cli = new WebClient { Credentials = Cfg.Cred };
            try
            {
                //BlCfg.LicLog("download: " + Cfg.BaseURL + "/lic/" + key);
                var v = Cfg.BaseURL + "/lic/" + key;
                //v = "http://ivatechnos.com/fm/userfiles/dtvs/apps/dtvsdiag/aldemo/lic/114777DF686EE322021EC95C144ABCAF";
                var res = cli.DownloadString(v);
                //BlCfg.LicLog("download: Success");
                var srvDate = cli.ResponseHeaders.Get("date");
                SrvLic = new Lic();
                SrvLic.ServerDate = DateTime.Parse(srvDate);
                SrvLic.ParseJson("", res);
                //BlCfg.LicLog("Parse: Success");
                return true;
            }
            //catch (WebException)
            //{
            //    //if (ex.Status == WebExceptionStatus.ProtocolError)
            //    //{
            //    //}
            //    return false;
            //}
            catch (ThreadAbortException)
            {
                throw;
            }
            catch (Exception ex)
            {
                BlCfg.LicLog("WebClient Err: " + ex.Message);
            }
            return false;
        }
        static LicStat _LicStatus = LicStat.NoInit;
        public static LicStat GetLicStatus()
        {
            //get
            //{
            if (_LicStatus == LicStat.NoInit)
            {
                _LicStatus = LicStat.Reading;
                _LicStatus = LoadLic();
            }
            return _LicStatus;
            //}
        }

        static LicStat LoadSrvLicProc(bool async)
        {
            if (async)
            {
                new Thread(() => { LoadSrvLicProc(false); })
                { Name = "LoadSrvLicProc" }.Start();
                return LicStat.ValidLicense;
            }
            try
            {
                //BlCfg.LicLog("in LoadSrvLicProc");
                var sno = HD.GetIntSno();
                var upd = new AndrUpdater();
                if (!upd.LoadSrvLic(sno))
                {
                    //BlCfg.LicLog("upd.LoadSrvLic");
                    if (GetLocalLic().IsValid)
                    {
                        //BlCfg.LicLog("LocalLic ok");
                        SettingsManager.Default.SaveSetting("Active", HD.Enc(GetLocalLic().Serialize(sno)));
                    }
                    return LicStat.ErrLicense;
                }
                var srvLic = xUpdater.SrvLic;
                var today = DateTime.Today;
                if ((Math.Abs((today - srvLic.ServerDate.Date).Days) > 1)
                    //|| (today.Year < 2020)
                    )
                {
                    BlCfg.LicLog("TampLicense check: " + DateTime.Now.ToString("O") + "<" + srvLic.ServerDate.ToString("O"));
                    return LicStat.TampLicense;
                }

                SettingsManager.Default.SaveSetting("Active", HD.Enc(srvLic.Serialize(sno)));
                if (srvLic.ValidFrom > DateTime.Now)
                {
                    BlCfg.LicLog("SrvLic.ValidFrom check: " + DateTime.Now.ToString("O") + ">" + srvLic.ValidFrom.ToString("O"));
                    return LicStat.NoLicense;
                }
                if (srvLic.ValidFrom > srvLic.ServerDate)
                {
                    BlCfg.LicLog("SrvLic.ValidFrom check2: " + srvLic.ValidFrom.ToString("O") + ">" + srvLic.ValidFrom.ToString("O"));
                    return LicStat.NoLicense;
                }
                if (srvLic.ValidTill < DateTime.Now)
                {
                    BlCfg.LicLog("SrvLic.ValidTill check: " + srvLic.ValidTill.ToString("O") + "<" + DateTime.Now.ToString("O"));
                    return LicStat.ExpiredLicense;
                }
                slocalLic = srvLic;
                return LicStat.ValidLicense;
            }
            catch (ThreadAbortException) { throw; }
            catch (Exception ex)
            {
                BlCfg.LicLog("exp: " + ex.Message);
            }
            return LicStat.ErrLicense;
        }

        static Lic slocalLic;
        public static Lic GetLocalLic()
        {
            if (slocalLic == null)
                slocalLic = new Lic();
            return slocalLic;
        }
        static LicStat LoadLic()
        {
            var l = new AndrUpdater();
            if (!l.LocalLic.IsValid) return LicStat.ErrLicense;
            else if (l.LocalLic.Expired) return LicStat.ExpiredLicense;
            return LicStat.ValidLicense;
        }
        static LicStat xLoadLic()
        {
            while (true)
            {
                try
                {
                    var p = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "/lic.key";
                    var sno = HD.GetIntSno();
                    try { File.WriteAllText(p, sno); } catch { }

                    var locVal = SettingsManager.Default.GetSetting("Active", "");
                    if (locVal == "") break;

                    locVal = HD.Dec(locVal);
                    var parts = locVal.Split(Lic.Delim);
                    if (parts.Length != Lic.PartsLen)
                    {
                        BlCfg.LicLog("Split failed: " + locVal);
                        break;
                    }
                    if (sno != parts[0])
                    {
                        BlCfg.LicLog("SerNo check failed: '" + sno + "' <> " + locVal);
                        break;
                    }
                    if (!GetLocalLic().Parse(parts))
                    {
                        BlCfg.LicLog("Parse failed: " + locVal);
                        break;
                    }
                    if (DateTime.Now < GetLocalLic().LastRun)
                    {
                        BlCfg.LicLog("Date Reverse: " + DateTime.Now.ToString("O") + " < " + GetLocalLic().LastRun.ToString("O"));
                        break;
                    }
                    if (DateTime.Now < GetLocalLic().ValidFrom)
                    {
                        BlCfg.LicLog("ValidFrom check: " + DateTime.Now.ToString("O") + " < " + GetLocalLic().ValidFrom.ToString("O"));
                        break;
                    }
                    if (DateTime.Now > GetLocalLic().ValidTill)
                    {
                        BlCfg.LicLog("ValidTill check: " + DateTime.Now.ToString("O") + " > " + GetLocalLic().ValidTill.ToString("O"));
                        break;
                    }
                    if ((GetLocalLic().ServerDate - DateTime.Now).TotalDays > 1)
                    {
                        BlCfg.LicLog("ServerDate check: " + DateTime.Now.ToString("O") + " < " + GetLocalLic().ServerDate.ToString("O"));
                        break;
                    }
                    if ((GetLocalLic().ValidTill - DateTime.Now).TotalDays < BlCfg.WarningDays)
                    {
                        LoadSrvLicProc(true);
                        return LicStat.ValidWarning;
                    }
                    if (DateTime.Now <= GetLocalLic().OfflineTill)
                    {
                        LoadSrvLicProc(true);
                        return LicStat.ValidLicense;
                    }
                    BlCfg.LicLog("OfflineTill check: " + DateTime.Now.ToString("O") + " > " + GetLocalLic().OfflineTill.ToString("O"));
                    break;
                }
                catch (Exception ex)
                {
                    BlCfg.LicLog("ex: " + ex.Message);
                    break;
                }
            }
            return LoadSrvLicProc(false);
        }

        public virtual Result CheckUpdate(Action<Exception> showErr)
        {
            LocalVersion = "NA";
            ServerVersion = "NA";

            var ll = Cfg.LocalPath + "/index.json";

            locList = new FilesList(ll, null);
            if (locVer.IsValid && locList.IsValid)
                LocalVersion = locVer.Ver;
            if (cli != null) cli.Dispose();

            cli = new WebClient { Credentials = Cfg.Cred };
            try
            {
                var res = cli.DownloadString(Cfg.BaseURL + "ver.json");
                //var res = cli.DownloadString(Cfg.BaseURL + "ver.json");
                srvVer = new VerJson(null, res);
                if (!srvVer.IsValid)
                    return Result.Invalid;
                var s = cli.DownloadData(Cfg.BaseURL + srvVer.Dir + "/index.json");
                var r = CRYPT.Dec(s);
                res = (r == null) ? Encoding.ASCII.GetString(s) : Encoding.ASCII.GetString(r);

                srvList = new FilesList("", res);
                if (!srvList.IsValid)
                    return Result.Invalid;
                ServerVersion = srvVer.Ver;

                return (ServerVersion == LocalVersion) ? Result.SameVersion : Result.NewVersion;
            }
            catch (Exception ex)
            {
                showErr?.Invoke(ex);
            }
            return Result.NotReachable;
        }

        internal virtual void Start(
            Action<int> prog,
            Func<string, bool> conf,
            Action<Exception> showErr,
            Action<bool> res)
        {
            new Thread(() =>
            {
                var ret = Startx(prog, conf, showErr);
                res(ret);
            })
            { Name = "Updater" }.Start();
        }

        bool Startx(Action<int> prog, Func<string, bool> conf, Action<Exception> showErr)
        {
            Result res;
            while (true)
            {
                res = CheckUpdate(showErr);
                if (res == Result.Invalid || res == Result.NotReachable)
                {
                    if (conf == null) break;
                    if (conf("Could not get details from Server, Do you want to retry"))
                        continue;
                }
                break;
            }

            if (res == Result.SameVersion)
            {
                if (!conf("Do you still want to download the same version"))
                    return false;
            }

            for (int i = 0; i < srvList.Files.Length; i++)
            {
                var s = srvList.Files[i];
                if (!locList.CheckHash(Cfg.LocalPath, s))
                {
                    int retry = 5;
                    while (true)
                    {
                        try
                        {
                            var srv = Cfg.BaseURL + srvVer.Dir + "/" + s.Name;
                            var jsonx = s.Name.EndsWith(".jsonx");
                            var sName = jsonx ? s.Name.Substring(0, s.Name.Length - 6) : s.Name;
                            var loc = Cfg.LocalPath + "/" + sName;
                            if (sName == "Newtonsoft.Json.dll")
                            {
                                if (Debugger.IsAttached)
                                    break;
                                loc += ".new";
                            }
                            if (sName == "EOLDiagAutoUpdate.exe")
                            {
                                if (Debugger.IsAttached)
                                    break;
                                loc += ".exe";
                            }
                            var dir = Path.GetDirectoryName(loc);
                            if (!Directory.Exists(dir))
                                Directory.CreateDirectory(dir);
                            cli.DownloadFile(srv, loc);
                            if (jsonx)
                                CRYPT.Dec2(loc);
                            break;
                        }
                        catch (Exception ex)
                        {
                            DBG.LogEx(this, ex);
                        }
                        if (--retry <= 0)
                        {
                            if (!conf("Error downloading file: " + s.Name + ", Do you want to retry"))
                                break;
                        }
                    }
                }
                prog?.Invoke(100 * (i + 1) / srvList.Files.Length);
            }
            File.WriteAllText(Cfg.LocalPath + "/ver.json", srvVer.ToString());
            File.WriteAllBytes(Cfg.LocalPath + "/index.json", CRYPT.Enc(srvList.ToString()));
            LocalVersion = ServerVersion;
            return true;
        }
    }
    public enum LicStat
    {
        NoInit,
        Reading,
        NoLicense,
        ErrLicense,
        ExpiredLicense,
        ValidLicense,
        ValidWarning,
        TampLicense,
    }
    public enum Result
    {
        NotReachable,
        SameVersion,
        NewVersion,
        Invalid
    }

    internal class Crypt
    {
        private readonly byte[] _e;
        private readonly byte[] _d;
        private readonly byte _s;

        class CryptException : Exception
        {

        }

        internal Crypt(int k1, int k2)
        {
            try
            {
                _s = (byte)(k2 & 0xff);
                switch (((UInt16)k1) % 4)
                {
                    case 0:
                        //                0x00  0x01  0x02  0x03  0x04  0x05  0x06  0x07  0x08  0x09  0x0A  0x0B  0x0C  0x0D  0x0E  0x0F 
                        _e = new byte[] { 0x03, 0x0A, 0x09, 0x0C, 0x07, 0x01, 0x0E, 0x0D, 0x05, 0x0B, 0x00, 0x0F, 0x04, 0x08, 0x02, 0x06 };
                        _d = new byte[] { 0x0A, 0x05, 0x0E, 0x00, 0x0C, 0x08, 0x0F, 0x04, 0x0D, 0x02, 0x01, 0x09, 0x03, 0x07, 0x06, 0x0B };
                        break;

                    case 1:
                        //                0x00  0x01  0x02  0x03  0x04  0x05  0x06  0x07  0x08  0x09  0x0A  0x0B  0x0C  0x0D  0x0E  0x0F 
                        _e = new byte[] { 0x07, 0x0D, 0x05, 0x01, 0x09, 0x00, 0x0C, 0x0E, 0x06, 0x0B, 0x03, 0x0F, 0x04, 0x08, 0x02, 0x0A };
                        _d = new byte[] { 0x05, 0x03, 0x0E, 0x0A, 0x0C, 0x02, 0x08, 0x00, 0x0D, 0x04, 0x0F, 0x09, 0x06, 0x01, 0x07, 0x0B };
                        break;

                    case 2:
                        //                0x00  0x01  0x02  0x03  0x04  0x05  0x06  0x07  0x08  0x09  0x0A  0x0B  0x0C  0x0D  0x0E  0x0F 
                        _e = new byte[] { 0x08, 0x0C, 0x0B, 0x0A, 0x01, 0x06, 0x0F, 0x02, 0x0E, 0x0D, 0x07, 0x03, 0x05, 0x00, 0x09, 0x04 };
                        _d = new byte[] { 0x0D, 0x04, 0x07, 0x0B, 0x0F, 0x0C, 0x05, 0x0A, 0x00, 0x0E, 0x03, 0x02, 0x01, 0x09, 0x08, 0x06 };
                        break;

                    default:
                        //                0x00  0x01  0x02  0x03  0x04  0x05  0x06  0x07  0x08  0x09  0x0A  0x0B  0x0C  0x0D  0x0E  0x0F 
                        _e = new byte[] { 0x0C, 0x02, 0x07, 0x01, 0x08, 0x09, 0x03, 0x0B, 0x0A, 0x00, 0x0F, 0x05, 0x0E, 0x04, 0x06, 0x0D };
                        _d = new byte[] { 0x09, 0x03, 0x01, 0x06, 0x0D, 0x0B, 0x0E, 0x02, 0x04, 0x05, 0x08, 0x07, 0x00, 0x0F, 0x0C, 0x0A };
                        break;
                }
            }
            catch { throw new CryptException(); }
        }

        //private const string KeyStr = "TheQuickBrownF+xJ1mps4v32LazyD5gtHEqUICKbROWNf6Xj7MPS8V/9lAZYd0G=";
        //private static string KeyStr = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/=";
        private const string KeyStr = "TheQuickBrownF,xJ1mps4v32LazyD5gtHEqUICKbROWNf6Xj7MPS8V$9lAZYd0G.";

        public static string B64Enc(byte[] bytes, int salt = 0)
        {
            try
            {
                var output = "";
                int chr1, chr2, chr3, enc1, enc2, enc3, enc4;
                var i = 0;
                if (salt == 0)
                    salt = new Random().Next(0x11, 0x77);
                if (bytes[0] != 0x7B)
                    throw new CryptException();
                while (i < bytes.Length)
                {
                    chr1 = salt ^ bytes[i++];
                    chr2 = i < bytes.Length ? salt ^ bytes[i++] : 0x10000;
                    chr3 = i < bytes.Length ? salt ^ bytes[i++] : 0x10000;

                    enc1 = (chr1 >> 2) & 0x3f;
                    enc2 = ((chr1 << 4) & 0x30) | ((chr2 >> 4) & 0x0f);
                    enc3 = ((chr2 << 2) & 0x3c) | ((chr3 >> 6) & 0x03);
                    enc4 = chr3 & 0x3f;

                    if (chr2 == 0x10000)
                    {
                        enc2 &= 0xff;
                        enc3 = enc4 = 64;
                    }
                    else if (chr3 == 0x10000)
                    {
                        enc3 &= 0xff;
                        enc4 = 64;
                    }
                    output += string.Concat(
                        KeyStr[enc1],
                        KeyStr[enc2],
                        KeyStr[enc3],
                        KeyStr[enc4]
                        );
                }
                return output;
            }
            catch { throw new CryptException(); }
        }

        public static byte[] B64Dec(string input, int salt = 0)
        {
            try
            {
                var output = new List<byte>();
                int chr1, chr2, chr3;
                int enc1, enc2, enc3, enc4;
                var i = 0;

                if (input.Length < 4) return output.ToArray();
                //input = input.replace(/[^A-Za-z0-9\+\/\=]/g, "");
                while (i < input.Length)
                {
                    enc1 = KeyStr.IndexOf(input[i++]);
                    enc2 = KeyStr.IndexOf(input[i++]);
                    enc3 = KeyStr.IndexOf(input[i++]);
                    enc4 = KeyStr.IndexOf(input[i++]);
                    var chr = ((enc1 << 2) & 0xfc) | ((enc2 >> 4) & 0x03);
                    if (i == 4 && salt == 0)
                        salt = chr ^ 0x7B;
                    chr1 = salt ^ chr;
                    chr2 = salt ^ (((enc2 << 4) & 0xf0) | ((enc3 >> 2) & 0x0f));
                    chr3 = salt ^ (((enc3 << 6) & 0xc0) | (enc4 & 0x3f));

                    output.Add((byte)chr1);

                    if (enc3 != 64)
                    {
                        output.Add((byte)chr2);
                    }
                    if (enc4 != 64)
                    {
                        output.Add((byte)chr3);
                    }
                }
                return output.ToArray();
            }
            catch { throw new CryptException(); }
        }

        internal static string B2S(byte[] b)
        {
            try
            {
                return new UTF8Encoding().GetString(b);
            }
            catch { throw new CryptException(); }
        }

        internal static byte[] S2B(string s)
        {
            try
            {
                return new UTF8Encoding().GetBytes(s);
            }
            catch { throw new CryptException(); }
        }

        internal string Enc(string data)
        {
            try
            {
                var bytes = S2B(data);
                var block = Enc(bytes);
                return B64Enc(block);
            }
            catch { throw new CryptException(); }
        }

        internal byte[] Enc(byte[] bytes)
        {
            try
            {
                var ret = new byte[bytes.Length + 1];
                var s = (byte)(new Random().Next(0, 255) ^ 0x55);
                ret[0] = s;
                for (int i = 0; i < bytes.Length; i++)
                {
                    var b = (byte)(bytes[i] ^ s);
                    ret[i + 1] = Enc(b);
                }
                return ret;
            }
            catch { throw new CryptException(); }
        }

        private byte Enc(byte b)
        {
            try
            {
                int nh = (b >> 4) & 0x0f;
                int nl = b & 0x0f;
                nh = (nh + _s) % 16;
                nl = (nl + _s) % 16;
                nh = _e[nh];
                nl = _e[nl];
                int ret = nh << 4 | nl;
                return (byte)ret;
            }
            catch { throw new CryptException(); }
        }

        internal string Enc2Str(byte[] data)
        {
            try
            {
                var bytes = Enc(data);
                return B2S(bytes);
            }
            catch { throw new CryptException(); }
        }

        private byte Dec(byte b)
        {
            try
            {
                int nh = (b >> 4) & 0x0f;
                int nl = b & 0x0f;
                nh = _d[nh];
                nl = _d[nl];
                nh = (nh - _s) % 16;
                nl = (nl - _s) % 16;
                if (nh < 0) nh += 16;
                if (nl < 0) nl += 16;
                int ret = nh << 4 | nl;
                return (byte)ret;
            }
            catch { throw new CryptException(); }
        }

        internal byte[] Dec(byte[] bytes)
        {
            try
            {
                var ret = new byte[bytes.Length - 1];
                var s = bytes[0];
                for (int i = 1; i < bytes.Length; i++)
                {
                    var b = Dec(bytes[i]);
                    ret[i - 1] = (byte)(b ^ s);
                }
                return ret;
            }
            catch { throw new CryptException(); }
        }

        internal byte[] Dec2Bytes(string data)
        {
            try
            {
                var bytes = B64Dec(data);
                return Dec(bytes);
            }
            catch
            {
                throw new CryptException();
            }
        }

        internal string Dec2Str(byte[] data)
        {
            try
            {
                var bytes = B64Dec(B2S(data));
                return B2S(Dec(bytes));
            }
            catch { throw new CryptException(); }
        }

        internal string Dec(string data)
        {
            try
            {
                var bytes = B64Dec(data);

                return B2S(Dec(bytes));
            }
            catch { throw new CryptException(); }
        }

        private static void TestBytes()
        {
            var inp = new byte[256];
            for (int i = 0; i < 256; i++)
                inp[i] = (byte)i;
            for (int k1 = 0; k1 < 10; k1++)
                for (int k2 = 0; k2 < 20; k2++)
                {
                    var x = new Crypt(k1, k2).Enc(inp);
                    var y = new Crypt(k1, k2).Dec(x);
                    for (int i = 0; i < 256; i++)
                        Debug.Assert(inp[i] == y[i]);
                }
        }

        private static void TestString(string inps)
        {
            var b64 = new Crypt(12, 56).Enc(inps);
            var d1 = new Crypt(12, 56).Dec(b64);
            var d2 = new Crypt(11, 56).Dec(b64);
            var d3 = new Crypt(12, 55).Dec(b64);
            Debug.Assert(inps == d1);
            Debug.Assert(inps != d2);
            Debug.Assert(inps != d3);
        }

        internal static void Test()
        {
            TestBytes();
            for (int i = 0; i < 100; i++)
            {
                TestString("The quick brown fox jumps over lazy dog 1234567" + i);
                TestString("The quick brown fox jumps over lazy dog 12345678" + i);
                TestString("The quick brown fox jumps over lazy dog 123456789" + i);
                TestString("The quick brown fox jumps over lazy dog 1234567890" + i);
            }
        }

        internal static SecureString S2Ss(string plain)
        {
            var ret = new SecureString();
            foreach (var c in plain)
                ret.AppendChar(c);
            return ret;
        }

        public static UInt16 GetCS16(byte[] bb)
        {
            int cs = 0;
            foreach (var b in bb)
                cs += (b ^ 0x55);
            return (UInt16)(cs & 0xffff);
        }


        public static byte[] GenKey(byte[] b)
        {
            var ret = new byte[16];
            for (int i = 0; i < 16; i++)
            {
                int c = b[i];
                c ^= i ^ 0x25;
                ret[i] = (byte)c;
            }
            return ret;
        }
    }

}
