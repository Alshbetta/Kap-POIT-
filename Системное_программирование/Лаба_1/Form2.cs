using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Лаба_1
{
    public partial class Form2 : Form
    {
        public Form2(string index, Process[] localAll)
        {

            InitializeComponent();
            foreach (Process proc in localAll)
            {
                if (proc.Id == int.Parse(index))
                {
                    label1.Text = "Id - " + proc.Id + "\nПроцесс - " + proc.ProcessName;
                    ProcessThreadCollection threads = proc.Threads;
                    foreach (ProcessThread thread in threads)
                    {
                        try
                        {
                            string[] row = new string[] { thread.Id.ToString(), thread.PriorityLevel.ToString() };
                            listView1.Items.Add(new ListViewItem(row));
                        }
                        catch (Exception)
                        {
                            string[] row = new string[] { thread.Id.ToString(), "Unknown" };
                            listView1.Items.Add(new ListViewItem(row));
                        }
                    }
                    break;
                }
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
