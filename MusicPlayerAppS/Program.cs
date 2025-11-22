using MusicPlayerApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        // Requerido para aplicaciones Windows Forms
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // Inicia la aplicación y muestra el Formulario
        Application.Run(new Form1());
    }
}