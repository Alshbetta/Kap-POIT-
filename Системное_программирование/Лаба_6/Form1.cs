using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.Win32;
using System.Diagnostics;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace Лаба_6
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            button1.Hide();
            button2.Hide();
            LoadRegistryKeys(treeView1);
            /*RegistryKey classesRoot = Registry.ClassesRoot;
            treeView1.Nodes.Add(new TreeNode(classesRoot.Name));
            String[] regClassesRootKeyArray;
            regClassesRootKeyArray = Registry.ClassesRoot.GetSubKeyNames();
            foreach (String subKey in regClassesRootKeyArray)
            {
                TreeNode node = new TreeNode() { Name = "node", Text = subKey };
                treeView1.Nodes[0].Nodes.Add(node);
                //treeView1.
            }
            /*
            GetKey(classesRoot, 0);*/
            /*RegistryKey currentUser = Registry.CurrentUser;
            treeView1.Nodes.Add(new TreeNode(currentUser.Name));
            GetKey(currentUser, 1);
            RegistryKey localMachine = Registry.LocalMachine;
            /*RegistryKey hkSoftware = localMachine.OpenSubKey("Software");
            RegistryKey hkMicrosoft = hkSoftware.OpenSubKey("Microsoft");*/

            /*treeView1.Nodes.Add(new TreeNode(localMachine.Name));
            GetKey(localMachine, 2);
            /*foreach (string node in localMachine.GetSubKeyNames())
            {
                treeView1.Nodes[2].Nodes.Add(node);
            }*/
            /*RegistryKey users = Registry.Users;
            treeView1.Nodes.Add(new TreeNode(users.Name));
            GetKey(users, 3);
            RegistryKey currentConfig = Registry.CurrentConfig;
            treeView1.Nodes.Add(new TreeNode(currentConfig.Name));
            GetKey(currentConfig, 4);*/
            //treeView1.SelectedNode = null;
        }

        public void LoadRegistryKeys(System.Windows.Forms.TreeView treeView)
        {

            RegistryKey classesRoot = Registry.ClassesRoot;

            TreeNode classesRootNode = new TreeNode(classesRoot.Name);
            treeView.Nodes.Add(classesRootNode);

            LoadSubKeys(classesRoot, classesRootNode);

            RegistryKey currentUser = Registry.CurrentUser;

            TreeNode currentUserNode = new TreeNode(currentUser.Name);
            treeView.Nodes.Add(currentUserNode);

            LoadSubKeys(currentUser, currentUserNode);


            RegistryKey localMachine = Registry.LocalMachine;

            TreeNode localMachineNode = new TreeNode(localMachine.Name);
            treeView.Nodes.Add(localMachineNode);

            LoadSubKeys(localMachine, localMachineNode);


            RegistryKey users = Registry.Users;

            TreeNode usersNode = new TreeNode(users.Name);
            treeView.Nodes.Add(usersNode);

            LoadSubKeys(users, usersNode);



            RegistryKey currentConfig = Registry.CurrentConfig;

            TreeNode currentConfigNode = new TreeNode(currentConfig.Name);
            treeView.Nodes.Add(currentConfigNode);

            LoadSubKeys(currentConfig, currentConfigNode);

        }

        private void LoadSubKeys(RegistryKey parentKey, TreeNode parentNode)
        {
            try
            {
                foreach (string subKeyName in parentKey.GetSubKeyNames())
                {
                    RegistryKey subKey = parentKey.OpenSubKey(subKeyName);

                    TreeNode subNode = new TreeNode(subKeyName);

                    LoadSubKeys(subKey, subNode);

                    parentNode.Nodes.Add(subNode);
                }

                /*foreach (string valueName in parentKey.GetValueNames())
                {
                    object value = parentKey.GetValue(valueName);

                    TreeNode valueNode = new TreeNode($"{valueName}: {value}");

                    parentNode.Nodes.Add(valueNode);
                }*/
            }
            catch (System.Exception)
            {
                Debug.WriteLine("access denied");
            }
        }

        /*public System.Windows.Forms.TreeView TreeReg(System.Windows.Forms.TreeView treeView, RegistryKey key)
        {
            
            if(treeView.Nodes.Count == 1)
            {
                /*for (int i = 0; i < treeView.Nodes.Count; i++)
                {
                    RegistryKey registry = RegistryKey.
                }*/
        /*string[] names = key.GetSubKeyNames();
        if (names != null) 
        {
            for(int i = 0; i < names.Length; i++)
            {
                treeView.Nodes[0].Nodes.Add(names[i]);
                treeView.Nodes[0].Nodes[i].Nodes.AddRange(NodeReg(treeView.Nodes[0].Nodes[i].Nodes, key.OpenSubKey(names[i])));
            }
        }

    }
    return treeView;

}*/

        /*public TreeNode[] NodeReg(TreeNodeCollection treecollection, RegistryKey key)
        {

            
        }*/

        public void GetKey(RegistryKey rk, int c)
        {

            string[] clr = rk.GetSubKeyNames();
            int i = 0;
            foreach (string node in clr)
            {
                try
                {
                    treeView1.Nodes[c].Nodes.Add(node);
                    if (rk.OpenSubKey(node).GetSubKeyNames() != null)
                    {

                        foreach (string nod in rk.OpenSubKey(node).GetSubKeyNames())
                        {
                            int y = 0;
                            treeView1.Nodes[c].Nodes[i].Nodes.Add(nod);
                            if (rk.OpenSubKey(node).OpenSubKey(nod).GetSubKeyNames() != null)
                            {
                                int x = 0;
                                foreach (string no in rk.OpenSubKey(node).OpenSubKey(nod).GetSubKeyNames())
                                {
                                    treeView1.Nodes[c].Nodes[i].Nodes[y].Nodes.Add(no);
                                    if (rk.OpenSubKey(node).OpenSubKey(nod).OpenSubKey(no).GetSubKeyNames() != null)
                                    {
                                        foreach (string n in rk.OpenSubKey(node).OpenSubKey(nod).OpenSubKey(no).GetSubKeyNames())
                                        {
                                            treeView1.Nodes[c].Nodes[i].Nodes[y].Nodes[x].Nodes.Add(n);
                                        }
                                    }
                                    x++;
                                }

                            }
                            y++;
                        }


                    }
                    i++;

                }
                catch { }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        int q = 0;

        RegistryKey selected = Registry.LocalMachine;
        string path;

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (q == 0) q++;
            else
            {
                button1.Show();
                button2.Show();
                listView2.Items.Clear();
                //label1.Text = "good";
                string[] path = treeView1.SelectedNode.FullPath.Trim().Split('\\');
                this.path = treeView1.SelectedNode.FullPath.Trim();
                RegistryKey reg = Registry.LocalMachine;
                switch (path[0])
                {
                    case "HKEY_CLASSES_ROOT":
                        reg = RegistryKey.OpenBaseKey(RegistryHive.ClassesRoot, RegistryView.Registry64);
                        break;
                    case "HKEY_CURRENT_USER":
                        reg = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64);
                        break;
                    case "HKEY_LOCAL_MACHINE":
                        reg = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
                        break;
                    case "HKEY_USERS":
                        reg = RegistryKey.OpenBaseKey(RegistryHive.Users, RegistryView.Registry64);
                        break;
                    case "HKEY_CURRENT_CONFIG":
                        reg = RegistryKey.OpenBaseKey(RegistryHive.CurrentConfig, RegistryView.Registry64);
                        break;
                }
                RegistryKey ne = reg;
                string line = "";
                for (int v = 1; v < path.Length; v++)
                {
                    if (v == path.Length - 1)
                    {
                        line += path[v];
                    }
                    else line += path[v] + "\\";
                }
                if (path.Length != 1)
                {
                    try
                    {
                        ne = reg.OpenSubKey(line, true);
                    }
                    catch (System.Security.SecurityException)
                    {
                        MessageBox.Show("Доступ закрыт.");
                    }
                }
                int f = 1;
                while (ne == null)
                {
                    for (int v = 1; v < path.Length - f; v++)
                    {
                        if (v == path.Length - 1 - f)
                        {
                            line += path[v];
                        }
                        else line += path[v] + "\\";
                    }
                    try
                    {
                        ne = reg.OpenSubKey(line, false);
                    }
                    catch (System.Security.SecurityException)
                    {
                        MessageBox.Show("Доступ закрыт.");
                    }
                    f++;
                }
                selected = ne;
                string[] names = ne.GetValueNames();
                int i = 1;
                if (names.Length > 0)
                {
                    foreach (string name in names)
                    {
                        //object type = ne.GetValue(name);
                        //if (type.GetType() == Byte) ;
                        string[] row = new string[] { name, ne.GetValueKind(name).ToString(), ne.GetValue(name).ToString() };
                        listView2.Items.Add(new ListViewItem(row));
                        i++;
                    }
                }
                else;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddValue av = new AddValue(selected);
            av.ShowDialog();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AddKey ak = new AddKey(selected);
            ak.ShowDialog();
            this.Hide();
        }
    }
}