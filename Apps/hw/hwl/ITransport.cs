namespace hwl
{
    public class ECURequest
    {
        public ECURequest(IFrameFormatter ff, byte[] req)
        {
            FF = ff;
            this.req = req;
        }
        public readonly IFrameFormatter FF;
        public readonly byte[] req;
        public byte[] GetReq()
        {
            return FF.GetReq(req);
        }
        public int RxTout = 500;
    }

    public class ECUResponse
    {
        //public byte[] Header;
        public byte[] Payload;
        public bool IsPositive;
        public ErrorType ErrType;
        public byte ErrCode;
        public string Result;

        public enum ErrorType
        {
            NoErr,
            ResponsePending,
            NegativeResponse,
            Timeout,
            CorruptResponse,
            InvalidResponse,
            HWErr,
        }
    }
}
