using SimpleRPG;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Zadanie7
{
    public partial class Form1 : Form
    {
        private Gra silnikGry;

        private Panel panelStartowy;
        private Panel panelWalki;

        private RadioButton rbWojownik, rbMag, rbLucznik;
        private TextBox txtImie;
        private Button btnStart, btnZakoncz;

        private Label lblGraczStats, lblPrzeciwnikStats;
        private ListBox lbHistoria;
        private Button btnAtakuj, btnNowyPrzeciwnik, btnWroc;

        public Form1()
        {
            InitializeComponent();
            ZbudujInterfejs();
            silnikGry = new Gra();
            PrzelaczEkran(true);
        }

        private void ZbudujInterfejs()
        {
            this.Text = "Zad7_GraRPG";
            this.Size = new Size(600, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            panelStartowy = new Panel { Dock = DockStyle.Fill };

            Label lblTytul = new Label { Text = "WYBIERZ POSTAĆ", Font = new Font("Arial", 16, FontStyle.Bold), Location = new Point(200, 30), AutoSize = true };
            Label lblImie = new Label { Text = "Imię:", Location = new Point(200, 80), AutoSize = true };
            txtImie = new TextBox { Location = new Point(250, 77), Width = 100, Text = "Bohater" };

            rbWojownik = new RadioButton { Text = "Wojownik", Location = new Point(220, 120), Checked = true };
            rbMag = new RadioButton { Text = "Mag", Location = new Point(220, 150) };
            rbLucznik = new RadioButton { Text = "Łucznik", Location = new Point(220, 180) };

            btnStart = new Button { Text = "Nowa Gra", Location = new Point(200, 230), Width = 150, Height = 40 };
            btnStart.Click += BtnStart_Click;

            btnZakoncz = new Button { Text = "Zakończ", Location = new Point(200, 280), Width = 150, Height = 30 };
            btnZakoncz.Click += (s, e) => Application.Exit();

            panelStartowy.Controls.AddRange(new Control[] { lblTytul, lblImie, txtImie, rbWojownik, rbMag, rbLucznik, btnStart, btnZakoncz });
            panelWalki = new Panel { Dock = DockStyle.Fill, Visible = false };

            lblGraczStats = new Label { Location = new Point(30, 20), AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) };
            lblPrzeciwnikStats = new Label { Location = new Point(350, 20), AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold), ForeColor = Color.DarkRed };

            lbHistoria = new ListBox { Location = new Point(30, 130), Width = 520, Height = 170 };

            btnAtakuj = new Button { Text = "Atakuj!", Location = new Point(220, 320), Width = 120, Height = 50, BackColor = Color.LightCoral, Font = new Font("Arial", 10, FontStyle.Bold) };
            btnAtakuj.Click += BtnAtakuj_Click;

            btnNowyPrzeciwnik = new Button { Text = "Kolejny przeciwnik", Location = new Point(30, 320), Width = 150, Height = 50, Visible = false };
            btnNowyPrzeciwnik.Click += BtnNowyPrzeciwnik_Click;

            btnWroc = new Button { Text = "Koniec (Menu)", Location = new Point(400, 320), Width = 150, Height = 50 };
            btnWroc.Click += (s, e) => PrzelaczEkran(true);

            panelWalki.Controls.AddRange(new Control[] { lblGraczStats, lblPrzeciwnikStats, lbHistoria, btnAtakuj, btnNowyPrzeciwnik, btnWroc });

            this.Controls.Add(panelStartowy);
            this.Controls.Add(panelWalki);
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            string wybranaKlasa = "Wojownik";
            if (rbMag.Checked) wybranaKlasa = "Mag";
            else if (rbLucznik.Checked) wybranaKlasa = "Lucznik";

            silnikGry.RozpocznijGre(wybranaKlasa, txtImie.Text);
            lbHistoria.Items.Clear();
            lbHistoria.Items.Add($"Witaj {silnikGry.Gracz.Imie}! Zacznijmy walkę.");

            AktualizujStatystyki();
            PrzelaczEkran(false);
            btnAtakuj.Enabled = true;
            btnNowyPrzeciwnik.Visible = false;
        }

        private void BtnAtakuj_Click(object sender, EventArgs e)
        {
            var logi = silnikGry.WykonajTure();
            foreach (var log in logi)
            {
                lbHistoria.Items.Add(log);
            }

            lbHistoria.TopIndex = lbHistoria.Items.Count - 1;

            AktualizujStatystyki();

            if (!silnikGry.Gracz.CzyZyje)
            {
                btnAtakuj.Enabled = false;
                MessageBox.Show("Zginąłeś! Spróbuj ponownie.", "Koniec Gry", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (!silnikGry.Przeciwnik.CzyZyje)
            {
                btnAtakuj.Enabled = false;
                btnNowyPrzeciwnik.Visible = true;
            }
        }

        private void BtnNowyPrzeciwnik_Click(object sender, EventArgs e)
        {
            silnikGry.Gracz.Wylecz();
            silnikGry.GenerujPrzeciwnika();
            lbHistoria.Items.Add("--- Pojawia się nowy przeciwnik! ---");
            AktualizujStatystyki();

            btnNowyPrzeciwnik.Visible = false;
            btnAtakuj.Enabled = true;
        }

        private void AktualizujStatystyki()
        {
            var g = silnikGry.Gracz;
            var p = silnikGry.Przeciwnik;

            lblGraczStats.Text = $"GRACZ\n{g.Imie}\nKlasa: {g.GetType().Name}\nPoziom: {g.Poziom}\nHP: {g.Zdrowie} / {g.MaxZdrowie}";
            lblPrzeciwnikStats.Text = $"PRZECIWNIK\n{p.Imie}\nKlasa: {p.GetType().Name}\nPoziom: {p.Poziom}\nHP: {p.Zdrowie} / {p.MaxZdrowie}";
        }

        private void PrzelaczEkran(bool naStartowy)
        {
            panelStartowy.Visible = naStartowy;
            panelWalki.Visible = !naStartowy;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}