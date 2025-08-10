using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ceas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            f = new System.Drawing.Font("Time New Roman", 18, FontStyle.Bold);
            creion1 = new Pen(Color.Blue, 4);
        }

        //===========================================================================================

        int w, h;
        float hh, mm, ss;//ora,minut,secunda
        float r;//raza
        int x0, y0;//centrul
        Image img;
        Graphics g;

        System.Drawing.Font f;
        SizeF ms;
        Pen creion1;
        Pen creion2;

        void deseneaza()
        {
            PointF P1, P2;
            g.Clear(Color.White);
            g.DrawEllipse(Pens.Blue, x0 - r, y0 - r, 2 * r, 2 * r);
            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            ms = g.MeasureString("XII", f);
            g.DrawString("XII", f, Brushes.Black, new RectangleF(new PointF(x0 - ms.Width / 2, y0 - r - ms.Height), ms), sf);
            ms = g.MeasureString("VI", f);
            g.DrawString("VI", f, Brushes.Black, new RectangleF(new PointF(x0 - ms.Width / 2, y0 + r), ms), sf);
            ms = g.MeasureString("III", f);
            g.DrawString("III", f, Brushes.Black, new RectangleF(new PointF(x0 + r, y0 - ms.Height / 2), ms), sf);
            ms = g.MeasureString("IX", f);
            g.DrawString("IX", f, Brushes.Black, new RectangleF(new PointF(x0 - r - ms.Width, y0 - ms.Height / 2), ms), sf);
            for (int i = 0; i < 60; i++)
            {
                P1 = new PointF(x0 + r * 0.97F * (float)Math.Cos(i * Math.PI / 30), y0 + r * 0.97F * (float)Math.Sin(i * Math.PI / 30));
                P2 = new PointF(x0 + r * (float)Math.Cos(i * Math.PI / 30), y0 + r * (float)Math.Sin(i * Math.PI / 30));
                g.DrawLine(new Pen(Color.Blue, 1), P1, P2);
            }
            for (int i = 0; i < 12; i++)
            {
                P1 = new PointF(x0 + r * 0.92F * (float)Math.Cos(i * Math.PI / 6), y0 + r * 0.92F * (float)Math.Sin(i * Math.PI / 6));
                P2 = new PointF(x0 + r * (float)Math.Cos(i * Math.PI / 6), y0 + r * (float)Math.Sin(i * Math.PI / 6));
                g.DrawLine(new Pen(Color.Blue, 3), P1, P2);
            }

            hh = hh - 3 + mm / 60;
            mm = mm - 15;
            ss = ss - 15;

            //ora
            P1 = new PointF(x0 - r * 0.05F * (float)Math.Cos(hh * Math.PI / 6), y0 - r * 0.05F * (float)Math.Sin(hh * Math.PI / 6));
            P2 = new PointF(x0 + r * 0.5F * (float)Math.Cos(hh * Math.PI / 6), y0 + r * 0.5F * (float)Math.Sin(hh * Math.PI / 6));
            g.DrawLine(new Pen(Color.Red, 6), P1, P2);
            //minut
            P1 = new PointF(x0 - r * 0.07F * (float)Math.Cos(mm * Math.PI / 30), y0 - r * 0.07F * (float)Math.Sin(mm * Math.PI / 30));
            P2 = new PointF(x0 + r * 0.7F * (float)Math.Cos(mm * Math.PI / 30), y0 + r * 0.7F * (float)Math.Sin(mm * Math.PI / 30));
            g.DrawLine(new Pen(Color.Red, 4), P1, P2);
            //secunda
            P1 = new PointF(x0 - r * 0.09F * (float)Math.Cos(ss * Math.PI / 30), y0 - r * 0.09F * (float)Math.Sin(ss * Math.PI / 30));
            P2 = new PointF(x0 + r * 0.9F * (float)Math.Cos(ss * Math.PI / 30), y0 + r * 0.9F * (float)Math.Sin(ss * Math.PI / 30));
            g.DrawLine(new Pen(Color.Green, 2), P1, P2);

            g.FillEllipse(Brushes.Blue, x0 - 4, y0 - 4, 8, 8);
            p.Refresh();
        }
        void redimensioneaza()
        {
            hh = DateTime.Now.Hour;
            mm = DateTime.Now.Minute;
            ss = DateTime.Now.Second;
            w = this.ClientSize.Width;
            h = this.ClientSize.Height;
            img = new Bitmap(w, h);
            g = Graphics.FromImage(img);
            x0 = w / 2;
            y0 = h / 2;
            f = new System.Drawing.Font(f.Name, 18 + (w < h ? w - 300 : h - 300) / 20, f.Style);
            ms = g.MeasureString("XII", f);
            int temp = 20 + (int)((ms.Width <= ms.Height) ? ms.Height : ms.Width);//distanta de la cercul ceasului la cea mai apropiata margine
            r = (w <= h) ? w / 2 - temp : h / 2 - temp;

            p.Location = new Point(0, 0);
            p.Width = w;
            p.Height = h;

            deseneaza();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            hh = DateTime.Now.Hour;
            mm = DateTime.Now.Minute;
            ss = DateTime.Now.Second;
            timer1.Start();
            this.Refresh();
            redimensioneaza();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            hh = DateTime.Now.Hour;
            mm = DateTime.Now.Minute;
            ss = DateTime.Now.Second;
            deseneaza();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (this.Width < 200) this.Width = 200;
            if (this.Height < 200) this.Height = 200;
            redimensioneaza();
        }

        private void p_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawImage(img, 0, 0, w, h);
        }

        private void iesireToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Environment.Exit(1);
        }

        private void schimbaFormaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.ControlBox)
            {
                this.Text = "";
                this.ControlBox = false;
                int xx = 5;
                int yy = 5;
                int ww = this.Width - 10;
                int hh = this.Height - 10;
                System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
                this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;

                gp.AddLine(xx + ww / 3, yy, xx + 2 * ww / 3, yy);
                gp.AddLine(xx + ww * 2 / 3, yy, xx + ww, yy + hh / 3);
                gp.AddLine(xx + ww, yy + hh / 3, xx + ww, yy + 2 * hh / 3);
                gp.AddLine(xx + ww, yy + 2 * hh / 3, xx + 2 * ww / 3, yy + hh);
                gp.AddLine(xx + 2 * ww / 3, yy + hh, xx + ww / 3, yy + hh);
                gp.AddLine(xx + ww / 3, yy + hh, xx, yy + 2 * hh / 3);
                gp.AddLine(xx, yy + 2 * hh / 3, xx, yy + hh / 3);

                this.Region = new System.Drawing.Region(gp);
            }
            else
            {
                this.Text = "Ceas analogic";
                this.ControlBox = true;
                this.Region = null;
                this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            }
        }
    }
}
