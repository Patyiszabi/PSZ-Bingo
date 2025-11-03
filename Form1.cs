using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PSZ_Bingo
{
    public partial class Form1 : Form
    {
        private List<int[,]> szelvenyek = new List<int[,]>();
        private List<int> huzottSzamok = new List<int>();
        private Random rnd = new Random();
        private int aktSzelveny = 0;
        private int huzasok = 0;
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            lblSzelveny.Text = "Nincs szelvény.";
            lblSzam.Text = "Húzott szám: -";
        }

        private void btnVasarlas_Click(object sender, EventArgs e)
        {
            int db = (int)numSzelveny.Value;
            szelvenyek.Clear();
            huzottSzamok.Clear();
            aktSzelveny = 0;
            panelTabla.Controls.Clear();

            for (int i = 0; i < db; i++)
            {
                int[,] tabla = new int[5, 5];
                HashSet<int> szamok = new HashSet<int>();
                while (szamok.Count < 25)
                    szamok.Add(rnd.Next(1, 76));

                int index = 0;
                foreach (var s in szamok)
                {
                    tabla[index / 5, index % 5] = s;
                    index++;
                }
                szelvenyek.Add(tabla);
            }

            lblSzelveny.Text = $"Szelvény: 1 / {szelvenyek.Count}";
            MegjelenitTabla(szelvenyek[0]);
        }

        private void MegjelenitTabla(int[,] tabla)
        {
            panelTabla.Controls.Clear();
            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Fill;
            table.RowCount = 5;
            table.ColumnCount = 5;

            for (int i = 0; i < 5; i++)
            {
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
                table.RowStyles.Add(new RowStyle(SizeType.Percent, 20f));
            }

            for (int r = 0; r < 5; r++)
            {
                for (int c = 0; c < 5; c++)
                {
                    Button btn = new Button();
                    int szam = tabla[r, c];
                    btn.Text = szam.ToString();
                    btn.Dock = DockStyle.Fill;
                    btn.BackColor = huzottSzamok.Contains(szam) ? Color.LightGreen : Color.White;
                    table.Controls.Add(btn, c, r);
                }
            }

            panelTabla.Controls.Add(table);
        }

        private void btnKovetkezo_Click(object sender, EventArgs e)
        {
            if (szelvenyek.Count == 0) return;
            aktSzelveny = (aktSzelveny + 1) % szelvenyek.Count;
            lblSzelveny.Text = $"Szelvény: {aktSzelveny + 1} / {szelvenyek.Count}";
            MegjelenitTabla(szelvenyek[aktSzelveny]);
        }

        private void btnJatek_Click(object sender, EventArgs e)
        {
            if (szelvenyek.Count == 0)
            {
                MessageBox.Show("Előbb vásárolj szelvényeket!");
                return;
            }

            if (huzottSzamok.Count >= 75)
            {
                MessageBox.Show("Minden számot kihúztunk!");
                return;
            }

            int szam;
            do
            {
                szam = rnd.Next(1, 76);
            } while (huzottSzamok.Contains(szam));

            huzottSzamok.Add(szam);
            huzasok++;
            lblSzam.Text = $"Húzott szám: {szam}";
            MegjelenitTabla(szelvenyek[aktSzelveny]);

            if (huzasok >= 4)
            {
                foreach (var (tabla, index) in szelvenyek.Select((t, i) => (t, i)))
                {
                    if (VanBingo(tabla))
                    {
                        MessageBox.Show($"BINGO! A nyertes szelvény: #{index + 1}");
                        aktSzelveny = index;
                        MegjelenitTabla(tabla);
                        return;
                    }
                }
            }
        }

        private bool VanBingo(int[,] tabla)
        {
            for (int r = 0; r < 5; r++)
                if (Enumerable.Range(0, 5).All(c => huzottSzamok.Contains(tabla[r, c])))
                    return true;

            for (int c = 0; c < 5; c++)
                if (Enumerable.Range(0, 5).All(r => huzottSzamok.Contains(tabla[r, c])))
                    return true;

            if (Enumerable.Range(0, 5).All(i => huzottSzamok.Contains(tabla[i, i])))
                return true;
            if (Enumerable.Range(0, 5).All(i => huzottSzamok.Contains(tabla[i, 4 - i])))
                return true;

            return false;
        }
    }
}
