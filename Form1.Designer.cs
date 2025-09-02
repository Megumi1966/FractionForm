namespace FractionForm
{
    partial class FractionForm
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
            lbltuA = new Label();
            btnpsA = new Button();
            btnnghichdao = new Button();
            txtTuA = new TextBox();
            groupBox1 = new GroupBox();
            lblmauA = new Label();
            txtMauA = new TextBox();
            lblpsA = new Label();
            btnchia = new Button();
            btnnhan = new Button();
            btntru = new Button();
            btncong = new Button();
            groupBox2 = new GroupBox();
            lblmauB = new Label();
            txtMauB = new TextBox();
            btnpsB = new Button();
            lblpsB = new Label();
            lbltuB = new Label();
            txtTuB = new TextBox();
            groupBox3 = new GroupBox();
            lblpsC = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // lbltuA
            // 
            lbltuA.AutoSize = true;
            lbltuA.Location = new Point(24, 40);
            lbltuA.Name = "lbltuA";
            lbltuA.Size = new Size(26, 20);
            lbltuA.TabIndex = 0;
            lbltuA.Text = "Tử";
            // 
            // btnpsA
            // 
            btnpsA.Location = new Point(155, 76);
            btnpsA.Name = "btnpsA";
            btnpsA.Size = new Size(71, 29);
            btnpsA.TabIndex = 1;
            btnpsA.Text = "Xuất";
            btnpsA.UseVisualStyleBackColor = true;
            btnpsA.Click += btnpsA_Click;
            // 
            // btnnghichdao
            // 
            btnnghichdao.Location = new Point(615, 238);
            btnnghichdao.Name = "btnnghichdao";
            btnnghichdao.Size = new Size(95, 29);
            btnnghichdao.TabIndex = 2;
            btnnghichdao.Text = "Nghịch đảo";
            btnnghichdao.UseVisualStyleBackColor = true;
            btnnghichdao.Click += btnnghichdao_Click;
            // 
            // txtTuA
            // 
            txtTuA.Location = new Point(80, 37);
            txtTuA.Name = "txtTuA";
            txtTuA.Size = new Size(54, 27);
            txtTuA.TabIndex = 3;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblmauA);
            groupBox1.Controls.Add(txtMauA);
            groupBox1.Controls.Add(btnpsA);
            groupBox1.Controls.Add(lblpsA);
            groupBox1.Controls.Add(lbltuA);
            groupBox1.Controls.Add(txtTuA);
            groupBox1.Location = new Point(55, 57);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(250, 125);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Phân số A";
            // 
            // lblmauA
            // 
            lblmauA.AutoSize = true;
            lblmauA.Location = new Point(24, 80);
            lblmauA.Name = "lblmauA";
            lblmauA.Size = new Size(38, 20);
            lblmauA.TabIndex = 0;
            lblmauA.Text = "Mẫu";
            // 
            // txtMauA
            // 
            txtMauA.Location = new Point(80, 77);
            txtMauA.Name = "txtMauA";
            txtMauA.Size = new Size(54, 27);
            txtMauA.TabIndex = 3;
            // 
            // lblpsA
            // 
            lblpsA.AutoSize = true;
            lblpsA.Location = new Point(166, 40);
            lblpsA.Name = "lblpsA";
            lblpsA.Size = new Size(15, 20);
            lblpsA.TabIndex = 0;
            lblpsA.Text = "/";
            // 
            // btnchia
            // 
            btnchia.Location = new Point(490, 238);
            btnchia.Name = "btnchia";
            btnchia.Size = new Size(95, 29);
            btnchia.TabIndex = 2;
            btnchia.Text = "Chia";
            btnchia.UseVisualStyleBackColor = true;
            btnchia.Click += btnchia_Click;
            // 
            // btnnhan
            // 
            btnnhan.Location = new Point(365, 238);
            btnnhan.Name = "btnnhan";
            btnnhan.Size = new Size(95, 29);
            btnnhan.TabIndex = 2;
            btnnhan.Text = "Nhân";
            btnnhan.UseVisualStyleBackColor = true;
            btnnhan.Click += btnnhan_Click;
            // 
            // btntru
            // 
            btntru.Location = new Point(240, 238);
            btntru.Name = "btntru";
            btntru.Size = new Size(95, 29);
            btntru.TabIndex = 2;
            btntru.Text = "Trừ";
            btntru.UseVisualStyleBackColor = true;
            btntru.Click += btntru_Click;
            // 
            // btncong
            // 
            btncong.Location = new Point(115, 238);
            btncong.Name = "btncong";
            btncong.Size = new Size(95, 29);
            btncong.TabIndex = 2;
            btncong.Text = "Cộng";
            btncong.UseVisualStyleBackColor = true;
            btncong.Click += btncong_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblmauB);
            groupBox2.Controls.Add(txtMauB);
            groupBox2.Controls.Add(btnpsB);
            groupBox2.Controls.Add(lblpsB);
            groupBox2.Controls.Add(lbltuB);
            groupBox2.Controls.Add(txtTuB);
            groupBox2.Location = new Point(341, 57);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(250, 125);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Phân số B";
            // 
            // lblmauB
            // 
            lblmauB.AutoSize = true;
            lblmauB.Location = new Point(24, 80);
            lblmauB.Name = "lblmauB";
            lblmauB.Size = new Size(38, 20);
            lblmauB.TabIndex = 0;
            lblmauB.Text = "Mẫu";
            // 
            // txtMauB
            // 
            txtMauB.Location = new Point(80, 77);
            txtMauB.Name = "txtMauB";
            txtMauB.Size = new Size(54, 27);
            txtMauB.TabIndex = 3;
            // 
            // btnpsB
            // 
            btnpsB.Location = new Point(155, 76);
            btnpsB.Name = "btnpsB";
            btnpsB.Size = new Size(71, 29);
            btnpsB.TabIndex = 1;
            btnpsB.Text = "Xuất";
            btnpsB.UseVisualStyleBackColor = true;
            btnpsB.Click += btnpsB_Click;
            // 
            // lblpsB
            // 
            lblpsB.AutoSize = true;
            lblpsB.Location = new Point(166, 40);
            lblpsB.Name = "lblpsB";
            lblpsB.Size = new Size(15, 20);
            lblpsB.TabIndex = 0;
            lblpsB.Text = "/";
            // 
            // lbltuB
            // 
            lbltuB.AutoSize = true;
            lbltuB.Location = new Point(24, 40);
            lbltuB.Name = "lbltuB";
            lbltuB.Size = new Size(26, 20);
            lbltuB.TabIndex = 0;
            lbltuB.Text = "Tử";
            // 
            // txtTuB
            // 
            txtTuB.Location = new Point(80, 37);
            txtTuB.Name = "txtTuB";
            txtTuB.Size = new Size(54, 27);
            txtTuB.TabIndex = 3;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblpsC);
            groupBox3.Location = new Point(634, 57);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(143, 125);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Phân số C";
            // 
            // lblpsC
            // 
            lblpsC.AutoSize = true;
            lblpsC.Font = new Font("Segoe UI", 10F);
            lblpsC.Location = new Point(64, 56);
            lblpsC.Name = "lblpsC";
            lblpsC.Size = new Size(17, 23);
            lblpsC.TabIndex = 0;
            lblpsC.Text = "/";
            // 
            // FractionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(837, 303);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(btncong);
            Controls.Add(btntru);
            Controls.Add(btnnhan);
            Controls.Add(btnchia);
            Controls.Add(btnnghichdao);
            Name = "FractionForm";
            Text = "FractionForm";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lbltuA;
        private Button btnpsA;
        private Button btnnghichdao;
        private TextBox txtTuA;
        private GroupBox groupBox1;
        private Label lblmauA;
        private TextBox txtMauA;
        private Label lblpsA;
        private Button btnchia;
        private Button btnnhan;
        private Button btntru;
        private Button btncong;
        private GroupBox groupBox2;
        private Label lblmauB;
        private TextBox txtMauB;
        private Button btnpsB;
        private Label lblpsB;
        private Label lbltuB;
        private TextBox txtTuB;
        private GroupBox groupBox3;
        private Label lblpsC;
    }
}
