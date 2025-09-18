using System;
using System.Collections.Generic;
using System.Windows.Input;
using CommunityToolkit.Maui.Core.Platform;
using EV_Diag;
using IvaDiag.DataModel;
using MAUI.CustomControls;
using MauiPopup;
using Microsoft.Maui.Controls;

namespace MAUI.Views
{
    public partial class ViewIdent : ContentView
    {
        private List<string> dtList = new List<string>();
        private List<string> dtListVal = new List<string>();
        private Conversions conversions;
        private Border _previousTappedBorder = null; // Store the previously tapped border
        private WinUIEventHandler _callback;

        public ICommand SelectECUCommand { get; private set; }

        public ViewIdent()
        {
            InitializeComponent();
            conversions = new Conversions();

            // Initialize Command
            SelectECUCommand = new Command<string>(OnECUSelected);

            // Set Binding Context
            BindingContext = this;

            // Update Status Bar initially
            UpdateStatusBar();

            // Subscribe to ECU selection change events

        }

        private List<IdentModelClass> list = new List<IdentModelClass>();

        internal void SetDataFields(string[] fields, WinUIEventHandler callback)
        {
            _callback = callback;
            vehicleName.Text = fields[0];

            APP.Log("App: ViewIdent: Count: " + fields.Length);
            list = new List<IdentModelClass>();

            for (int i = 1; i < fields.Length; i++)
            {
                IdentModelClass m = new IdentModelClass
                {
                    Name = fields[i],
                    Value = ""
                };
                list.Add(m);
            }
            collectionViewVehicle.ItemsSource = list;
        }

        internal void SetDataValue(int idx, string val)
        {
            APP.Log("App: ViewIdent: SetDataValue[" + idx + "]: " + val);
            list[idx].Value = val;
            collectionViewVehicle.ItemsSource = list;
        }

        internal void SetDTCCode(Tuple<string, string, string>[] result)
        {
            List<DTCModelClass> dtcList = new List<DTCModelClass>();

            for (int i = 0; i < result.Length; i++)
            {
                DTCModelClass m = new DTCModelClass
                {
                    Id = (i + 1).ToString(),
                    Code = result[i].Item1,
                    Text = result[i].Item2,
                    Status = conversions.GetStringConversion(result[i].Item3)
                };
                dtcList.Add(m);
            }
            collectionDtc.ItemsSource = dtcList;
        }

        internal void SetImage(string file)
        {
            vImage.Source = file;
        }

        private async void Button_Close(object sender, EventArgs e)
        {
            var closeButton = (Button)sender;

            // Change button color to orange when clicked
            closeButton.BackgroundColor = Color.FromArgb("#F47F21"); // Orange color
            closeButton.TextColor = Color.FromHex("#000000"); // Optional: Adjust text color for better contrast

            // Simulate the operation
            await PerformCloseOperationAsync();

            // Revert the button color back to gray after the operation
            closeButton.BackgroundColor = Color.FromArgb("#939598"); // Gray color
            closeButton.TextColor = Color.FromHex("#FFFFFF"); // Reset text color
        }

        private async Task PerformCloseOperationAsync()
        {
            // Simulate a delay for the operation (e.g., closing logic)
            await Task.Delay(1500); // Example delay (200 ms)

            // actual close operation logic here
            _callback?.Invoke(IvaDiag.UIFlow.UIEvent.Home);
            APP.Log("Close operation performed.");
        }


        private void Button_Refresh(object sender, EventArgs e)
        {
            _callback(IvaDiag.UIFlow.UIEvent.Reload);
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

        private void OnBorderTapped(object sender, EventArgs e)
        {
            // Do nothing when tapped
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
            InfoScrollView?.ScrollToAsync(0, 0, animated: false);
            UpdateStatusBar(); // Ensure status updates when the parent changes
        }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();
            UpdateStatusBar(); // Ensure status updates when data context changes
        }
    }
}
