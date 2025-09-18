using EV_Diag;
using IvaDiag.DataModel;
using IvaDiag.UIFlow;
namespace MAUI.Views;
using MauiPopup;
using Microsoft.Maui.Controls;
using System.Windows.Input;
using MAUI.CustomControls;


public partial class ViewDtcs : ContentView
{
    Conversions conversions;
    public ICommand SelectECUCommand { get; private set; }
    public ViewDtcs()
    {
        InitializeComponent();
        ShowErase = false;
        conversions = new Conversions();
        SelectECUCommand = new Command<string>(OnECUSelected);

        // Set Binding Context
        BindingContext = this;

        // Update Status Bar initially
        UpdateStatusBar();

        // Subscribe to ECU selection change events


    }
    public bool ShowErase
    {
        set
        {
            //spc.Panel2Collapsed = !value;
        }
        get
        {
            // return !spc.Panel2Collapsed
            return true;
        }
    }


    public event WinUIEventHandler UIEvent;

    internal void UpdateEnv(Tuple<string, string, string>[] code)
    {
        List<DTCModelClass> list = new List<DTCModelClass>();
        if (code != null)
            for (int i = 0; i < code.Length; i++)
            {
                DTCModelClass m = new DTCModelClass();
                m.Code = code[i].Item1;
                m.Text = code[i].Item2;
                m.Status = conversions.GetStringConversion(code[i].Item3);
                list.Add(m);
            }
        //  collectionViewDtc2.ItemsSource = list;
    }


    string basePath = "";
    SelectionHandler envCallback;
    internal void UpdateCode(string basePath, Tuple<string, string, string>[] code,
        SelectionHandler callback)
    {
        if (!string.IsNullOrWhiteSpace(basePath))
            this.basePath = Path.GetFullPath(basePath.Trim());
        else
            this.basePath = "";
        APP.Log("App: ViewDtcs: Count: " + code.Length);

        List<DTCModelClass> list = new List<DTCModelClass>();
        envCallback = null;
        for (int i = 0; i < code.Length; i++)
        {
            var m = new DTCModelClass
            {
                Id = (i + 1).ToString(),
                Code = code[i].Item1,
                Text = code[i].Item2,
                Status = conversions.GetStringConversion(code[i].Item3),
                Link = code[i].Item1
            };
            list.Add(m);
        }
        envCallback = callback;
        collectionViewDtc1.ItemsSource = list;
        //tblkStatus.Text = "";
        //dataGrid2.ItemsSource = null;
    }

    internal void ShowSpinner(Action<bool> cb)
    {
        var p = new LoadingPopup(DiagData.DR, (cancelled) => { cb(cancelled); });
        UpdateStatusBar(); // Ensure status bar updates when loading
        PopupAction.DisplayPopup(p);
    }

    internal void UpdateStatusBar()
    {
        statusBar.Text = DiagData.DR?.ActiveECU?.ECUName != null
            ? $"{DiagData.DR.ActiveECU.ECUName}"
            : " No ECU Selected";
    }

    // Method to handle ECU selection
    private void OnECUSelected(string ecuName)
    {
        if (!string.IsNullOrEmpty(ecuName))
        {
            // Update the active ECU
            DiagData.DR.ActiveECU.ECUName = ecuName;

            // Update UI
            UpdateStatusBar();
        }
    }
    
    private async void Button_Erase(object sender, EventArgs e)
    {
        var btnErase = sender as Button;
        if (btnErase != null)
        {
            // Change background color to orange when clicked
            btnErase.BackgroundColor = Color.FromHex("#F47F21"); // Orange

            bool result = await App.Current.MainPage.DisplayAlert("Erase DTC", "Do you want to Erase DTC?", "Yes", "No");
            if (result)
            {
                UIEvent?.Invoke(IvaDiag.UIFlow.UIEvent.Act1);
            }

            // Reset background color to gray after operation
            btnErase.BackgroundColor = Color.FromHex("#939598"); // Gray
        }
    }

    // Button click event for "Reload"
    private void Button_Reload(object sender, EventArgs e)
    {
        var btnReload = sender as Button;
        if (btnReload != null)
        {
            // Change background color to orange when clicked
            btnReload.BackgroundColor = Color.FromHex("#F47F21"); // Orange

            // Simulate the operation (you can replace this with actual logic)
            Task.Run(() =>
            {
                // Simulating a background operation
                System.Threading.Thread.Sleep(1000); // Just for demonstration

                // Invoke the event
                Device.BeginInvokeOnMainThread(() =>
                {
                    UIEvent?.Invoke(IvaDiag.UIFlow.UIEvent.Reload);

                    // Reset background color to gray after operation
                    btnReload.BackgroundColor = Color.FromHex("#939598");
                });
            });
        }
    }



    private Border _previousTappedBorder = null; // Store the previously tapped border

    // Method for tapping on the border and changing its color
    private void OnBorderTapped(object sender, EventArgs e)
    {
        var tappedBorder = sender as Border;
        if (tappedBorder != null)
        {
            // Reset the background color of the previously tapped border
            if (_previousTappedBorder != null)
            {
                _previousTappedBorder.BackgroundColor = Color.FromArgb("#FFFFFF"); // Original color (light gray)
            }

            // Change the background color of the tapped border
            tappedBorder.BackgroundColor = Color.FromArgb("#F47F21"); // Orange

            // Update the previously tapped border
            _previousTappedBorder = tappedBorder;
        }
        if (tappedBorder.BindingContext is IdentModelClass ecu)
        {
            OnECUSelected(ecu.Name);
        }
    }
         private void OnDiagDataChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(DiagData.DR.ActiveECU))
        {
            UpdateStatusBar(); // Update only when ActiveECU changes
        }
    }

    protected override void OnParentSet()
    {
        base.OnParentSet();
        UpdateStatusBar(); // Ensure status updates when the parent changes
    }

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();
        UpdateStatusBar(); // Ensure status updates when data context changes
    }

}
