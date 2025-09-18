#define NO_LIC_CHK
using Iva.AutoUpdate;
using System;
using System.IO;

namespace IvaDiag.DataModel
{
    public static class AppData
    {
        public const string AppName = "EV-Diag";
        static AppData()
        {
            const string AndrRoot = "/storage/emulated/0/Android/data/";
            const string IOSRoot = "/storage/emulated/0/Android/data/";

#if NO_LIC_CHK

            if (Directory.Exists(AndrRoot)) // Android
            {
                root = Path.GetFullPath(AndrRoot + "/" + AppName + "/AppData/");
            }
            else if (Directory.Exists(IOSRoot))
            {
                root = Path.GetFullPath(IOSRoot + "/" + AppName + "/AppData/");
            }
            else // windows
            {
                root = Path.GetFullPath(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
                        + "/" + AppName + "/AppData/");
            }
            if (!Directory.Exists(root))
                throw new Exception("Database not found @" + root);
            return;

#endif
            switch (AndrUpdater.GetLicStatus())
            {
                case LicStat.NoLicense:
                    throw new Exception("License not Available, Please contact support");
                case LicStat.ExpiredLicense:
                    throw new Exception("License Expired, Please contact support");
                case LicStat.ErrLicense:
                    throw new Exception("Licensing Error, Please contact support");
                case LicStat.TampLicense:
                    throw new Exception("Date Error, Please contact support");
                case LicStat.ValidLicense:
                case LicStat.ValidWarning:
                    if (Directory.Exists(AndrRoot)) // Android
                    {
                        root = Path.GetFullPath(AndrRoot + "/" + AppName + "/SimData/");
                    }
                    else if (Directory.Exists(IOSRoot))
                    {
                        root = Path.GetFullPath(IOSRoot + "/" + AppName + "/SimData/");
                    }
                    else // windows
                    {
                        root = Path.GetFullPath(
                                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
                                + "/" + AppName + "/SimData/");
                    }
                    if (!Directory.Exists(root))
                        throw new Exception("Database not found @" + root);
                    break;
            }
        }
        static string root = "><";
        public static string GetHWName()
        {
            try
            {
                return File.ReadAllText(root + "HW.cfg");
            }
            catch (FileNotFoundException) { }
            return "Demo";
        }

        public static string GetDiagRootFile()
        {
            return root + "DiagRoot.json";
        }
        public static string GetDiagRootFile(string r)
        {
            root = r;
            return root + "DiagRoot.json";
        }

        public static string GetDllRoot()
        {
            return root + "dlls";
        }

        internal static string GetECUJsonFile(string name)
        {
            return root + "ECUList/" + name + "/ecu.json";
        }

        internal static string GetVehImageFile(string imageFile)
        {
            return root + "VehicleList/Images/" + imageFile;
        }
        internal static string GetECUImageFile(string imageFile)
        {
            return root + "ECUList/" + imageFile + "/img.png";
        }
    }
}

