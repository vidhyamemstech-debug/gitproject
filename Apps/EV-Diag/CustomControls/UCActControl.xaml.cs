namespace MAUI.CustomControls;

public partial class UCActControl : ContentView
{
    public UCActControl()
    {
        InitializeComponent();
        SetUIParam("");
    }

    string fmt = "0";

    int Interval;
    enum Mode { INVALID, BIN, SLI, VIN };
    Mode mode;
    public void SetUIParam(string t)
    {
        if (string.IsNullOrEmpty(t))
        {
            grVal.IsVisible = false;
            grBIN.IsVisible = false;
            grVin.IsVisible = false;
            return;
        }
        var p = t.Split(':');
        switch (p[0].ToUpperInvariant())
        {
            case "BIN":
                mode = Mode.BIN;
                ignoreValChange = true;
                //radON.IsChecked = false;
                //radOFF.IsChecked = false;
                sliSldVal.Minimum = int.Parse(p[1]);
                sliSldVal.Maximum = int.Parse(p[2]);
                grVal.IsVisible = false;
                grBIN.IsVisible = true;
                grVin.IsVisible = false;
                grBIN.IsEnabled = false;
                ignoreValChange = false;
                break;
            case "VIN":
                mode = Mode.VIN;
                grVal.IsVisible = false;
                grBIN.IsVisible = false;
                grVin.IsVisible = true;
                break;
            case "SET":
            case "SLI":
                mode = Mode.SLI;
                ignoreValChange = true;
                sliSldVal.Maximum = int.Parse(p[2]);
                sliSldVal.Minimum = int.Parse(p[1]);
                //sliSldVal.Interval = int.Parse(p[3]);
                Interval = int.Parse(p[3]);
                if (p.Length > 4)
                    fmt = p[4];
                else
                    fmt = "0";
                sliTxtVal.Text = sliSldVal.Value.ToString(fmt);
                grVal.IsVisible = true;
                grBIN.IsVisible = false;
                grVin.IsVisible = false;
                grVal.IsEnabled = false;
                ignoreValChange = false;
                break;
            default:
                mode = Mode.INVALID;
                grVal.IsVisible = false;
                grBIN.IsVisible = false;
                grVin.IsVisible = false;
                break;
        }
    }

    public void SetEnable(bool v)
    {
        grVal.IsEnabled = v;
        grBIN.IsEnabled = v;
        grVin.IsEnabled = v;
    }

    bool ignoreValChange;
    public Action<string> ValueChanged;

    private void SldVal_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        ignoreValChange = true;
        sliTxtVal.Text = sliSldVal.Value.ToString(fmt);
        ValueChanged?.Invoke(sliTxtVal.Text);
        ignoreValChange = false;
    }

    private void TxtVal_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (sliSldVal == null) return;
        if (ignoreValChange) return;
        if (!double.TryParse(sliTxtVal.Text, out var d)) return;
        if (d > sliSldVal.Maximum) d = sliSldVal.Maximum;
        if (d < sliSldVal.Minimum) d = sliSldVal.Minimum;
        ignoreValChange = true;
        sliTxtVal.Text = d.ToString(fmt);
        sliSldVal.Value = d;
        ignoreValChange = false;
    }

    private void RadON_Checked(object sender, EventArgs e)
    {
        binLblStat.Text = "ON";
        ValueChanged.Invoke(sliSldVal.Maximum.ToString());
    }

    private void RadOFF_Checked(object sender, EventArgs e)
    {
        binLblStat.Text = "OFF";
        ValueChanged.Invoke(sliSldVal.Minimum.ToString());
    }

    private void ButtonUp_Click(object sender, EventArgs e)
    {
        var v = sliSldVal.Value + Interval;
        if (v > sliSldVal.Maximum) v = sliSldVal.Maximum;
        sliSldVal.Value = v;
    }

    private void ButtonDwn_Click(object sender, EventArgs e)
    {
        var v = sliSldVal.Value - Interval;
        if (v < sliSldVal.Minimum) v = sliSldVal.Minimum;
        sliSldVal.Value = v;
    }

    internal string GetVal()
    {
        switch (mode)
        {
            case Mode.SLI:
                return sliTxtVal.Text;

            case Mode.VIN:
                return vinTxtVal.Text;

                // case Mode.BIN:
                // return radON.IsChecked.Value ? "1" : "0";
        }
        return "";
    }

    internal void SetVal(string v)
    {
        switch (mode)
        {
            case Mode.SLI:
                sliTxtVal.Text = v;
                break;
            case Mode.VIN:
                vinTxtVal.Text = v;
                break;
                //case Mode.BIN:
                //    if (v == "1")
                //        radON.IsChecked = true;
                //    else
                //        radOFF.IsChecked = true;
                //    break;
        }
    }

    private void VinBtnApply_Click(object sender, EventArgs e)
    {
        ValueChanged?.Invoke(vinTxtVal.Text);
    }
}