using IvaDiag.DataModel;
using MauiPopup;
using MauiPopup.Views;
namespace MAUI.CustomControls;
public partial class LoadingPopup : BasePopupPage
{
    Diagroot dr;
    Action<bool> cb;
    public bool Running;
    CancellationTokenSource cts = new CancellationTokenSource();
    DateTime ts;
    public LoadingPopup(Diagroot dr, Action<bool> cb)
    {
        this.dr = dr;
        this.cb = cb;
        InitializeComponent();
        ts = DateTime.Now.AddSeconds(1);
        new Task(() =>
        {
            try
            {
                Running = true;
                while (!dr.ActHw.HW2ECU)
                {
                    try
                    {
                        Task.Delay(10, cts.Token).Wait();
                    }
                    catch
                    {
                        break;
                    }
                    if (cts.IsCancellationRequested) break;
                }
                var diff = ts - DateTime.Now;
                if (diff.TotalMilliseconds > 0)
                {
                    Task.Delay((int)diff.TotalMilliseconds).Wait();
                }
                Dispatcher.Dispatch(new Action(() =>
                {
                    PopupAction.ClosePopup();
                    cb(cts.IsCancellationRequested);
                    Running = false;
                }));
            }
            catch { }
            finally
            {
                Running = false;
            }
        }).Start();
    }
    private void ImageButton_Clicked(object sender, EventArgs e)
    {
        cts.Cancel();
        if (!Running)
        {
            PopupAction.ClosePopup();
        }
    }
}