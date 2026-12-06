namespace DoldamHospital;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        while (true)
        {
            using var loginForm = new LoginForm();
            if (loginForm.ShowDialog() != DialogResult.OK)
            {
                break;
            }

            using var mainForm = new MainForm(loginForm.LoggedInUser);
            var result = mainForm.ShowDialog();
            if (result != DialogResult.Retry)
            {
                break;
            }
        }
    }
}
