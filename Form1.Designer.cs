namespace Budce_sistemi;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
        menuStrip1 = new System.Windows.Forms.MenuStrip();
        faylMenu = new System.Windows.Forms.ToolStripMenuItem();
        yaddaSaxlaMenu = new System.Windows.Forms.ToolStripMenuItem();
        acMenu = new System.Windows.Forms.ToolStripMenuItem();
        cixisMenu = new System.Windows.Forms.ToolStripMenuItem();
        gorunusMenu = new System.Windows.Forms.ToolStripMenuItem();
        rengiDeyisMenu = new System.Windows.Forms.ToolStripMenuItem();
        tamEkranMenu = new System.Windows.Forms.ToolStripMenuItem();
        normalMenu = new System.Windows.Forms.ToolStripMenuItem();
        capEtMenu = new System.Windows.Forms.ToolStripMenuItem();
        groupBox1 = new System.Windows.Forms.GroupBox();
        label1 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        label4 = new System.Windows.Forms.Label();
        label5 = new System.Windows.Forms.Label();
        dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
        comboBox1 = new System.Windows.Forms.ComboBox();
        comboBox2 = new System.Windows.Forms.ComboBox();
        textBox1 = new System.Windows.Forms.TextBox();
        numericUpDown1 = new System.Windows.Forms.NumericUpDown();
        groupBox2 = new System.Windows.Forms.GroupBox();
        label6 = new System.Windows.Forms.Label();
        label7 = new System.Windows.Forms.Label();
        label8 = new System.Windows.Forms.Label();
        label9 = new System.Windows.Forms.Label();
        label11 = new System.Windows.Forms.Label();
        label12 = new System.Windows.Forms.Label();
        label13 = new System.Windows.Forms.Label();
        label14 = new System.Windows.Forms.Label();
        numericUpDown2 = new System.Windows.Forms.NumericUpDown();
        progressBar1 = new System.Windows.Forms.ProgressBar();
        richTextBox1 = new System.Windows.Forms.RichTextBox();
        dataGridView1 = new System.Windows.Forms.DataGridView();
        colTarix = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colNov = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colKateqoriya = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colTesvir = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colMebleg = new System.Windows.Forms.DataGridViewTextBoxColumn();
        button1 = new System.Windows.Forms.Button();
        button2 = new System.Windows.Forms.Button();
        button3 = new System.Windows.Forms.Button();
        button4 = new System.Windows.Forms.Button();
        button5 = new System.Windows.Forms.Button();
        button6 = new System.Windows.Forms.Button();
        label10 = new System.Windows.Forms.Label();
        errorProvider1 = new System.Windows.Forms.ErrorProvider(components);
        toolTip1 = new System.Windows.Forms.ToolTip(components);
        timer1 = new System.Windows.Forms.Timer(components);
        notifyIcon1 = new System.Windows.Forms.NotifyIcon(components);
        printDialog1 = new System.Windows.Forms.PrintDialog();
        printDocument1 = new System.Drawing.Printing.PrintDocument();
        menuStrip1.SuspendLayout();
        groupBox1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
        groupBox2.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numericUpDown2).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
        SuspendLayout();
        // 
        // menuStrip1
        // 
        menuStrip1.BackColor = System.Drawing.Color.FromArgb(25, 42, 86);
        menuStrip1.ForeColor = System.Drawing.Color.White;
        menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { faylMenu, gorunusMenu, capEtMenu });
        menuStrip1.Location = new System.Drawing.Point(0, 0);
        menuStrip1.Name = "menuStrip1";
        menuStrip1.Size = new System.Drawing.Size(1000, 24);
        menuStrip1.TabIndex = 0;
        menuStrip1.Text = "menuStrip1";
        // 
        // faylMenu
        // 
        faylMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { yaddaSaxlaMenu, acMenu, cixisMenu });
        faylMenu.ForeColor = System.Drawing.Color.White;
        faylMenu.Name = "faylMenu";
        faylMenu.Size = new System.Drawing.Size(40, 20);
        faylMenu.Text = "Fayl";
        // 
        // yaddaSaxlaMenu
        // 
        yaddaSaxlaMenu.Name = "yaddaSaxlaMenu";
        yaddaSaxlaMenu.Size = new System.Drawing.Size(134, 22);
        yaddaSaxlaMenu.Text = "Yadda saxla";
        yaddaSaxlaMenu.Click += yaddaSaxlaMenu_Click;
        // 
        // acMenu
        // 
        acMenu.Name = "acMenu";
        acMenu.Size = new System.Drawing.Size(134, 22);
        acMenu.Text = "Aç";
        acMenu.Click += acMenu_Click;
        // 
        // cixisMenu
        // 
        cixisMenu.Name = "cixisMenu";
        cixisMenu.Size = new System.Drawing.Size(134, 22);
        cixisMenu.Text = "Çıxış";
        cixisMenu.Click += cixisMenu_Click;
        // 
        // gorunusMenu
        // 
        gorunusMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { rengiDeyisMenu, tamEkranMenu, normalMenu });
        gorunusMenu.ForeColor = System.Drawing.Color.White;
        gorunusMenu.Name = "gorunusMenu";
        gorunusMenu.Size = new System.Drawing.Size(64, 20);
        gorunusMenu.Text = "Görünüş";
        // 
        // rengiDeyisMenu
        // 
        rengiDeyisMenu.Name = "rengiDeyisMenu";
        rengiDeyisMenu.Size = new System.Drawing.Size(134, 22);
        rengiDeyisMenu.Text = "Rəngi dəyiş";
        rengiDeyisMenu.Click += rengiDeyisMenu_Click;
        // 
        // tamEkranMenu
        // 
        tamEkranMenu.Name = "tamEkranMenu";
        tamEkranMenu.Size = new System.Drawing.Size(134, 22);
        tamEkranMenu.Text = "Tam ekran";
        tamEkranMenu.Click += tamEkranMenu_Click;
        // 
        // normalMenu
        // 
        normalMenu.Name = "normalMenu";
        normalMenu.Size = new System.Drawing.Size(134, 22);
        normalMenu.Text = "Normal";
        normalMenu.Click += normalMenu_Click;
        // 
        // capEtMenu
        // 
        capEtMenu.ForeColor = System.Drawing.Color.White;
        capEtMenu.Name = "capEtMenu";
        capEtMenu.Size = new System.Drawing.Size(53, 20);
        capEtMenu.Text = "Çap et";
        capEtMenu.Click += capEtMenu_Click;
        // 
        // groupBox1
        // 
        groupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        groupBox1.Controls.Add(label1);
        groupBox1.Controls.Add(label2);
        groupBox1.Controls.Add(label3);
        groupBox1.Controls.Add(label4);
        groupBox1.Controls.Add(label5);
        groupBox1.Controls.Add(dateTimePicker1);
        groupBox1.Controls.Add(comboBox1);
        groupBox1.Controls.Add(comboBox2);
        groupBox1.Controls.Add(textBox1);
        groupBox1.Controls.Add(numericUpDown1);
        groupBox1.ForeColor = System.Drawing.Color.FromArgb(25, 42, 86);
        groupBox1.Location = new System.Drawing.Point(12, 32);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new System.Drawing.Size(976, 100);
        groupBox1.TabIndex = 1;
        groupBox1.TabStop = false;
        groupBox1.Text = "Əməliyyat məlumatları";
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new System.Drawing.Point(20, 33);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(34, 15);
        label1.TabIndex = 0;
        label1.Text = "Tarix:";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new System.Drawing.Point(240, 33);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(32, 15);
        label2.TabIndex = 1;
        label2.Text = "Növ:";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new System.Drawing.Point(430, 33);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(66, 15);
        label3.TabIndex = 2;
        label3.Text = "Kateqoriya:";
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Location = new System.Drawing.Point(20, 68);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(41, 15);
        label4.TabIndex = 3;
        label4.Text = "Təsvir:";
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Location = new System.Drawing.Point(455, 68);
        label5.Name = "label5";
        label5.Size = new System.Drawing.Size(50, 15);
        label5.TabIndex = 4;
        label5.Text = "Məbləğ:";
        // 
        // dateTimePicker1
        // 
        dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        dateTimePicker1.Location = new System.Drawing.Point(85, 30);
        dateTimePicker1.Name = "dateTimePicker1";
        dateTimePicker1.Size = new System.Drawing.Size(130, 23);
        dateTimePicker1.TabIndex = 5;
        dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
        // 
        // comboBox1
        // 
        comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        comboBox1.FormattingEnabled = true;
        comboBox1.Items.AddRange(new object[] { "Gəlir", "Xərc" });
        comboBox1.Location = new System.Drawing.Point(295, 30);
        comboBox1.Name = "comboBox1";
        comboBox1.Size = new System.Drawing.Size(110, 23);
        comboBox1.TabIndex = 6;
        // 
        // comboBox2
        // 
        comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        comboBox2.FormattingEnabled = true;
        comboBox2.Items.AddRange(new object[] { "Maaş", "Yemək", "Nəqliyyat", "Kommunal", "Əyləncə", "Təhsil", "Digər" });
        comboBox2.Location = new System.Drawing.Point(510, 30);
        comboBox2.Name = "comboBox2";
        comboBox2.Size = new System.Drawing.Size(130, 23);
        comboBox2.TabIndex = 7;
        // 
        // textBox1
        // 
        textBox1.Location = new System.Drawing.Point(85, 65);
        textBox1.Name = "textBox1";
        textBox1.Size = new System.Drawing.Size(350, 23);
        textBox1.TabIndex = 8;
        // 
        // numericUpDown1
        // 
        numericUpDown1.DecimalPlaces = 2;
        numericUpDown1.Increment = new decimal(new int[] { 5, 0, 0, 0 });
        numericUpDown1.Location = new System.Drawing.Point(525, 65);
        numericUpDown1.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numericUpDown1.Name = "numericUpDown1";
        numericUpDown1.Size = new System.Drawing.Size(130, 23);
        numericUpDown1.TabIndex = 9;
        toolTip1.SetToolTip(numericUpDown1, "Məbləği AZN ilə daxil edin");
        // 
        // groupBox2
        // 
        groupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        groupBox2.Controls.Add(label6);
        groupBox2.Controls.Add(label7);
        groupBox2.Controls.Add(label8);
        groupBox2.Controls.Add(label9);
        groupBox2.Controls.Add(label11);
        groupBox2.Controls.Add(label12);
        groupBox2.Controls.Add(label13);
        groupBox2.Controls.Add(label14);
        groupBox2.Controls.Add(numericUpDown2);
        groupBox2.Controls.Add(progressBar1);
        groupBox2.Controls.Add(richTextBox1);
        groupBox2.ForeColor = System.Drawing.Color.FromArgb(25, 42, 86);
        groupBox2.Location = new System.Drawing.Point(764, 142);
        groupBox2.Name = "groupBox2";
        groupBox2.Size = new System.Drawing.Size(224, 430);
        groupBox2.TabIndex = 2;
        groupBox2.TabStop = false;
        groupBox2.Text = "Statistika";
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Location = new System.Drawing.Point(15, 32);
        label6.Name = "label6";
        label6.Size = new System.Drawing.Size(76, 15);
        label6.TabIndex = 0;
        label6.Text = "Ümumi gəlir:";
        // 
        // label7
        // 
        label7.Location = new System.Drawing.Point(115, 32);
        label7.Name = "label7";
        label7.Size = new System.Drawing.Size(89, 20);
        label7.TabIndex = 1;
        label7.Text = "0.00 AZN";
        label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // label8
        // 
        label8.Location = new System.Drawing.Point(115, 58);
        label8.Name = "label8";
        label8.Size = new System.Drawing.Size(89, 20);
        label8.TabIndex = 2;
        label8.Text = "0.00 AZN";
        label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // label9
        // 
        label9.Location = new System.Drawing.Point(115, 84);
        label9.Name = "label9";
        label9.Size = new System.Drawing.Size(89, 20);
        label9.TabIndex = 3;
        label9.Text = "0.00 AZN";
        label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // label11
        // 
        label11.Location = new System.Drawing.Point(15, 192);
        label11.Name = "label11";
        label11.Size = new System.Drawing.Size(194, 20);
        label11.TabIndex = 4;
        label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // label12
        // 
        label12.AutoSize = true;
        label12.Location = new System.Drawing.Point(15, 58);
        label12.Name = "label12";
        label12.Size = new System.Drawing.Size(74, 15);
        label12.TabIndex = 5;
        label12.Text = "Ümumi xərc:";
        // 
        // label13
        // 
        label13.AutoSize = true;
        label13.Location = new System.Drawing.Point(15, 84);
        label13.Name = "label13";
        label13.Size = new System.Drawing.Size(44, 15);
        label13.TabIndex = 6;
        label13.Text = "Balans:";
        // 
        // label14
        // 
        label14.AutoSize = true;
        label14.Location = new System.Drawing.Point(15, 112);
        label14.Name = "label14";
        label14.Size = new System.Drawing.Size(91, 15);
        label14.TabIndex = 7;
        label14.Text = "Aylıq xərc limiti:";
        // 
        // numericUpDown2
        // 
        numericUpDown2.DecimalPlaces = 2;
        numericUpDown2.Increment = new decimal(new int[] { 10, 0, 0, 0 });
        numericUpDown2.Location = new System.Drawing.Point(15, 134);
        numericUpDown2.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numericUpDown2.Name = "numericUpDown2";
        numericUpDown2.Size = new System.Drawing.Size(110, 23);
        numericUpDown2.TabIndex = 8;
        toolTip1.SetToolTip(numericUpDown2, "Aylıq xərc limitini daxil edin");
        numericUpDown2.ValueChanged += numericUpDown2_ValueChanged;
        // 
        // progressBar1
        // 
        progressBar1.Location = new System.Drawing.Point(15, 166);
        progressBar1.Name = "progressBar1";
        progressBar1.Size = new System.Drawing.Size(194, 18);
        progressBar1.TabIndex = 9;
        // 
        // richTextBox1
        // 
        richTextBox1.Location = new System.Drawing.Point(15, 218);
        richTextBox1.Name = "richTextBox1";
        richTextBox1.ReadOnly = true;
        richTextBox1.Size = new System.Drawing.Size(194, 190);
        richTextBox1.TabIndex = 10;
        richTextBox1.Text = "";
        // 
        // dataGridView1
        // 
        dataGridView1.AllowUserToAddRows = false;
        dataGridView1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        dataGridView1.BackgroundColor = System.Drawing.Color.White;
        dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colTarix, colNov, colKateqoriya, colTesvir, colMebleg });
        dataGridView1.EnableHeadersVisualStyles = false;
        dataGridView1.Location = new System.Drawing.Point(12, 142);
        dataGridView1.MultiSelect = false;
        dataGridView1.Name = "dataGridView1";
        dataGridView1.ReadOnly = true;
        dataGridView1.RowHeadersWidth = 51;
        dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dataGridView1.Size = new System.Drawing.Size(740, 430);
        dataGridView1.TabIndex = 3;
        // 
        // colTarix
        // 
        colTarix.HeaderText = "Tarix";
        colTarix.Name = "colTarix";
        colTarix.ReadOnly = true;
        colTarix.Width = 90;
        // 
        // colNov
        // 
        colNov.HeaderText = "Növ";
        colNov.Name = "colNov";
        colNov.ReadOnly = true;
        colNov.Width = 70;
        // 
        // colKateqoriya
        // 
        colKateqoriya.HeaderText = "Kateqoriya";
        colKateqoriya.Name = "colKateqoriya";
        colKateqoriya.ReadOnly = true;
        colKateqoriya.Width = 120;
        // 
        // colTesvir
        // 
        colTesvir.HeaderText = "Təsvir";
        colTesvir.Name = "colTesvir";
        colTesvir.ReadOnly = true;
        colTesvir.Width = 310;
        // 
        // colMebleg
        // 
        colMebleg.HeaderText = "Məbləğ";
        colMebleg.Name = "colMebleg";
        colMebleg.ReadOnly = true;
        // 
        // button1
        // 
        button1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        button1.Location = new System.Drawing.Point(12, 584);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(110, 34);
        button1.TabIndex = 4;
        button1.Text = "Əlavə et";
        toolTip1.SetToolTip(button1, "Yeni əməliyyat əlavə et");
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // button2
        // 
        button2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        button2.Location = new System.Drawing.Point(128, 584);
        button2.Name = "button2";
        button2.Size = new System.Drawing.Size(135, 34);
        button2.TabIndex = 5;
        button2.Text = "Seçilmişi sil";
        button2.UseVisualStyleBackColor = true;
        button2.Click += button2_Click;
        // 
        // button3
        // 
        button3.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        button3.Location = new System.Drawing.Point(269, 584);
        button3.Name = "button3";
        button3.Size = new System.Drawing.Size(140, 34);
        button3.TabIndex = 6;
        button3.Text = "Xanaları sıfırla";
        button3.UseVisualStyleBackColor = true;
        button3.Click += button3_Click;
        // 
        // button4
        // 
        button4.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        button4.Location = new System.Drawing.Point(415, 584);
        button4.Name = "button4";
        button4.Size = new System.Drawing.Size(85, 34);
        button4.TabIndex = 7;
        button4.Text = "Çıxış";
        button4.UseVisualStyleBackColor = true;
        button4.Click += button4_Click;
        // 
        // button5
        // 
        button5.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        button5.Location = new System.Drawing.Point(506, 584);
        button5.Name = "button5";
        button5.Size = new System.Drawing.Size(110, 34);
        button5.TabIndex = 8;
        button5.Text = "Fayla yaz";
        button5.UseVisualStyleBackColor = true;
        button5.Click += button5_Click;
        // 
        // button6
        // 
        button6.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        button6.Location = new System.Drawing.Point(622, 584);
        button6.Name = "button6";
        button6.Size = new System.Drawing.Size(115, 34);
        button6.TabIndex = 9;
        button6.Text = "Fayldan oxu";
        button6.UseVisualStyleBackColor = true;
        button6.Click += button6_Click;
        // 
        // label10
        // 
        label10.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        label10.Location = new System.Drawing.Point(764, 584);
        label10.Name = "label10";
        label10.Size = new System.Drawing.Size(224, 22);
        label10.TabIndex = 10;
        label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // errorProvider1
        // 
        errorProvider1.ContainerControl = this;
        // 
        // timer1
        // 
        timer1.Interval = 1000;
        timer1.Tick += timer1_Tick;
        // 
        // notifyIcon1
        // 
        notifyIcon1.Icon = (System.Drawing.Icon)resources.GetObject("notifyIcon1.Icon");
        notifyIcon1.Text = "Büdcə və xərclər sistemi";
        notifyIcon1.Visible = true;
        // 
        // printDocument1
        // 
        printDocument1.PrintPage += printDocument1_PrintPage;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(240, 246, 255);
        ClientSize = new System.Drawing.Size(1000, 650);
        Controls.Add(label10);
        Controls.Add(button6);
        Controls.Add(button5);
        Controls.Add(button4);
        Controls.Add(button3);
        Controls.Add(button2);
        Controls.Add(button1);
        Controls.Add(dataGridView1);
        Controls.Add(groupBox2);
        Controls.Add(groupBox1);
        Controls.Add(menuStrip1);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        KeyPreview = true;
        MainMenuStrip = menuStrip1;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Büdcə və xərclər sistemi";
        Load += Form1_Load;
        KeyDown += Form1_KeyDown;
        menuStrip1.ResumeLayout(false);
        menuStrip1.PerformLayout();
        groupBox1.ResumeLayout(false);
        groupBox1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
        groupBox2.ResumeLayout(false);
        groupBox2.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numericUpDown2).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.MenuStrip menuStrip1;
    private System.Windows.Forms.ToolStripMenuItem faylMenu;
    private System.Windows.Forms.ToolStripMenuItem yaddaSaxlaMenu;
    private System.Windows.Forms.ToolStripMenuItem acMenu;
    private System.Windows.Forms.ToolStripMenuItem cixisMenu;
    private System.Windows.Forms.ToolStripMenuItem gorunusMenu;
    private System.Windows.Forms.ToolStripMenuItem rengiDeyisMenu;
    private System.Windows.Forms.ToolStripMenuItem tamEkranMenu;
    private System.Windows.Forms.ToolStripMenuItem normalMenu;
    private System.Windows.Forms.ToolStripMenuItem capEtMenu;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.DateTimePicker dateTimePicker1;
    private System.Windows.Forms.ComboBox comboBox1;
    private System.Windows.Forms.ComboBox comboBox2;
    private System.Windows.Forms.TextBox textBox1;
    private System.Windows.Forms.NumericUpDown numericUpDown1;
    private System.Windows.Forms.GroupBox groupBox2;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.Label label8;
    private System.Windows.Forms.Label label9;
    private System.Windows.Forms.Label label11;
    private System.Windows.Forms.Label label12;
    private System.Windows.Forms.Label label13;
    private System.Windows.Forms.Label label14;
    private System.Windows.Forms.NumericUpDown numericUpDown2;
    private System.Windows.Forms.ProgressBar progressBar1;
    private System.Windows.Forms.RichTextBox richTextBox1;
    private System.Windows.Forms.DataGridView dataGridView1;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTarix;
    private System.Windows.Forms.DataGridViewTextBoxColumn colNov;
    private System.Windows.Forms.DataGridViewTextBoxColumn colKateqoriya;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTesvir;
    private System.Windows.Forms.DataGridViewTextBoxColumn colMebleg;
    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.Button button2;
    private System.Windows.Forms.Button button3;
    private System.Windows.Forms.Button button4;
    private System.Windows.Forms.Button button5;
    private System.Windows.Forms.Button button6;
    private System.Windows.Forms.Label label10;
    private System.Windows.Forms.ErrorProvider errorProvider1;
    private System.Windows.Forms.ToolTip toolTip1;
    private System.Windows.Forms.Timer timer1;
    private System.Windows.Forms.NotifyIcon notifyIcon1;
    private System.Windows.Forms.PrintDialog printDialog1;
    private System.Drawing.Printing.PrintDocument printDocument1;
}
