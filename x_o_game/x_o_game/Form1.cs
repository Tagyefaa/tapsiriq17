namespace x_o_game
{
    public partial class Form1 : Form
    {
        Button[] qutular;
        Random rnd = new Random();
        string men = "X";
        string komp = "O";
        string novbe = "X";
        int oyunBitdi = 0;

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            qutular = new Button[]
            {
                button1, button2, button3,
                button4, button5, button6,
                button7, button8, button9
            };

            foreach (Button b in qutular)
            {
                b.Click += QutuBas;
            }

            OyunBasla();
        }
        void OyunBasla()
        {
            foreach (Button b in qutular)
            {
                b.Text = "";
                b.BackColor = Color.White;
            }

            if (men == "X")
            {
                men = "O";
                komp = "X";
            }
            else
            {
                men = "X";
                komp = "O";
            }

            novbe = "X";
            oyunBitdi = 0;
            label2.Text = novbe;

            if (novbe == komp)
            {
                KompGedis();
            }
        }
        void QutuBas(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            if (oyunBitdi == 1 || novbe != men || b.Text != "")
            {
                return;
            }

            b.Text = men;
            Yoxla(men);

            if (oyunBitdi == 0)
            {
                novbe = komp;
                label2.Text = novbe;
                KompGedis();
            }
        }
        void KompGedis()
        {
            if (oyunBitdi == 1)
            {
                return;
            }

            List<Button> bos = new List<Button>();
            foreach (Button b in qutular)
            {
                if (b.Text == "")
                {
                    bos.Add(b);
                }
            }

            if (bos.Count > 0)
            {
                int sec = rnd.Next(bos.Count);
                bos[sec].Text = komp;
                Yoxla(komp);

                if (oyunBitdi == 0)
                {
                    novbe = men;
                    label2.Text = novbe;
                }
            }
        }
        void Yoxla(string simvol)
        {
            int[,] xet = new int[,]
            {
                { 0, 1, 2 },
                { 3, 4, 5 },
                { 6, 7, 8 },
                { 0, 3, 6 },
                { 1, 4, 7 },
                { 2, 5, 8 },
                { 0, 4, 8 },
                { 2, 4, 6 }
            };

            for (int i = 0; i < 8; i++)
            {
                int a = xet[i, 0];
                int b = xet[i, 1];
                int c = xet[i, 2];

                if (qutular[a].Text == simvol && qutular[b].Text == simvol && qutular[c].Text == simvol)
                {
                    qutular[a].BackColor = Color.Aqua;
                    qutular[b].BackColor = Color.Aqua;
                    qutular[c].BackColor = Color.Aqua;
                    oyunBitdi = 1;
                    MessageBox.Show(simvol + " qalib");
                    return;
                }
            }
            int doluSayi = 0;
            foreach (Button b in qutular)
            {
                if (b.Text != "")
                {
                    doluSayi++;
                }
            }

            if (doluSayi == 9)
            {
                oyunBitdi = 1;
                MessageBox.Show("Heç-heçə");
            }
        }
        private void button10_Click(object sender, EventArgs e)
        {
            OyunBasla();
        }
    }
}