using IvaDiag.DataModel;
using IvaDiag.UIFlow;

namespace StubToCleanUP
{
    //class MainMenuControl
    //{
    //    internal void SetItems(string[] l, SelectionHandler calback)
    //    {
    //        throw new NotImplementedException();
    //    }
    //}
    //class SubMenuControl
    //{
    //    internal void SetItems(string[] l, SelectionHandler calback)
    //    {
    //        throw new NotImplementedException();
    //    }
    //}


    //class LoadingBar { public LoadingBar(Diagroot dr) { } }
    //class MAUIForm : ContentPage
    //{
    //    internal void ShowSpinner(LoadingBar f)
    //    {
    //        throw new NotImplementedException();
    //    }
    //}
    //class ViewSplFn : Window
    //{
    //    public object ContentPanel { get; internal set; }
    //}
    //class ViewActuators : Window
    //{
    //    internal void SetDataFields(List<Tuple<string, string, string, string>> name_stat_res, Action<int> value, Action<int> onStop, Action<string> onValueChange)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    internal void SetDataValue(int idx, string stat, string res)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    internal void SetL2Menu(string[] l2, SelectionHandler callback)
    //    {
    //        throw new NotImplementedException();
    //    }
    //}
    class ViewAdjustments : Window
    {
        internal void SetDataFields(List<Tuple<string, string, string, string>> name_val_unit_uiparam, Action<int, string> onValueChange)
        {
            throw new NotImplementedException();
        }

        internal void SetDataValue(int idx, string val)
        {
            throw new NotImplementedException();
        }

        internal void SetL2Menu(string[] l2, SelectionHandler callback)
        {
            throw new NotImplementedException();
        }
    }
    //class ViewDynVal : Window
    //{
    //    internal void SetDataFields(List<Tuple<string, string>> name_unit)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    internal void SetDataValue(int idx, string val)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    internal void SetL2Menu(string[] l2, SelectionHandler callback)
    //    {
    //        throw new NotImplementedException();
    //    }
    //}
    class ViewRecord : Window
    {
        public Action<UIEvent, object> UIEvent { get; internal set; }

        internal void SetDataFields(string file, List<string> name)
        {
            throw new NotImplementedException();
        }

        internal void SetDataValue(bool running, double ms, List<string> data)
        {
            throw new NotImplementedException();
        }
    }
    //class ViewGenRtn : Window
    //{
    //    internal Action<UIEvent> UIEvent;

    //    internal void EnableState(bool v1, bool v2)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    internal void InitUI(string content, string imagePath, List<Tuple<string, string, string, string, string>> preCond, List<Tuple<string, string, string>> dynVals, List<Tuple<string, string, string>> resList)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    internal void SetStatusMsg(string statMsg)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    internal void UpdateDynVal(string mne, string v)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    internal void UpdatePreCond(string mne, float v, Edituple<float, float, bool> e)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    internal void UpdateResVal(string mne, string v)
    //    {
    //        throw new NotImplementedException();
    //    }
    // }
    //class ViewDtcs : Window
    //{
    //    internal bool ShowErase;
    //    internal Action<UIEvent> UIEvent;

    //    internal void UpdateCode(string basePath, Tuple<string, string, string>[] code, SelectionHandler callback)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    internal void UpdateEnv(Tuple<string, string, string>[] code)
    //    {
    //        throw new NotImplementedException();
    //    }
    //}
    class ViewDPF : Window
    {
        internal Action<UIEvent, object> UIEvent;

        internal void InitUI(Tuple<int, string>[] cases, string ecuName)
        {
            throw new NotImplementedException();
        }

        internal void UpdateFields(Tuple<string, string, string, string, bool>[] dyns)
        {
            throw new NotImplementedException();
        }

        internal void UpdateStatus(bool success, string text)
        {
            throw new NotImplementedException();
        }
    }
    //class ViewC3i : Window
    //{
    //    internal Action<UIEvent, object> UIEvent;

    //    internal void InitUI(int count, int codeLen, string imagePath)
    //    {
    //       // throw new NotImplementedException();
    //    }

    //    internal void UpdateFields(string[] data, string err)
    //    {
    //        //throw new NotImplementedException();
    //    }
    //}
    class ViewSPCS : Window
    {
        public Action<UIEvent> UIEvent { get; internal set; }

        internal void EnableState(bool v1, bool v2)
        {
            throw new NotImplementedException();
        }

        internal void InitMDPList(int injCount, int arrCount)
        {
            throw new NotImplementedException();
        }

        internal void InitPreCond(List<Tuple<string, string, string, string, string>> p)
        {
            throw new NotImplementedException();
        }

        internal void SetStatusMsg(string statMsg)
        {
            throw new NotImplementedException();
        }

        internal void UpdateMDPList(int v, List<Tuple<string, string, string>> list)
        {
            throw new NotImplementedException();
        }

        internal void UpdatePreCond(string mne, float v, Edituple<float, float, bool> e)
        {
            throw new NotImplementedException();
        }
    }
    class ViewReport : Window
    {
        internal void SetDTCCode(Tuple<string, string, string>[] result)
        {
            throw new NotImplementedException();
        }

        internal void SetDynFields(Tuple<string, string, string>[] fields)
        {
            throw new NotImplementedException();
        }

        internal void SetIdentFields(Tuple<string, string>[] fields, Action<UIEvent> value)
        {
            throw new NotImplementedException();
        }

        internal void SetUserFields(Tuple<string, string>[] fields)
        {
            throw new NotImplementedException();
        }
    }
    //class ViewIdent : Window
    //{
    //    internal void SetDataFields(string[] fields, Action<UIEvent> value)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    internal void SetDataValue(int idx, string val)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    internal void SetDTCCode(Tuple<string, string, string>[] result)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    internal void SetImage(string file)
    //    {
    //        throw new NotImplementedException();
    //    }
    //}
}
