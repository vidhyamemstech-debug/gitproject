using IvaDiag.Sim;
using System;
using System.Threading;

namespace hwl
{
    public enum CommIterface
    {
        CAN,
        KLine
    }
    public class HWConfig
    {
        public string DevId = "*";
        public string Baudrate;
        public long ECUId;
        public long TesterId;
        public CommIterface Iface;
    }
    public abstract class IHwLayer
    {
        protected bool _App2HW;
        public bool App2HW
        {
            set
            {
                if (_App2HW != value)
                {
                    _App2HW = value;
                    if (value == false)
                        _HW2ECU = false;
                    ConnectionChanged?.Invoke(this);
                }
            }
            get { return _App2HW; }
        }
        public string Version = "NA";
        bool _HW2ECU;
        public int StatusDelay_ms = 100;

        public bool HW2ECU
        {
            set
            {
                if (_HW2ECU != value)
                {
                    _HW2ECU = value;
                    ConnectionChanged?.BeginInvoke(this, null, null);
                }
            }
            get { return _HW2ECU; }
        }
        public bool CfgDone = false;
        public AutoResetEvent CfgDoneEvent = new AutoResetEvent(false);
        public abstract void Begin(HWConfig cfg);

        public abstract ECUResponse GetECUResponse(ECURequest r);

        public event ConnectionChangedHandler ConnectionChanged;
        protected void InvokeConnectionChanged()
        {
            ConnectionChanged?.Invoke(this);
        }

        public Action<string> OnLog;
        protected void _OnLog(string m)
        {
            OnLog?.Invoke(m);
        }

        public abstract void Stop();

        public virtual string[] GetSrvList()
        {
            return null;
        }
        public abstract int LastSent_ms { get; }
    }

    public delegate void ConnectionChangedHandler(IHwLayer src);

    public class HwSim : IHwLayer
    {
        DemoSim _sim = new DemoSim();
        DateTime lastTs;
        public override int LastSent_ms
        {
            get
            {
                return (int)((DateTime.Now - lastTs).TotalMilliseconds);
            }
        }
        public override ECUResponse GetECUResponse(ECURequest r)
        {
            try
            {
                var res = _sim.GetResponse(r.GetReq());
                var ret = r.FF.GetResponse(res);
                if (ret.ErrType != ECUResponse.ErrorType.HWErr && ret.ErrType != ECUResponse.ErrorType.Timeout)
                    lastTs = DateTime.Now;
                return ret;
            }
            catch (Exception ex)
            {
                DBG.LogEx(this, ex);
            }
            return new ECUResponse { IsPositive = false, ErrType = ECUResponse.ErrorType.HWErr };
        }
        public override void Stop()
        {
            _sim.Stop();
        }
        public override void Begin(HWConfig cfg)
        {
            Version = "1.1";
            new Thread(/*handled*/() =>
            {
                Thread.Sleep(1000);
                App2HW = true;
                _sim.KLine = cfg.Baudrate.StartsWith("KL");
                CfgDone = true;
                CfgDoneEvent.Set();
            }).Start();
            //OnConnectionChanged();
        }
    }
}
