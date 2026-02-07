using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        Dictionary<string,int> _items =new Dictionary<string,int>();
         
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtBoxItemName.Text;
                int code = Convert.ToInt32(txtBoxItemCode.Text);

                _items.Add(name,code);

                lstBox1.Items.Add(code +  "-" + name);
                txtBoxItemCode.Clear();
                txtBoxItemName.Clear();

            }
            catch(Exception Ex)
            {
                MessageBox.Show("an error accured : "  + Ex.Message + "\n" + Ex.StackTrace);
            }
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtBoxItemName.Text;
                int code = Convert.ToInt32(txtBoxItemCode.Text);

                _items.Add(name,code);

                lstBox1.Items.Add(code + " -"+  name);

                txtBoxItemCode.Clear();
                txtBoxItemName.Clear();

            }
            catch(Exception Ex)
            { 
                MessageBox.Show("an error accured : "  + Ex.Message + "\n" + Ex.StackTrace);
            }
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1.ActiveForm.Close();
        }

        private void clearAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lstBox1.Items.Clear();
        }

        private void toolStripButton1_Click_1(object sender, EventArgs e)
        {
            lstBox1.Items.RemoveAt(lstBox1.SelectedIndex);
        }

        private void lstBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        
        }
       
    }
}
