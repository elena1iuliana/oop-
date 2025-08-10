using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //=================================
        double numar = 0, numar_memorie = 0;
        int operatie = -1;
        bool anuleaza = true;

        double daNumar()
        {
            double nr;
            try
            {
                nr = Convert.ToDouble(this.rezultat.Text);
            }
            catch (Exception)
            {
                nr = 0;
            }
            return nr;
        }



        void apas_buton_numar(Object sender, System.EventArgs e)
        {
            Button b = (Button)sender;//trebuie sa caut asta
            if (rezultat.Text.Length < 20)
            {
                if (anuleaza || rezultat.Text.Equals("0"))
                    rezultat.Text = b.Text;
                else
                    rezultat.Text = rezultat.Text + b.Text;
            }
            anuleaza = false;
            buton_operatie_egal.Focus();
        }

        void apas_buton_operatie(Object sender, System.EventArgs e)
        {
            Button b = (Button)sender;
            if (b.Text.Equals("C"))
            {
                rezultat.Text = "0";
                numar = 0;
                operatie = -1;
            }
            else if (b.Text.Equals("CE"))
            {
                rezultat.Text = Convert.ToString(numar);
                operatie = -1;
            }
            else if (b.Text.Equals("Back"))
            {
                if (rezultat.Text.Length > 1)
                    rezultat.Text = rezultat.Text.Substring(0, rezultat.Text.Length - 1);
                else
                    rezultat.Text = "0";
            }
            else if (b.Text.Equals("MC"))
            {
                numar_memorie = 0;
                stare_memorie.Text = "";
            }
            else if (b.Text.Equals("MR"))
            {
                rezultat.Text = Convert.ToString(numar_memorie);
            }
            else if (b.Text.Equals("M+"))
            {
                numar_memorie += daNumar();
                if (numar_memorie != 0)
                    stare_memorie.Text = "M";
                else
                    stare_memorie.Text = "";
            }
            else if (b.Text.Equals("M-"))
            {
                numar_memorie -= daNumar();
                if (numar_memorie != 0)
                    stare_memorie.Text = "M";
                else
                    stare_memorie.Text = "";
            }
            else if (b.Text.Equals("+/-"))
            {
                if (daNumar() != 0)
                {
                    if (!rezultat.Text.Substring(0, 1).Equals("-"))
                        rezultat.Text = "-" + rezultat.Text;
                    else
                        rezultat.Text = rezultat.Text.Substring(1, rezultat.Text.Length - 1);
                }
            }
            else if (b.Text.Equals("."))
            {
                if (rezultat.Text.IndexOf(".") < 0)//daca nu exista deja
                    rezultat.Text = rezultat.Text + ".";
            }
            else if (b.Text.Equals("+"))
            {
                numar = daNumar();
                operatie = 0;
                anuleaza = true;
            }
            else if (b.Text.Equals("-"))
            {
                numar = daNumar();
                operatie = 1;
                anuleaza = true;
            }
            else if (b.Text.Equals("*"))
            {
                numar = daNumar();
                operatie = 2;
                anuleaza = true;
            }
            else if (b.Text.Equals("/"))
            {
                numar = daNumar();
                operatie = 3;
                anuleaza = true;
            }
            else if (b.Text.Equals("sqrt"))
            {
                numar = Math.Sqrt(daNumar());
                rezultat.Text = Convert.ToString(numar);
                anuleaza = true;
            }
            else if (b.Text.Equals("%"))
            {
                rezultat.Text = Convert.ToString(daNumar() / 100);
                anuleaza = true;
            }
            else if (b.Text.Equals("1/x"))
            {
                try
                {
                    numar = 1 / daNumar();//are implementat Infinity
                    rezultat.Text = Convert.ToString(numar);
                    operatie = -1;
                }
                catch (Exception)
                {
                    rezultat.Text = "Cannot divide by zero.";
                }
                operatie = -1;
                anuleaza = true;
            }
            else if (b.Text.Equals("="))
            {
                switch (operatie)
                {
                    case 0://adunare
                        numar = numar + daNumar();
                        rezultat.Text = Convert.ToString(numar);
                        break;
                    case 1://scadere
                        numar = numar - daNumar();
                        rezultat.Text = Convert.ToString(numar);
                        break;
                    case 2://inmultire
                        numar = numar * daNumar();
                        rezultat.Text = Convert.ToString(numar);
                        break;
                    case 3://impartire
                        try
                        {//are implementat Infinity
                            numar = numar / daNumar();
                            rezultat.Text = Convert.ToString(numar);
                        }
                        catch (Exception)
                        {
                            rezultat.Text = "Cannot divide by zero.";
                        }
                        break;
                }
                anuleaza = true;
            }
            buton_operatie_egal.Focus();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Author: Marius Apetrii.","About Calculator");
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(rezultat.SelectedText);
        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rezultat.SelectedText = Clipboard.GetText();
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fd.Font = rezultat.Font;
            fd.ShowDialog();
            rezultat.Font = fd.Font;
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cd.Color = rezultat.ForeColor;
            cd.ShowDialog();
            rezultat.ForeColor = cd.Color;
        }

        private void copyToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(rezultat.SelectedText);
        }

        private void pasteToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            rezultat.SelectedText = Clipboard.GetText();
        }

    }
}
