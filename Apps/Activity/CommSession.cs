using hwl;
using Iva.Diagroot;
using IvaDiag.DataModel;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace IvaDiag.Activity
{
    public static class ECUSession
    {
        static Dictionary<ECU, CommSession> _sessions = new Dictionary<ECU, CommSession>();
        public static IHwLayer _hw;
        public static void Init(IHwLayer hw) { _hw = hw; }
        public static CommSession GetSession(ECU ecu)
        {
            if (!_sessions.ContainsKey(ecu))
            {
                var s = new CommSession(ecu);
                s.Start(_hw);
                _sessions.Add(ecu, s);
            }
            return _sessions[ecu];
        }

        internal static void Close(ECU ecu)
        {
            _hw.Stop();
            if (_sessions.ContainsKey(ecu))
            {
                _sessions[ecu].Stop();
                _sessions.Remove(ecu);
            }
        }
    }

    public class CommSession
    {
        public IHwLayer Hw { get; private set; }
        public readonly ECU ECU;
        CancellationTokenSource ctsAbortMonitor = new CancellationTokenSource();
        CancellationToken ctAbortMonitor;
        public CommSession(ECU ecu)
        {
            ECU = ecu;
            ctAbortMonitor = ctsAbortMonitor.Token;
        }
        public void Start(IHwLayer hw)
        {
            Stop();
            Hw = hw;
            Hw.Begin(new HWConfig
            {
                Baudrate = ECU.Baudrate,
                ECUId = DiagElement.ParseInt(ECU.ECUId),
                TesterId = DiagElement.ParseInt(ECU.TesterId),
            });
            hwMonitor = new Thread(/*handled*/ProchwMonitor) { Name = "ProchwMonitor" };
            hwMonitor.Start();
        }

        public ECUResponse ExecService(Service s)
        {
            var r = Hw.GetECUResponse(new ECURequest(ECU.FF, s.Req));
            if (r != null)
            {
                switch (r.ErrType)
                {
                    case ECUResponse.ErrorType.NoErr:
                    case ECUResponse.ErrorType.HWErr:
                    case ECUResponse.ErrorType.NegativeResponse:
                        return r;
                }
            }
            Thread.Sleep(30);
            // retry 1
            r = Hw.GetECUResponse(new ECURequest(ECU.FF, s.Req));
            switch (r.ErrType)
            {
                case ECUResponse.ErrorType.NoErr:
                case ECUResponse.ErrorType.HWErr:
                case ECUResponse.ErrorType.NegativeResponse:
                case ECUResponse.ErrorType.InvalidResponse:
                    return r;
            }
            Thread.Sleep(50);
            // retry 2
            return Hw.GetECUResponse(new ECURequest(ECU.FF, s.Req));
        }

        Thread hwMonitor;
        public void Stop()
        {
            if (hwMonitor != null)
            {
                ctsAbortMonitor.Cancel();
                hwMonitor = null;
            }
        }

        IRoutine HandShakeRoutine = null;
        IRoutine GetHandShakeRoutine()
        {
            if (HandShakeRoutine == null)
            {
                var p = ECU.GetECU().GetCommParam(eCommParamType.HandShake);
                HandShakeRoutine = RoutineFactory.Get(ECU, p);
            }
            return HandShakeRoutine;
        }
        public Service GetHistService(int idx, string param)
        {
            var ecu = ECU.GetECU();
            var p = ecu.GetCommParam(eCommParamType.DTCHistory);
            if (p == null)
                throw new InvalidDataEntryException("Comparam not set for History DTC");
            var sers = p.Service.Split(',');
            if (idx >= sers.Length)
                return null;
            return Service.Get(ecu, sers[idx], param);
        }

        IRoutine StartCommRoutine = null;
        IRoutine GetStartCommRoutine()
        {
            if (StartCommRoutine == null)
            {
                var p = ECU.GetECU().GetCommParam(eCommParamType.StartComm);
                StartCommRoutine = RoutineFactory.Get(ECU, p);
            }
            return StartCommRoutine;
        }

        void ProchwMonitor()
        {
            int retry = 0;
            while (true)
            {
                try
                {
                    if (ctAbortMonitor.IsCancellationRequested) return;
                    if (!Hw.App2HW)
                    {
                        Task.Delay(Hw.StatusDelay_ms, ctAbortMonitor).Wait();
                        continue;
                    }

                    if (!Hw.HW2ECU)
                    {
                        var r = GetStartCommRoutine();
                        var res = r.ExecSync(this);
                        if (res)
                        {
                            Hw.HW2ECU = true;
                            retry = 5;
                            Task.Delay(ECU.Comm.HandShakeDelay, ctAbortMonitor).Wait();
                            continue;
                        }
                        Task.Delay(ECU.Comm.GetRetryDelay(), ctAbortMonitor).Wait();
                    }

                    if (ECU.Comm.HandShakeNeeded)
                    {
                        if (Hw.LastSent_ms > ECU.Comm.HandShakeDelay)
                        {
                            var r = GetHandShakeRoutine();
                            var res = r.ExecSync(this);
                            if (!res)
                            {
                                if (retry-- <= 0)
                                    Hw.HW2ECU = false;
                            }
                            else
                                retry = 3;
                        }
                    }
                    Task.Delay(ECU.Comm.HandShakeDelay, ctAbortMonitor).Wait();
                }
                catch (OperationCanceledException)
                {
                    Hw.HW2ECU = false;
                    return;
                }
                catch (InvalidDataEntryException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    Debug.Print(ex.Message);
                    Thread.Sleep(ECU.Comm.GetRetryDelay());
                }
            }
        }

        public string ReadSingle(cIdent ident)
        {
            if (!Hw.HW2ECU) return null;
            var r = RoutineFactory.Get(ECU, ident);
            if (r.ExecSync(this))
                return r.Resp.Result;
            return "";
        }
    }
}
