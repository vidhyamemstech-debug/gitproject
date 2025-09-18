namespace IvaDiag.DataModel
{
    public static class DiagData
    {
        public static void Init(string root)
        {
            DR = new Diagroot();
            var f = AppData.GetDiagRootFile(root);
            DR.ParseJson(f, null);
        }
        public static void Init()
        {
            DR = new Diagroot();
            DR.ParseJson(AppData.GetDiagRootFile(), null);
        }
        public static Diagroot DR;
        public static object Lic;
    }
}
