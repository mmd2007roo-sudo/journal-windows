using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

static class Program
{
    const string Host = "journal.example";

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        var form = new Form { Text = "ژورنال", Size = new Size(1100, 750), StartPosition = FormStartPosition.CenterScreen, BackColor = Color.FromArgb(11, 10, 8) };
        var web = new WebView2 { Dock = DockStyle.Fill, DefaultBackgroundColor = form.BackColor };
        form.Controls.Add(web);
        form.Load += async (s, e) =>
        {
            try
            {
                var data = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Journal");
                var env = await CoreWebView2Environment.CreateAsync(null, data);
                await web.EnsureCoreWebView2Async(env);
                var core = web.CoreWebView2;
                core.SetVirtualHostNameToFolderMapping(Host, Path.Combine(Application.StartupPath, "wwwroot"), CoreWebView2HostResourceAccessKind.Allow);
                core.NewWindowRequested += (o, a) => { a.Handled = true; Open(a.Uri); };
                core.NavigationStarting += (o, a) =>
                {
                    Uri u;
                    if (Uri.TryCreate(a.Uri, UriKind.Absolute, out u) && u.Scheme.StartsWith("http") && u.Host != Host) { a.Cancel = true; Open(a.Uri); }
                };
                core.Navigate("https://" + Host + "/index.html");
            }
            catch (Exception ex)
            {
                MessageBox.Show("برنامه اجرا نشد. مطمئن شوید Microsoft Edge WebView2 Runtime نصب است.\n\n" + ex.Message, "ژورنال");
                form.Close();
            }
        };
        Application.Run(form);
    }

    static void Open(string url)
    {
        if (url.StartsWith("http://") || url.StartsWith("https://"))
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
    }
}
