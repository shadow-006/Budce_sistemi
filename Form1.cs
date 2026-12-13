using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Budce_sistemi;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    //forma açılanda ilkin vəziyyət
    private void Form1_Load(object sender, EventArgs e)
    {
        comboBox1.SelectedIndex = 0;
        comboBox2.SelectedIndex = 0;
        timer1.Start();
        label10.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
    }

    //canlı saat
    private void timer1_Tick(object sender, EventArgs e)
    {
        label10.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
    }

    //yeni əməliyyat əlavə et
    private void button1_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(textBox1.Text))
        {
            errorProvider1.SetError(textBox1, "Təsvir daxil edin");
            return;
        }
        if (numericUpDown1.Value <= 0)
        {
            errorProvider1.SetError(numericUpDown1, "Məbləğ 0-dan böyük olmalıdır");
            return;
        }
        if (comboBox1.Text == "Gəlir")
        {
            if (comboBox2.Text != "Maaş" && comboBox2.Text != "Digər")
            {
                MessageBox.Show("Gəlir üçün kateqoriya yalnız Maaş və ya Digər ola bilər", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }
        errorProvider1.Clear();
        dataGridView1.Rows.Add(dateTimePicker1.Value.ToString("dd.MM.yyyy"), comboBox1.Text, comboBox2.Text, textBox1.Text, numericUpDown1.Value.ToString("F2"));
        textBox1.Clear();
        numericUpDown1.Value = 0;
        Statistika();
    }

    //seçilmiş sətri sil
    private void button2_Click(object sender, EventArgs e)
    {
        if (dataGridView1.SelectedRows.Count == 0)
        {
            MessageBox.Show("Silinəcək sətri seçin", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        DialogResult d = MessageBox.Show("Sətir silinsinmi?", "Sual", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (d == DialogResult.Yes)
        {
            dataGridView1.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
            Statistika();
        }
    }

    //statistika üçün sahələr
    string[] kat = { "Yemək", "Nəqliyyat", "Kommunal", "Əyləncə", "Təhsil", "Digər" };
    decimal[] cem = new decimal[6];
    bool xeber = false;

    //ümumi statistika
    private void Statistika()
    {
        decimal gelir = 0;
        decimal xerc = 0;
        //cem massivini sıfırla
        for (int i = 0; i < cem.Length; i++)
        {
            cem[i] = 0;
        }
        foreach (DataGridViewRow r in dataGridView1.Rows)
        {
            decimal m;
            if (decimal.TryParse(r.Cells[4].Value.ToString(), out m))
            {
                if (r.Cells[1].Value.ToString() == "Gəlir")
                {
                    gelir = gelir + m;
                }
                else if (r.Cells[1].Value.ToString() == "Xərc")
                {
                    xerc = xerc + m;
                    //kateqoriyanı tap və cəminə əlavə et
                    for (int i = 0; i < kat.Length; i++)
                    {
                        if (r.Cells[2].Value.ToString() == kat[i])
                        {
                            cem[i] = cem[i] + m;
                            break;
                        }
                    }
                }
            }
        }
        label7.Text = gelir.ToString("F2") + " AZN";
        label8.Text = xerc.ToString("F2") + " AZN";
        label9.Text = (gelir - xerc).ToString("F2") + " AZN";
        if (gelir - xerc < 0)
        {
            label9.ForeColor = Color.Red;
        }
        else
        {
            label9.ForeColor = Color.Green;
        }
        //kateqoriya statistikası
        string s = "";
        for (int i = 0; i < kat.Length; i++)
        {
            int faiz;
            if (xerc > 0)
            {
                faiz = (int)Math.Round(cem[i] / xerc * 100);
            }
            else
            {
                faiz = 0;
            }
            s = s + kat[i] + ": " + cem[i].ToString("F2") + " AZN (" + faiz + "%)\n";
        }
        //ən çox xərc çəkilən kateqoriya
        decimal max = 0;
        int maxi = -1;
        for (int i = 0; i < cem.Length; i++)
        {
            if (cem[i] > max)
            {
                max = cem[i];
                maxi = i;
            }
        }
        if (maxi >= 0)
        {
            s = s + "\nƏn çox xərc: " + kat[maxi];
        }
        richTextBox1.Text = s;
        //progress bar
        if (numericUpDown2.Value == 0)
        {
            progressBar1.Value = 0;
        }
        else
        {
            decimal faiz = xerc / numericUpDown2.Value * 100;
            if (faiz > 100)
            {
                progressBar1.Value = 100;
            }
            else
            {
                progressBar1.Value = (int)faiz;
            }
        }
        //limit xəbərdarlığı
        if (numericUpDown2.Value > 0 && xerc > numericUpDown2.Value)
        {
            label11.Text = "Limit aşıldı!";
            label11.ForeColor = Color.Red;
            if (!xeber)
            {
                MessageBox.Show("Aylıq xərc limiti aşıldı!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                xeber = true;
            }
        }
        else
        {
            label11.Text = "";
            label11.ForeColor = Color.Black;
            xeber = false;
        }
    }

    //limit dəyişəndə statistikani yenilə
    private void numericUpDown2_ValueChanged(object sender, EventArgs e)
    {
        Statistika();
    }

    //tarix dəyişəndə statistikani yenilə
    private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
    {
        Statistika();
    }

    //xanaları sıfırla
    private void button3_Click(object sender, EventArgs e)
    {
        textBox1.Clear();
        numericUpDown1.Value = 0;
        comboBox1.SelectedIndex = 0;
        comboBox2.SelectedIndex = 0;
        errorProvider1.Clear();
    }

    //proqramdan çıxış
    private void button4_Click(object sender, EventArgs e)
    {
        DialogResult d = MessageBox.Show("Çıxış edilsinmi?", "Sual", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (d == DialogResult.Yes)
        {
            Close();
        }
    }

    //fayla yaz
    private void button5_Click(object sender, EventArgs e)
    {
        SaveFileDialog sd = new SaveFileDialog();
        sd.Filter = "Text Files (*.txt)|*.txt";
        sd.FileName = "budce";
        if (sd.ShowDialog() == DialogResult.OK)
        {
            string[] s = new string[dataGridView1.Rows.Count];
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                string tesvir = dataGridView1.Rows[i].Cells[3].Value.ToString();
                tesvir = tesvir.Replace(";", ",");
                s[i] = dataGridView1.Rows[i].Cells[0].Value.ToString() + ";" +
                       dataGridView1.Rows[i].Cells[1].Value.ToString() + ";" +
                       dataGridView1.Rows[i].Cells[2].Value.ToString() + ";" +
                       tesvir + ";" +
                       dataGridView1.Rows[i].Cells[4].Value.ToString();
            }
            File.WriteAllLines(sd.FileName, s);
            notifyIcon1.BalloonTipTitle = "Fayl məlumatı";
            notifyIcon1.BalloonTipText = "Fayl yadda saxlandı";
            notifyIcon1.ShowBalloonTip(8000);
        }
    }

    //fayldan oxu
    private void button6_Click(object sender, EventArgs e)
    {
        OpenFileDialog open = new OpenFileDialog();
        open.Filter = "Text Files (*.txt)|*.txt";
        if (open.ShowDialog() == DialogResult.OK)
        {
            string[] s = File.ReadAllLines(open.FileName);
            dataGridView1.Rows.Clear();
            for (int i = 0; i < s.Length; i++)
            {
                string[] h = s[i].Split(';');
                if (h.Length == 5)
                {
                    dataGridView1.Rows.Add(h[0], h[1], h[2], h[3], h[4]);
                }
            }
            Statistika();
        }
    }

    //menyu: yadda saxla
    private void yaddaSaxlaMenu_Click(object sender, EventArgs e)
    {
        button5_Click(sender, e);
    }

    //menyu: aç
    private void acMenu_Click(object sender, EventArgs e)
    {
        button6_Click(sender, e);
    }

    //menyu: çıxış
    private void cixisMenu_Click(object sender, EventArgs e)
    {
        button4_Click(sender, e);
    }

    //menyu: rəngi dəyiş
    private void rengiDeyisMenu_Click(object sender, EventArgs e)
    {
        ColorDialog cd = new ColorDialog();
        cd.FullOpen = true;
        if (cd.ShowDialog() == DialogResult.OK)
        {
            menuStrip1.BackColor = cd.Color;
        }
    }

    //menyu: tam ekran
    private void tamEkranMenu_Click(object sender, EventArgs e)
    {
        this.WindowState = FormWindowState.Maximized;
    }

    //menyu: normal görünüş
    private void normalMenu_Click(object sender, EventArgs e)
    {
        this.WindowState = FormWindowState.Normal;
    }

    //menyu: çap et
    private void capEtMenu_Click(object sender, EventArgs e)
    {
        printDialog1.Document = printDocument1;
        if (printDialog1.ShowDialog() == DialogResult.OK)
        {
            printDocument1.Print();
        }
    }

    //çap səhifəsi
    private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
    {
        Font f = new Font("Arial", 14);
        int y = 100;
        e.Graphics.DrawString("Ümumi gəlir: " + label7.Text, f, Brushes.Black, 100, y);
        y = y + 40;
        e.Graphics.DrawString("Ümumi xərc: " + label8.Text, f, Brushes.Black, 100, y);
        y = y + 40;
        e.Graphics.DrawString("Balans: " + label9.Text, f, Brushes.Black, 100, y);
        y = y + 60;
        e.Graphics.DrawString(richTextBox1.Text, f, Brushes.Black, 100, y);
    }

    //klaviatura qısa yolları
    private void Form1_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            button1_Click(sender, e);
            e.SuppressKeyPress = true;
        }
        if (e.KeyCode == Keys.Delete)
        {
            button2_Click(sender, e);
        }
    }

    
}
