using System.Diagnostics;
using System.ComponentModel;
using System.Management;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using Microsoft.VisualBasic;

namespace Лаба_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Process[] localAll = Process.GetProcesses();

        private void Form1_Load(object sender, EventArgs e)
        {
            int i = 0;
            foreach (Process proc in localAll)
            {
                try
                {
                    string[] row = new string[] { proc.Id.ToString(), proc.ProcessName.ToString(), proc.WorkingSet64.ToString(),
                    proc.Threads.Count.ToString(), proc.PriorityClass.ToString(), GetUsername(proc.SessionId)};
                    listView1.Items.Add(new ListViewItem(row));

                }
                catch (Exception)
                {
                    string[] row = new string[] { proc.Id.ToString(), proc.ProcessName.ToString(), proc.WorkingSet64.ToString(),
                    proc.Threads.Count.ToString(), "Unknown", GetUsername(proc.SessionId)};
                    listView1.Items.Add(new ListViewItem(row));

                }
                i++;
            }
            label1.Text = "";
            label1.Text = i.ToString();

        }

        private void Form1_FormClosing(Object sender, FormClosingEventArgs e)
        {
            //e.Cancel = false;
            //DialogResult = DialogResult.Cancel; 
            //Application.Exit();
        }

        int i = 1;
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (i == 1)
            {
                string selected = listView1.SelectedItems[0].Text;
                Form2 f2 = new Form2(selected, localAll);
                f2.ShowDialog();
                i--;
            }
            else
            {
                i++;
            }
        }
        
        private enum WtsInfoClass
        {
            WTSUserName = 5,
            WTSDomainName = 7,
        }
        [DllImport("Wtsapi32.dll")]
        private static extern bool WTSQuerySessionInformation(IntPtr hServer, int sessionId, WtsInfoClass wtsInfoClass, out IntPtr ppBuffer, out int pBytesReturned);
        [DllImport("Wtsapi32.dll")]
        private static extern void WTSFreeMemory(IntPtr pointer);
        private static string GetUsername(int sessionId, bool prependDomain = true)
        {
            IntPtr buffer;
            int strLen;
            string username = "SYSTEM";
            if (WTSQuerySessionInformation(IntPtr.Zero, sessionId, WtsInfoClass.WTSUserName, out buffer, out strLen) && strLen > 1)
            {
                username = Marshal.PtrToStringAnsi(buffer);
                WTSFreeMemory(buffer);
                if (prependDomain)
                {
                    if (WTSQuerySessionInformation(IntPtr.Zero, sessionId, WtsInfoClass.WTSDomainName, out buffer, out strLen) && strLen > 1)
                    {
                        username = Marshal.PtrToStringAnsi(buffer) + "\\" + username;
                        WTSFreeMemory(buffer);
                    }
                }
            }
            return username;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //this.Refresh();
            //this.Form1_Load(sender, e);
            this.Hide();
            Form1 f1 = new Form1();
            f1.Show();
            /*this.Show();
            this.Form1_Load(sender, e);*/
        }
    }
}