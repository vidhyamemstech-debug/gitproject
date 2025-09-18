using System.ComponentModel;
using System.Runtime.CompilerServices;
#if ANDR
namespace AndrUI
#else
namespace MAUI
#endif
{
    class DTCModelClass
    {
        public string Id { get; set; }
        public string Code { get; set; }
        public string Text { get; set; }
        public string Status { get; set; }
        public string Link { get; set; }

        internal static string GetHeader(string v)
        {
            return "Id"
                + v + "Code"
                + v + "Text"
                + v + "Status"
                ;
        }
        internal string Serialize(string v)
        {
            return Id
                + v + Code
                + v + Text
                + v + Status
                ;
        }
    }

    class InjectorModelClass
    {
        public string Value { get; set; }
        public string Unit { get; set; }
    }
    //class DynModelClass
    //{
    //    public DynModelClass() { }
    //    public DynModelClass(Tuple<string, string, string> f)
    //    {
    //        Name = f.Item1;
    //        Value = f.Item2;
    //        Unit = f.Item3;
    //    }

    //    public string Name { get; set; }
    //    public string Value { get; set; }
    //    public string Unit { get; set; }

    //    internal static string GetHeader(string v)
    //    {
    //        return "Name"
    //            + v + "Value"
    //            + v + "Unit"
    //            ;
    //    }
    //    internal string Serialize(string v)
    //    {
    //        return Name
    //            + v + Value
    //            + v + Unit
    //            ;
    //    }
    //}

    public class DynModelClass : INotifyPropertyChanged
    {
        private string name;
        private string value;
        private string unit;
        public DynModelClass() { }
        public DynModelClass(Tuple<string, string, string> f)
        {
            Name = f.Item1;
            Value = f.Item2;
            Unit = f.Item3;
        }
        public string Name
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    OnPropertyChanged();
                }
            }
        }
        public string Value
        {
            get => value;
            set
            {
                if (this.value != value)
                {
                    this.value = value;
                    OnPropertyChanged();
                }
            }
        }
        public string Unit
        {
            get => unit;
            set
            {
                if (unit != value)
                {
                    unit = value;
                    OnPropertyChanged();
                }
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        internal static string GetHeader(string v)
        {
            return "Name" + v + "Value" + v + "Unit";
        }
        internal string Serialize(string v)
        {
            return Name + v + Value + v + Unit;
        }
    }
    class NVU
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string Unit { get; set; }
    }

    class NVUR
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string Unit { get; set; }
        public bool ReadOnly { get; set; } = true;
        public string Tag;
    }
    class ActuatorsClass : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private string _name;
        private string _status;
        private string _result;
        private string _uiParam;
        private int _index;

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }

        }

        public string Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnPropertyChanged(nameof(Status));
                }
            }

        }

        public string Result
        {
            get => _result;
            set
            {
                if (_result != value)
                {
                    _result = value;
                    OnPropertyChanged(nameof(Result));
                }
            }

        }

        public string UIParam
        {
            get => _uiParam;
            set
            {
                if (_uiParam != value)
                {
                    _uiParam = value;
                    OnPropertyChanged(nameof(UIParam));
                }
            }

        }

        public int Index
        {
            get => _index;
            set
            {
                if (_index != value)
                {
                    _index = value;
                    OnPropertyChanged(nameof(Index));
                }
            }

        }


        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

    }

    //class ActuatorsModelClass
    //   {
    //       public string Name { get; set; }
    //       public string Status { get; set; }
    //       public string Result { get; set; }
    //	public string UIParam;
    //       public int Index { get; set; }
    //   }
    class AdjustmentModelClass
    {
        public string Name { get; set; }
        public string Value { get; set; }
        public string Unit { get; set; }
        public string UIParam;
    }

    class IdentModelClass
    {
        public IdentModelClass() { }
        public IdentModelClass(Tuple<string, string> f)
        {
            Name = f.Item1;
            Value = f.Item2;
        }

        public string Name { get; set; }
        public string Value { get; set; }

        internal string Serialize(string d)
        {
            return Name + d + Value;
        }
    }

    class MDPModelClass
    {
        public int Index { get; set; }
        public string Value { get; set; }
    }

    class DyModelClass
    {
        public string Name { get; set; }
    }
    class PreConditionModelClass : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private string _name;
        private string _value;
        private string _unit;
        private string _min;
        private string _max;
        private string _result;
        public bool changed = true;

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    changed = true;
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public string Value
        {
            get => _value;
            set
            {
                if (_value != value)
                {
                    _value = value;
                    OnPropertyChanged(nameof(Value));
                }
            }
        }

        public string Unit
        {
            get => _unit;
            set
            {
                if (_unit != value)
                {
                    _unit = value;
                    OnPropertyChanged(nameof(Unit));
                }
            }
        }

        public string Min
        {
            get => _min;
            set
            {
                if (_min != value)
                {
                    _min = value;
                    OnPropertyChanged(nameof(Min));
                }
            }
        }

        public string Max
        {
            get => _max;
            set
            {
                if (_max != value)
                {
                    _max = value;
                    OnPropertyChanged(nameof(Max));
                }
            }
        }

        public string Result
        {
            get => _result;
            set
            {
                if (_result != value)
                {
                    _result = value;
                    OnPropertyChanged(nameof(Result));
                }
            }
        }


        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class ParameterModelClass : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private string _name;
        private string _test;
        private string _time;
        private string _min;
        private string _max;

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public string Time
        {
            get => _time;
            set
            {
                if (_time != value)
                {
                    _time = value;
                    OnPropertyChanged(nameof(Time));
                }
            }
        }

        public string Test
        {
            get => _test;
            set
            {
                if (_test != value)
                {
                    _test = value;
                    OnPropertyChanged(nameof(Test));
                }
            }
        }

        public string Min
        {
            get => _min;
            set
            {
                if (_min != value)
                {
                    _min = value;
                    OnPropertyChanged(nameof(Min));
                }
            }
        }

        public string Max
        {
            get => _max;
            set
            {
                if (_max != value)
                {
                    _max = value;
                    OnPropertyChanged(nameof(Max));
                }
            }
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
   
    public class RepairBleedingParameterModelClass : INotifyPropertyChanged
    {
        private string name;
        private string status;
        private string result;

        public string Name
        {
            get => name;
            set
            {
                name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        public string Status
        {
            get => status;
            set
            {
                status = value;
                OnPropertyChanged(nameof(Status));
            }
        }

        public string Result
        {
            get => result;
            set
            {
                result = value;
                OnPropertyChanged(nameof(Result));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    class MesurementModelClass : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private string _name;
        private string _value;
        private string _unit;
        private string _mne;

        public bool changed = true;

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    changed = true;
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public string Value
        {
            get => _value;
            set
            {
                if (_value != value)
                {
                    _value = value;
                    OnPropertyChanged(nameof(Value));
                }
            }
        }

        public string Unit
        {
            get => _unit;
            set
            {
                if (_unit != value)
                {
                    _unit = value;
                    OnPropertyChanged(nameof(Unit));
                }
            }
        }

        public string MNE
        {
            get => _mne;
            set
            {
                if (_mne != value)
                {
                    changed = true;
                    _mne = value;
                    OnPropertyChanged(nameof(MNE));
                }
            }
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }





    class EvacFillModelClass : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private string _name;
        private string _status;
        private string _unit;



        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public string Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnPropertyChanged(nameof(Status));
                }
            }
        }

        public string Unit
        {
            get => _unit;
            set
            {
                if (_unit != value)
                {
                    _unit = value;
                    OnPropertyChanged(nameof(Unit));
                }
            }
        }



        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class Screen
    {
        public string Name { get; set; }
        public List<string> Points { get; set; }
    }

    public class EolParameterModelClass : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private string _name;
        private string _actuationTime;
        private string _actuationSec;
        private string _delayTime;
        private string _delaySec;
        private string _min;
        private string _max;
        private string _result;
        private Boolean _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                OnPropertyChanged(nameof(IsSelected));
            }
        }
        public string Result
        {
            get => _result;
            set
            {
                if (_result != value)
                {
                    _result = value;
                    OnPropertyChanged(nameof(Result));
                }
            }
        }
        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }
        public string ActuationTime
        {
            get => _actuationTime;
            set
            {
                if (_actuationTime != value)
                {
                    _actuationTime = value;
                    OnPropertyChanged(nameof(ActuationTime));
                }
            }
        }
        public string ActuationSec
        {
            get => _actuationSec;
            set
            {
                if (_actuationSec != value)
                {
                    _actuationSec = value;
                    OnPropertyChanged(nameof(ActuationSec));
                }
            }
        }
        public string DelayTime
        {
            get => _delayTime;
            set
            {
                if (_delayTime != value)
                {
                    _delayTime = value;
                    OnPropertyChanged(nameof(DelayTime));
                }
            }
        }
        public string DelaySec
        {
            get => _delaySec;
            set
            {
                if (_delaySec != value)
                {
                    _delaySec = value;
                    OnPropertyChanged(nameof(DelaySec));
                }
            }
        }
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}




