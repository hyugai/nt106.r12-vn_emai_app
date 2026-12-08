using nt106.r12_vn_emai_app.services;

namespace nt106.r12_vn_emai_app;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        var sender = new GmailEmailSender();

        while (true)
        {
            ComposeForm compose;
            using (var login = new LoginForm(sender))
            {
                if (login.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                compose = new ComposeForm(sender, login.AccountEmail, login.TakeAppPassword());
            }

            using (compose)
            {
                if (compose.ShowDialog() != DialogResult.Retry)
                {
                    return;
                }
            }
        }
    }    
}
