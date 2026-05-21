using ClinicManagement.Data;
using ClinicManagement.Forms;

namespace ClinicManagement;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        DatabaseHelper.Initialize();
        Application.Run(new LoginForm());
    }
}
