using Microsoft.Win32;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
internal static class SettingsManager
{
    static SettingsManager()
    {
        Default = new RegSettings(@"HKEY_CURRENT_USER\Software\"
            //            + Assembly.GetExecutingAssembly().GetName().Name
            + "IVAECUDiag"
            + @"\Settings");
    }
    public static RegSettings Default;

    public class FileSettings : RegSettings
    {
        string _file;
        Dictionary<string, string> _store = new Dictionary<string, string>();
        public FileSettings(string file)
        {
            _file = file;
            Load(_file);
        }

        private void Load(string file)
        {
            var lines = File.ReadAllLines(file);
            foreach (var l in lines)
            {
                if (string.IsNullOrWhiteSpace(l))
                    continue;
                if (l.StartsWith(";")) continue;
                var kv = l.Split(new[] { "=" }, 2, StringSplitOptions.None);
                if (kv.Length != 2) continue;
                var k = kv[0].Trim();
                if (_store.ContainsKey(k))
                    _store[k] = kv[1].Trim();
                else
                    _store.Add(k, kv[1].Trim());
            }
        }
        public override string GetSetting(string setting, string defvalue)
        {
            if (_store.ContainsKey(setting))
                return _store[setting];
            return defvalue;
        }
        public override bool SaveSetting(string setting, object value)
        {
            return false;
        }
    }

    public class RegSettings
    {
        // ReSharper disable InconsistentNaming
        public const int MRUMAX = 20;
        public readonly string REG_PATH;
        // = @"HKEY_CURRENT_USER\software\BOSCH\mock-ecu-gui\settings";

        public RegSettings(string regpath)
        {
            REG_PATH = regpath;
        }
        protected RegSettings() { }

        public static object GenericConvert<T>(string v)
        {
            if (typeof(T) == typeof(bool))
                return bool.Parse(v);
            if (typeof(T) == typeof(int))
                return int.Parse(v);
            if (typeof(T) == typeof(byte))
                return byte.Parse(v);
            if (typeof(T).IsEnum)
                return Enum.Parse(typeof(T), v);
            return v;
        }

        public T GetSetting<T>(string setting, T defaultValue)
        {
            return (T)GenericConvert<T>(GetSetting(setting, defaultValue.ToString()));
        }

        static string GetRegValue(string keyName, string valueName, string defvalue)
        {
            object v = Registry.GetValue(keyName, valueName, defvalue);
            if (v == null)
                return defvalue;
            return v.ToString();
        }

        public virtual string GetSetting(string setting, string defvalue)
        {
            if (string.IsNullOrEmpty(REG_PATH))
                throw (new Exception("REG_PATH is null"));
            return GetRegValue(REG_PATH, setting, defvalue);
        }

        public virtual bool SaveSetting(string setting, object value)
        {
            if (string.IsNullOrEmpty(REG_PATH))
                throw (new Exception("REG_PATH is null"));
            try
            {
                Registry.SetValue(REG_PATH, setting, value);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public string RemoveFromMRU(string storeName, string f, bool save)
        {
            string s = GetSetting(storeName, "");
            int i = s.IndexOf(f + "\t", StringComparison.Ordinal);
            if (i >= 0)
                s = s.Replace(f + "\t", "");
            if (save)
                SaveSetting(storeName, s);
            return s;
        }

        public void SaveMRU(string storeName, string f)
        {
            string s = f + "\t" + RemoveFromMRU(storeName, f, false);
            SaveSetting(storeName, s);
        }

        public void SaveMRU(string storeName, dynamic store, string item)
        {
            if (store.Contains(item))
            {
                if (store[0].ToString() != item)
                {
                    store.Remove(item);
                    store.Insert(0, item);
                }
            }
            else
                store.Insert(0, item);
            var data = new StringBuilder();
            foreach (var i in store)
            {
                data.Append(i.ToString());
                data.Append('\t');
            }
            SaveSetting(storeName, data.ToString());
        }

        public void SaveMRU(string storeName, IList l)
        {
            string data = l.Cast<object>().Aggregate("", (current, o) => current + (o.ToString() + "\t"));
            SaveSetting(storeName, data);
        }

        public bool LoadMRU(string storeName, IList l)
        {
            string[] data;
            if (LoadMRU(storeName, out data, MRUMAX))
            {
                l.Clear();
                foreach (string s in data)
                    l.Add(s);
                return true;
            }
            return false;
        }

        public bool LoadMRU(string storeName, out string[] data, int maxCount)
        {
            string s = GetSetting(storeName, "");
            if (s.Length == 0)
            {
                data = null;
                return false;
            }
            string[] d = s.Split("\t".ToCharArray(), maxCount + 1, StringSplitOptions.RemoveEmptyEntries);
            data = d.Length < maxCount ? d : d.Take(maxCount).ToArray();
            return true;
        }

        public void UpdateMRU(IList l, string mru)
        {
            if (l.Contains(mru))
                l.Remove(mru);
            l.Insert(0, mru);
        }
#if WINFORMS
		public void SaveMRU(string storeName, System.Windows.Forms.ComboBox comboBox)
		{
			if (comboBox.Items.Count != 0 && comboBox.Items[0].ToString() == comboBox.Text)
				return;
			if (comboBox.Items.Contains(comboBox.Text))
			{
				var v = comboBox.Text;
				comboBox.Items.Remove(v);
				comboBox.Text = v;
			}
			comboBox.Items.Insert(0, comboBox.Text);
			SaveMRU(storeName, comboBox.Items);
		}

		internal void LoadMRU(string storeName, System.Windows.Forms.ComboBox comboBox)
		{
			LoadMRU(storeName, comboBox.Items);
			if (comboBox.Items.Count > 0)
				comboBox.Text = comboBox.Items[0].ToString();
		}
		
		public void SaveMRU(string storeName, System.Windows.Forms.ToolStripComboBox comboBox)
		{
			if (comboBox.Items.Count != 0 && comboBox.Items[0].ToString() == comboBox.Text)
				return;
			if (comboBox.Items.Contains(comboBox.Text))
			{
				var v = comboBox.Text;
				comboBox.Items.Remove(v);
				comboBox.Text = v;
			}
			comboBox.Items.Insert(0, comboBox.Text);
			SaveMRU(storeName, comboBox.Items);
		}

		internal void LoadMRU(string storeName, System.Windows.Forms.ToolStripComboBox comboBox)
		{
			LoadMRU(storeName, comboBox.Items);
			if (comboBox.Items.Count > 0)
				comboBox.Text = comboBox.Items[0].ToString();
		}
#endif
    }
}