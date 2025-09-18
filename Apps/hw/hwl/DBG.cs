using System;
using System.IO;

public static class DBG
{
    static bool LogEnabled = false;
    static string LogFile;
    static object LogLock = new object();
    static DBG()
    {
        try
        {
            LogFile = @"c:\temp\app.log";
            LogEnabled = File.Exists(LogFile);
        }
        catch { }
    }
    public static int Halt = 0;
    public static Exception LastEx;
    public static void SetException(Exception ex)
    {
        LastEx = ex;
    }

    public static void LogEx(object module, Exception ex)
    {
        LastEx = ex;
        Log(module, ex.GetType().ToString() + ": " + ex.Message + ": " + ex.StackTrace);
    }

    public static void Log(object module, string format, params object[] args)
    {
        if (!LogEnabled) return;
        lock (LogLock)
        {
            try
            {
                var msg = DateTime.Now.ToString("O")
                    + ": " + module.GetType().ToString()
                    + ": " + string.Format(format, args)
                    + Environment.NewLine;
                File.AppendAllText(LogFile, msg);
            }
            catch { }
        }
    }
}