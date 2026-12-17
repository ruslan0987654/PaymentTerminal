using PaymentTerminal.Data;
using PaymentTerminal.Forms;
using PaymentTerminal.Helpers;

namespace PaymentTerminal;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            using var connection = DatabaseConnection.Create();
            connection.Open();
            Application.Run(new LoginForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "PostgreSQL bağlantısı qurulmadı.\n\n" +
                "Yoxlayın:\n• PostgreSQL xidməti işləyir?\n• paypoint_terminal_db yaradılıb?\n• schema.sql və seed.sql icra olunub?\n• appsettings.json daxilində şifrə düzgündür?\n\n" +
                "Texniki məlumat: " + ex.Message,
                "Database bağlantı xətası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
