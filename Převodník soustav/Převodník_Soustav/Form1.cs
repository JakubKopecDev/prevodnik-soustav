using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Převodník_Soustav
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //převod z dekadické do binární
        private void button1_Click(object sender, EventArgs e)
        {
            inOut.Text = "";
            List<int> binarniCislo = new List<int>();
            int dec = Convert.ToInt32(numericUpDown1.Value);
            while (dec > 0)
            {
                binarniCislo.Add(dec % 2);
                dec = dec / 2;
            }
            binarniCislo.Reverse();
            for (int i = 0; i < binarniCislo.Count; i++)
            {
                inOut.Text += Convert.ToString(binarniCislo[i]);

            }
        }

        //převod z binární do dekadické
        private void button2_Click(object sender, EventArgs e)
        {
            
            int finalni = 0;
            String bin;

            bin = inOut.Text;

            int[] pole = new int[bin.Length];   
            
            for (int i = 0; i < bin.Length; i++)
            {
                pole[i] = (bin[i]-'0');
            }

            Array.Reverse(pole);

           

            for (int i = 0; i < pole.Length; i++)
            {

               

                if (pole[i] == 1)
                {

                    finalni += Convert.ToInt32(Math.Pow(2, i));

                }
                else { finalni += 0; }
              

            }
            numericUpDown1.Value = finalni;
            
        }
    }
}
