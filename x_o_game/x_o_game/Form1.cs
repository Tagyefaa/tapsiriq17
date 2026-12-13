using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace KvadratOyun
{
    public partial class Form1 : Form
    {
        Button[] secimDuyme;
        Random teyinat = new Random();
        string istifadeci = "O";
        string masin = "X";
        string aktivSimvol = "X";
        int sonlanma = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void yenidenBaslatBtn_Click(object sender, EventArgs e)
        {
            OyunaBasla();
        }

        void OyunaBasla()
        {
            foreach (Button btn in secimDuyme)
            {
                btn.Text = "";
                btn.BackColor = Color.White;
            }

            string muvveqqeti = istifadeci;
            istifadeci = masin;
            masin = muvveqqeti;

            aktivSimvol = "X";
            sonlanma = 0;
            gedisLabel.Text = aktivSimvol;

            if (aktivSimvol == masin)
            {
                MasinGedisi();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            secimDuyme = new Button[]
            {
                qutu1, qutu2, qutu3,
                qutu4, qutu5, qutu6,
                qutu7, qutu8, qutu9
            };

            foreach (Button btn in secimDuyme)
            {
                btn.Click += DuymeBasildi;
            }

            OyunaBasla();
        }

        void DuymeBasildi(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (sonlanma == 1 || aktivSimvol != istifadeci || btn.Text != "")
            {
                return;
            }

            btn.Text = istifadeci;
            VeziyyetiYoxla(istifadeci);

            if (sonlanma == 0)
            {
                aktivSimvol = masin;
                gedisLabel.Text = aktivSimvol;
                MasinGedisi();
            }
        }

        void MasinGedisi()
        {
            if (sonlanma == 1)
            {
                return;
            }

            List<Button> bosQutular = new List<Button>();
            foreach (Button btn in secimDuyme)
            {
                if (btn.Text == "")
                {
                    bosQutular.Add(btn);
                }
            }

            if (bosQutular.Count > 0)
            {
                int nomre = teyinat.Next(bosQutular.Count);
                bosQutular[nomre].Text = masin;
                VeziyyetiYoxla(masin);

                if (sonlanma == 0)
                {
                    aktivSimvol = istifadeci;
                    gedisLabel.Text = aktivSimvol;
                }
            }
        }

        void VeziyyetiYoxla(string isare)
        {
            int doluXana = 0;
            foreach (Button btn in secimDuyme)
            {
                if (btn.Text != "")
                {
                    doluXana++;
                }
            }

            int[,] xettler = new int[,]
            {
                { 0, 4, 8 },
                { 2, 4, 6 },
                { 0, 1, 2 },
                { 3, 4, 5 },
                { 6, 7, 8 },
                { 0, 3, 6 },
                { 1, 4, 7 },
                { 2, 5, 8 }
            };

            for (int i = 0; i < 8; i++)
            {
                int x1 = xettler[i, 0];
                int x2 = xettler[i, 1];
                int x3 = xettler[i, 2];

                if (secimDuyme[x1].Text == isare && secimDuyme[x2].Text == isare && secimDuyme[x3].Text == isare)
                {
                    secimDuyme[x1].BackColor = Color.Aqua;
                    secimDuyme[x2].BackColor = Color.Aqua;
                    secimDuyme[x3].BackColor = Color.Aqua;
                    sonlanma = 1;
                    MessageBox.Show(isare + " qalib");
                    return;
                }
            }

            if (doluXana == 9)
            {
                sonlanma = 1;
                MessageBox.Show("Heç-heçə");
            }
        }
    }
}
