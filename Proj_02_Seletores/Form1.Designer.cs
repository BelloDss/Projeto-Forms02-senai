namespace _02_Seletores
{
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            lblResposta = new Label();
            btnEnviar = new Button();
            label1 = new Label();
            rdoD = new RadioButton();
            rdoC = new RadioButton();
            rdoB = new RadioButton();
            rdoA = new RadioButton();
            panel1 = new Panel();
            tabPage2 = new TabPage();
            btnAnime = new Button();
            lblAnimes = new Label();
            label3 = new Label();
            chk8 = new CheckBox();
            chk7 = new CheckBox();
            chk6 = new CheckBox();
            chk5 = new CheckBox();
            chk4 = new CheckBox();
            chk3 = new CheckBox();
            chk2 = new CheckBox();
            chk1 = new CheckBox();
            label2 = new Label();
            tabPage3 = new TabPage();
            lblPrintTime = new Label();
            btnVerificar = new Button();
            label4 = new Label();
            cmbTimes = new ComboBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(695, 543);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.ForestGreen;
            tabPage1.BackgroundImage = (Image)resources.GetObject("tabPage1.BackgroundImage");
            tabPage1.Controls.Add(lblResposta);
            tabPage1.Controls.Add(btnEnviar);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(rdoD);
            tabPage1.Controls.Add(rdoC);
            tabPage1.Controls.Add(rdoB);
            tabPage1.Controls.Add(rdoA);
            tabPage1.Controls.Add(panel1);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(687, 505);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "RadioButton";
            // 
            // lblResposta
            // 
            lblResposta.BackColor = Color.Transparent;
            lblResposta.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResposta.ForeColor = SystemColors.ButtonHighlight;
            lblResposta.Location = new Point(152, 231);
            lblResposta.Name = "lblResposta";
            lblResposta.Size = new Size(367, 48);
            lblResposta.TabIndex = 6;
            lblResposta.Text = "Respostas";
            lblResposta.TextAlign = ContentAlignment.MiddleCenter;
            lblResposta.Visible = false;
            // 
            // btnEnviar
            // 
            btnEnviar.BackColor = Color.Azure;
            btnEnviar.ForeColor = Color.LimeGreen;
            btnEnviar.Location = new Point(282, 299);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(112, 34);
            btnEnviar.TabIndex = 5;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = false;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.OliveDrab;
            label1.Font = new Font("Stencil", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.InactiveBorder;
            label1.Location = new Point(122, 15);
            label1.Name = "label1";
            label1.Size = new Size(460, 43);
            label1.TabIndex = 4;
            label1.Text = "O que é a instrução FOR";
            // 
            // rdoD
            // 
            rdoD.AutoSize = true;
            rdoD.BackColor = Color.YellowGreen;
            rdoD.ForeColor = Color.FloralWhite;
            rdoD.Location = new Point(229, 152);
            rdoD.Name = "rdoD";
            rdoD.Size = new Size(241, 29);
            rdoD.TabIndex = 3;
            rdoD.TabStop = true;
            rdoD.Text = "D) Estruturas de repetição";
            rdoD.UseVisualStyleBackColor = false;
            // 
            // rdoC
            // 
            rdoC.AutoSize = true;
            rdoC.BackColor = Color.YellowGreen;
            rdoC.ForeColor = Color.FloralWhite;
            rdoC.Location = new Point(489, 89);
            rdoC.Name = "rdoC";
            rdoC.Size = new Size(122, 29);
            rdoC.TabIndex = 2;
            rdoC.TabStop = true;
            rdoC.Text = "C) Metodo";
            rdoC.UseVisualStyleBackColor = false;
            // 
            // rdoB
            // 
            rdoB.AutoSize = true;
            rdoB.BackColor = Color.YellowGreen;
            rdoB.ForeColor = Color.FloralWhite;
            rdoB.Location = new Point(272, 89);
            rdoB.Name = "rdoB";
            rdoB.Size = new Size(134, 29);
            rdoB.TabIndex = 1;
            rdoB.TabStop = true;
            rdoB.Text = "B) Operador";
            rdoB.UseVisualStyleBackColor = false;
            // 
            // rdoA
            // 
            rdoA.AutoSize = true;
            rdoA.BackColor = Color.YellowGreen;
            rdoA.ForeColor = Color.FloralWhite;
            rdoA.Location = new Point(68, 89);
            rdoA.Name = "rdoA";
            rdoA.Size = new Size(116, 29);
            rdoA.TabIndex = 0;
            rdoA.TabStop = true;
            rdoA.Text = "A) Função";
            rdoA.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGreen;
            panel1.Location = new Point(55, 70);
            panel1.Name = "panel1";
            panel1.Size = new Size(591, 137);
            panel1.TabIndex = 7;
            // 
            // tabPage2
            // 
            tabPage2.BackgroundImage = (Image)resources.GetObject("tabPage2.BackgroundImage");
            tabPage2.Controls.Add(btnAnime);
            tabPage2.Controls.Add(lblAnimes);
            tabPage2.Controls.Add(label3);
            tabPage2.Controls.Add(chk8);
            tabPage2.Controls.Add(chk7);
            tabPage2.Controls.Add(chk6);
            tabPage2.Controls.Add(chk5);
            tabPage2.Controls.Add(chk4);
            tabPage2.Controls.Add(chk3);
            tabPage2.Controls.Add(chk2);
            tabPage2.Controls.Add(chk1);
            tabPage2.Controls.Add(label2);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(687, 505);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "CheckBox";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnAnime
            // 
            btnAnime.Location = new Point(222, 399);
            btnAnime.Name = "btnAnime";
            btnAnime.Size = new Size(212, 41);
            btnAnime.TabIndex = 11;
            btnAnime.Text = "Enviar";
            btnAnime.UseVisualStyleBackColor = true;
            btnAnime.Click += btnAnime_Click;
            // 
            // lblAnimes
            // 
            lblAnimes.Location = new Point(74, 321);
            lblAnimes.Name = "lblAnimes";
            lblAnimes.Size = new Size(508, 38);
            lblAnimes.TabIndex = 10;
            lblAnimes.Text = "Animes...";
            lblAnimes.Visible = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(74, 277);
            label3.Name = "label3";
            label3.Size = new Size(123, 25);
            label3.TabIndex = 9;
            label3.Text = "Sua resposta: ";
            // 
            // chk8
            // 
            chk8.AutoSize = true;
            chk8.Font = new Font("Segoe Print", 9F);
            chk8.Location = new Point(287, 230);
            chk8.Name = "chk8";
            chk8.Size = new Size(172, 35);
            chk8.TabIndex = 8;
            chk8.Text = "Jujutsu Kaizen";
            chk8.UseVisualStyleBackColor = true;
            // 
            // chk7
            // 
            chk7.AutoSize = true;
            chk7.Font = new Font("Segoe Print", 9F);
            chk7.Location = new Point(287, 182);
            chk7.Name = "chk7";
            chk7.Size = new Size(180, 35);
            chk7.TabIndex = 7;
            chk7.Text = "Hunter-Hunter";
            chk7.UseVisualStyleBackColor = true;
            // 
            // chk6
            // 
            chk6.AutoSize = true;
            chk6.Font = new Font("Segoe Print", 9F);
            chk6.Location = new Point(287, 137);
            chk6.Name = "chk6";
            chk6.Size = new Size(131, 35);
            chk6.TabIndex = 6;
            chk6.Text = "Yu-Gi-Oh";
            chk6.UseVisualStyleBackColor = true;
            // 
            // chk5
            // 
            chk5.AutoSize = true;
            chk5.Font = new Font("Segoe Print", 9F);
            chk5.Location = new Point(287, 91);
            chk5.Name = "chk5";
            chk5.Size = new Size(124, 35);
            chk5.TabIndex = 5;
            chk5.Text = "Pokeomn";
            chk5.UseVisualStyleBackColor = true;
            // 
            // chk4
            // 
            chk4.AutoSize = true;
            chk4.Font = new Font("Segoe Print", 9F);
            chk4.Location = new Point(74, 230);
            chk4.Name = "chk4";
            chk4.Size = new Size(144, 35);
            chk4.TabIndex = 4;
            chk4.Text = "Death Noth";
            chk4.UseVisualStyleBackColor = true;
            // 
            // chk3
            // 
            chk3.AutoSize = true;
            chk3.Font = new Font("Segoe Print", 9F);
            chk3.Location = new Point(74, 182);
            chk3.Name = "chk3";
            chk3.Size = new Size(170, 35);
            chk3.TabIndex = 3;
            chk3.Text = "Damon Slayer";
            chk3.UseVisualStyleBackColor = true;
            // 
            // chk2
            // 
            chk2.AutoSize = true;
            chk2.Font = new Font("Segoe Print", 9F);
            chk2.Location = new Point(74, 137);
            chk2.Name = "chk2";
            chk2.Size = new Size(120, 35);
            chk2.TabIndex = 2;
            chk2.Text = "OnePiece";
            chk2.UseVisualStyleBackColor = true;
            // 
            // chk1
            // 
            chk1.AutoSize = true;
            chk1.Font = new Font("Segoe Print", 9F);
            chk1.Location = new Point(74, 91);
            chk1.Name = "chk1";
            chk1.Size = new Size(104, 35);
            chk1.TabIndex = 1;
            chk1.Text = "Naruto";
            chk1.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Matura MT Script Capitals", 19F);
            label2.Location = new Point(18, 37);
            label2.Name = "label2";
            label2.Size = new Size(641, 51);
            label2.TabIndex = 0;
            label2.Text = "Qual desses animes voce ja assistiu?";
            // 
            // tabPage3
            // 
            tabPage3.BackgroundImage = (Image)resources.GetObject("tabPage3.BackgroundImage");
            tabPage3.Controls.Add(lblPrintTime);
            tabPage3.Controls.Add(btnVerificar);
            tabPage3.Controls.Add(label4);
            tabPage3.Controls.Add(cmbTimes);
            tabPage3.Location = new Point(4, 34);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(687, 505);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "ComboBox";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // lblPrintTime
            // 
            lblPrintTime.Font = new Font("Segoe UI Variable Text Semibold", 12F);
            lblPrintTime.Location = new Point(111, 265);
            lblPrintTime.Name = "lblPrintTime";
            lblPrintTime.Size = new Size(435, 38);
            lblPrintTime.TabIndex = 3;
            lblPrintTime.Text = "O Melhor Br";
            lblPrintTime.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnVerificar
            // 
            btnVerificar.Location = new Point(246, 328);
            btnVerificar.Name = "btnVerificar";
            btnVerificar.Size = new Size(154, 52);
            btnVerificar.TabIndex = 2;
            btnVerificar.Text = "Verificar";
            btnVerificar.UseVisualStyleBackColor = true;
            btnVerificar.Click += btnVerificar_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Ravie", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Chartreuse;
            label4.Location = new Point(63, 114);
            label4.Name = "label4";
            label4.Size = new Size(550, 49);
            label4.TabIndex = 1;
            label4.Text = "Selecione seu Time BR";
            // 
            // cmbTimes
            // 
            cmbTimes.FormattingEnabled = true;
            cmbTimes.Items.AddRange(new object[] { "Palmeiras", "Santos", "São Bento", "São Paulo", "Vasco", "Flamengo", "BotaFogo", "Bahia", "Paris Saint German" });
            cmbTimes.Location = new Point(199, 190);
            cmbTimes.Name = "cmbTimes";
            cmbTimes.Size = new Size(247, 33);
            cmbTimes.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(695, 543);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private RadioButton rdoA;
        private Label label1;
        private RadioButton rdoD;
        private RadioButton rdoC;
        private RadioButton rdoB;
        private Label lblResposta;
        private Button btnEnviar;
        private CheckBox chk2;
        private CheckBox chk1;
        private Label label2;
        private CheckBox chk8;
        private CheckBox chk7;
        private CheckBox chk6;
        private CheckBox chk5;
        private CheckBox chk4;
        private CheckBox chk3;
        private Label lblAnimes;
        private Label label3;
        private Button btnAnime;
        private Panel panel1;
        private TabPage tabPage3;
        private ComboBox cmbTimes;
        private Label label4;
        private Label lblPrintTime;
        private Button btnVerificar;
    }
}
