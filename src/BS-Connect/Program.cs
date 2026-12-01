using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace BSConnect
{
    internal static class Program
    {
        private const string ServerAddress = "fivem.balkan-school.com:30120";
        private const string FiveMDownloadUrl = "https://fivem.net";

        [STAThread]
        private static void Main()
        {
            try
            {
                Process.Start(new ProcessStartInfo($"fivem://connect/{ServerAddress}") { UseShellExecute = true });
            }
            catch (Exception)
            {
                DialogResult result = MessageBox.Show(
                    "FiveM nije pronađen na Vašem računaru.\n\nDa li želite da otvorite stranicu za preuzimanje FiveM-a?",
                    "BS-Connect",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                    Process.Start(new ProcessStartInfo(FiveMDownloadUrl) { UseShellExecute = true });
            }
        }
    }
}
