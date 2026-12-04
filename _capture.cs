using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using AmraPOS;

class Capture
{
    static string OutDir;

    static void LoadForm(Form f)
    {
        f.StartPosition = FormStartPosition.Manual;
        f.Location = new Point(-4000, -4000);
        f.ShowInTaskbar = false;
        f.Show();
        Application.DoEvents();
        System.Threading.Thread.Sleep(300);
        Application.DoEvents();
    }

    static void Shot(Form f, string name)
    {
        Bitmap bmp = new Bitmap(f.Width, f.Height);
        f.DrawToBitmap(bmp, new Rectangle(0, 0, f.Width, f.Height));
        bmp.Save(Path.Combine(OutDir, name), ImageFormat.Png);
        bmp.Dispose();
        Console.WriteLine("wrote " + name);
    }

    static DataGridView FindGrid(Control parent)
    {
        foreach (Control c in parent.Controls)
        {
            DataGridView g = c as DataGridView;
            if (g != null)
            {
                return g;
            }
            DataGridView inner = FindGrid(c);
            if (inner != null)
            {
                return inner;
            }
        }
        return null;
    }

    [STAThread]
    static void Main(string[] args)
    {
        OutDir = args[0];
        Application.EnableVisualStyles();

        User admin = null;
        foreach (User u in UserData.LoadUsers())
        {
            if (u.Role == "Admin")
            {
                admin = u;
                break;
            }
        }

        MainForm main = new MainForm();
        main.SetUser(admin);
        LoadForm(main);
        Shot(main, "02_dashboard.png");
        main.Dispose();

        CustomerForm customers = new CustomerForm();
        LoadForm(customers);
        DataGridView grid = FindGrid(customers);
        if (grid != null && grid.Rows.Count > 0)
        {
            grid.CurrentCell = grid.Rows[0].Cells[1];
            Application.DoEvents();
            string name = grid.Rows[0].Cells[1].Value.ToString();
            Customer picked = null;
            foreach (Customer c in CustomerData.LoadCustomers())
            {
                if (c.Name == name)
                {
                    picked = c;
                    break;
                }
            }
            if (picked != null)
            {
                MethodInfo show = typeof(CustomerForm).GetMethod("ShowLoyaltyInfo", BindingFlags.NonPublic | BindingFlags.Instance);
                show.Invoke(customers, new object[] { picked });
                Application.DoEvents();
            }
        }
        Shot(customers, "07_customers.png");
        customers.Dispose();

        BackupForm backup = new BackupForm();
        LoadForm(backup);
        Shot(backup, "17_backup.png");
        backup.Dispose();
    }
}
