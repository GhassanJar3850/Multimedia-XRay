namespace XRayProject {
    internal static class Program {
        /// <summary>
        ///  Multimedia University Project about XRay Imagery manipulation 
        /// </summary>
        [STAThread]
        static void Main() {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            ApplicationConfiguration.Initialize();
            Application.Run(new Form2());
        }
    }
}