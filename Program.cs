using System;
using System.Windows.Forms;

namespace CurrencyConverterApp
{

    namespace CurrencyConverterApp
    {
        internal static class Program
        {
            [STAThread]
            static void Main()
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                while (true)
                {
                    using (var login = new LoginForm())
                    {
                        if (login.ShowDialog() != DialogResult.OK)
                            break;
                    }

                    using (var mainForm = new From1())
                    {
                        mainForm.ShowDialog();
                        if (mainForm.DialogResult != DialogResult.Retry)
                            break;
                    }
                }
            }
        }
    }

}