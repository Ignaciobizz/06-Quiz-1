using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _06_Quiz_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnNames_Click(object sender, EventArgs e)
        {
            string[] names = { "Allen", "Thea", "Aeirouz", "Chylou", "Laurenz", "Gian" };

            listBox1.Items.Clear();

            foreach (string name in names)
            {
                listBox1.Items.Add(name);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnArray2D_Click(object sender, EventArgs e)
        {
            char[,] letters =
            {
        { 'A', 'B', 'C' },
        { 'D', 'E', 'F' }
    };

            listBox1.Items.Clear();

            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    listBox1.Items.Add(letters[i, j]);
                }
            }
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string message = txtMessage.Text;

            if (message.Contains("hello"))
            {
                MessageBox.Show("The message contains 'hello'");
            }
            else
            {
                MessageBox.Show("The message does NOT contain 'hello'");
            }
        }
    }
}
