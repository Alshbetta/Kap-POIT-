using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;

namespace laba_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            List<string> list = new List<string>() { "128 бит", "160 бит", "256 бит", "384 бит", "512 бит" };
            foreach (string s in list)
            {
                listOfSizes.Items.Add(s);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void buttonHashing_Click(object sender, EventArgs e)
        {
            if (textFoHash.Text == "" || textFoHash.Text == string.Empty)
            {
                MessageBox.Show("Введите текст для хэширования.");
            }
            else
            {
                if (listOfSizes.Text == "" || listOfSizes.Text == string.Empty)
                {
                    MessageBox.Show("Выберете длину хэша.");
                }
                else
                {
                    switch (listOfSizes.SelectedIndex)
                    {
                        case 0:
                            using (MD5 md5 = MD5.Create())
                            {
                                byte[] inputBytes = Encoding.UTF8.GetBytes(textFoHash.Text);
                                byte[] hashBytes = md5.ComputeHash(inputBytes);
                                PrintResult(hashBytes);                                
                            }
                            break;
                        case 1:
                            using (SHA1 sha1 = SHA1.Create())
                            {
                                byte[] inputBytes = Encoding.UTF8.GetBytes(textFoHash.Text);
                                byte[] hashBytes = sha1.ComputeHash(inputBytes);
                                PrintResult(hashBytes);
                            }
                            break;
                        case 2: 
                            using (SHA256 sha256 = SHA256.Create())
                            {
                                byte[] inputBytes = Encoding.UTF8.GetBytes(textFoHash.Text);
                                byte[] hashBytes = sha256.ComputeHash(inputBytes);
                                PrintResult(hashBytes);
                            }
                            break;
                        case 3:
                            using (SHA384 sha384 = SHA384.Create())
                            {
                                byte[] inputBytes = Encoding.UTF8.GetBytes(textFoHash.Text);
                                byte[] hashBytes = sha384.ComputeHash(inputBytes);
                                PrintResult(hashBytes);
                            }
                            break;
                        case 4:
                            using (SHA512 sha512 = SHA512.Create())
                            {
                                byte[] inputBytes = Encoding.UTF8.GetBytes(textFoHash.Text);
                                byte[] hashBytes = sha512.ComputeHash(inputBytes);
                                PrintResult(hashBytes);
                            }
                            break;
                    }
                    
                    
                }
            }
        }

        public void PrintResult(byte[] hashBytes)
        {
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < hashBytes.Length; i++)
            {
                builder.Append(hashBytes[i].ToString("x2"));
            }
            textResult.Text += builder.ToString() + "\n";
        }
    }
}