using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace CursValutar
{
    class Valuta
    {
        string moneda;
        double valoare;
        Image img;
        public Valuta(string moneda, double valoare,Image img)
        {
            this.moneda = moneda;
            this.valoare = valoare;
            this.img = img;
        }
        public string Moneda
        {
            get { return moneda; }
        }
        public double Valoare
        {
            get { return valoare; }
            set { this.valoare = value; }
        }
        public Image Imagine
        {
            get { return img; }
        }
    }
    class CursValutar
    {
        static string url = "https://www.bnr.ro/nbrfxrates.xml";
        string banca;
        string moneda;
        DateTime data;
        BackgroundWorker bw;
        System.Windows.Forms.PictureBox p;
        Image img;
        Graphics g;
        static Font f = new Font("Times New Roman", 16);
        StringFormat sf;
        static Dictionary<string, Valuta> valute;
        
        public CursValutar(System.Windows.Forms.PictureBox p,string banca,string moneda)
        {
            this.banca = banca;
            this.moneda = moneda;
            bw = new BackgroundWorker();
            bw.WorkerReportsProgress = true;
            bw.DoWork += Bw_DoWork;
            bw.RunWorkerCompleted += Bw_RunWorkerCompleted;
            bw.ProgressChanged += Bw_ProgressChanged;
            this.p = p;
            p.Paint += P_Paint;
            img = new Bitmap(p.Width, p.Height);
            g = Graphics.FromImage(img);
            sf = new StringFormat();
            sf.LineAlignment = StringAlignment.Center;
            valute = new Dictionary<string, Valuta>();
            valute.Add("EUR", new Valuta("EUR", 0, Image.FromFile("Imagini/EUR.gif")));
            valute.Add("GBP", new Valuta("GBP", 0, Image.FromFile("Imagini/GBP.gif")));
            valute.Add("USD", new Valuta("USD", 0, Image.FromFile("Imagini/USD.gif")));
            valute.Add("XAU", new Valuta("XAU", 0, Image.FromFile("Imagini/XAU.gif")));
        }

        private void P_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            e.Graphics.DrawImage(img, 0, 0);
        }

        private void Bw_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            p.Refresh();
        }

        private void Bw_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            g.Clear(Color.White);
            Rectangle r = new Rectangle(0, 0, img.Width, img.Height / 5);
            sf.Alignment = StringAlignment.Center;
            g.DrawString("Curs valutar din "+data.Day+"-"+data.Month+"-"+data.Year, f, Brushes.DarkBlue, r, sf);
            sf.Alignment = StringAlignment.Far;
            r.Y += r.Height;
            g.DrawImage(valute["EUR"].Imagine,r.X+5,r.Y+5,3*(r.Height-10)/2,r.Height-10);
            g.DrawString(valute["EUR"].Valoare.ToString(), f, Brushes.DarkBlue, r, sf);
            r.Y += r.Height;
            g.DrawImage(valute["GBP"].Imagine, r.X + 5, r.Y + 5, 3 * (r.Height - 10) / 2, r.Height - 10);
            g.DrawString(valute["GBP"].Valoare.ToString(), f, Brushes.DarkBlue, r, sf);
            r.Y += r.Height;
            g.DrawImage(valute["USD"].Imagine, r.X + 5, r.Y + 5, 3 * (r.Height - 10) / 2, r.Height - 10);
            g.DrawString(valute["USD"].Valoare.ToString(), f, Brushes.DarkBlue, r, sf);
            r.Y += r.Height;
            g.DrawImage(valute["XAU"].Imagine, r.X + 5, r.Y + 5, 3 * (r.Height - 10) / 2, r.Height - 10);
            g.DrawString(valute["XAU"].Valoare.ToString(), f, Brushes.DarkBlue, r, sf);

            p.Refresh();
        }

        private void Bw_DoWork(object sender, DoWorkEventArgs e)
        {
            g.Clear(Color.White);
            Rectangle r = new Rectangle(0, 0, img.Width, img.Height / 2);
            sf.Alignment = StringAlignment.Center;
            g.DrawString("Preluare curs valutar...", f, Brushes.DarkBlue, r, sf);
            r = new Rectangle(img.Width / 10, img.Height / 2 + 10, 4 * img.Width / 5*5/100, 25);
            g.FillRectangle(Brushes.Green, r);
            r.Width = 4 * img.Width / 5;
            g.DrawRectangle(Pens.Black, r);
            bw.ReportProgress(5);
            XmlTextReader reader = new XmlTextReader(url);
            while (reader.Read())
            {
                if (reader.NodeType == XmlNodeType.Element)
                {
                    if (reader.Name == "PublishingDate")
                    {
                        reader.Read();
                        string[] tmp = reader.Value.Split('-');
                        data = new DateTime(Convert.ToInt32(tmp[0]), Convert.ToInt32(tmp[1]), Convert.ToInt32(tmp[2]));
                    }
                    else if (reader.Name == "Rate")
                    {
                        string tmp = reader.GetAttribute("currency");
                        reader.Read();
                        try
                        {
                            valute[tmp].Valoare = Convert.ToDouble(reader.Value);
                        }
                        catch { }
                    }
                }
            }
        }

        public string Banca
        {
            get { return banca; }
        }
        public string Moneda
        {
            get { return moneda; }
        }
        public DateTime Data
        {
            get { return data; }
        }
        public void preiaCursValutar()
        {
            bw.RunWorkerAsync();
        }
    }
}
