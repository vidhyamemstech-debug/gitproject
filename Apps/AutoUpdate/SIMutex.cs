using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;

public static class SIMutex
{
    private static SIMutexx _inst;
    private static List<SIMutexx> _list = new List<SIMutexx>();

    public static SIMutexx CreateNewMutex(string mutexName)
    {
        _inst = new SIMutexx(mutexName);
        _list.Add(_inst);
        return _inst;
    }

    public static bool IsMutexExisting(string mutexName)
    {
        try
        {
            var m = Mutex.OpenExisting("Global\\" + mutexName);
            try { m.ReleaseMutex(); }
            catch { }
            return true;
        }
        catch
        {
            return false;
        }
    }
    public static void Init(string fingerPrint = "")
    {
        if (_inst != null) return;
        _inst = new SIMutexx(fingerPrint);
    }

    public static void Release()
    {
        foreach (var m in _list)
            m.Dispose();
    }

    public static void Remove(string fingerPrint = "")
    {
        if (_inst == null) return;
        _inst.Dispose();
        _inst = null;
    }

    public static bool IsOtherInstanceRunning
    {
        get
        {
            if (_inst == null) _inst = new SIMutexx();
            return !_inst.IsNoOtherInstanceRunning;
        }
    }

    public class SIMutexx : IDisposable
    {
        private bool _disposed;
        private readonly bool _isNoOtherInstanceRunning;
        private readonly Mutex _singleInstanceMutex;
        public bool IsNoOtherInstanceRunning
        {
            get { return _isNoOtherInstanceRunning; }
        }

        public SIMutexx(string fingerPrint = "")
        {
            //var s = new MutexSecurity();
            //s.AddAccessRule(new MutexAccessRule(
            //    new SecurityIdentifier(WellKnownSidType.WorldSid, null),
            //    MutexRights.FullControl, AccessControlType.Allow));

            if (fingerPrint == "")
            {
                fingerPrint = Assembly.GetCallingAssembly().Location.Replace("\\", "");
                fingerPrint = fingerPrint.Replace(":", "");
            }
            _singleInstanceMutex = new Mutex(true, "Global\\" + fingerPrint,
                out _isNoOtherInstanceRunning);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public void Close()
        {
            ThrowIfDisposed();
            _singleInstanceMutex.Close();
        }

        private void Dispose(bool disposing)
        {
            if (_disposed) return;
            if (disposing) Close();
            _disposed = true;
        }

        public void ThrowIfDisposed()
        {
            if (!_disposed) return;
            throw new ObjectDisposedException(GetType().Name);
        }
    }
}