namespace Bai01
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
            label1 = new Label();
            txtSo1 = new TextBox();
            label2 = new Label();
            txtSo2 = new TextBox();
            btnCong = new Button();
            btnTru = new Button();
            btnNhan = new Button();
            btnChia = new Button();
            btnXoaLichSu = new Button();
            label5 = new Label();
            lstLichSu = new ListBox();
            label3 = new Label();
            lblKetQua = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(52, 37);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 0;
            label1.Text = "Số thứ 1:";
            // 
            // txtSo1
            // 
            txtSo1.Location = new Point(111, 34);
            txtSo1.Name = "txtSo1";
            txtSo1.Size = new Size(251, 23);
            txtSo1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(52, 78);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 0;
            label2.Text = "Số thứ 2:";
            // 
            // txtSo2
            // 
            txtSo2.Location = new Point(111, 75);
            txtSo2.Name = "txtSo2";
            txtSo2.Size = new Size(251, 23);
            txtSo2.TabIndex = 1;
            // 
            // btnCong
            // 
            btnCong.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnCong.ForeColor = Color.FromArgb(64, 0, 64);
            btnCong.Location = new Point(54, 127);
            btnCong.Name = "btnCong";
            btnCong.Size = new Size(65, 48);
            btnCong.TabIndex = 2;
            btnCong.Text = "+";
            btnCong.UseVisualStyleBackColor = true;
            btnCong.Click += btnCong_Click;
            // 
            // btnTru
            // 
            btnTru.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnTru.ForeColor = Color.FromArgb(64, 0, 64);
            btnTru.Location = new Point(135, 127);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(65, 48);
            btnTru.TabIndex = 2;
            btnTru.Text = "-";
            btnTru.UseVisualStyleBackColor = true;
            btnTru.Click += btnTru_Click;
            // 
            // btnNhan
            // 
            btnNhan.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnNhan.ForeColor = Color.FromArgb(64, 0, 64);
            btnNhan.Location = new Point(216, 127);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(65, 48);
            btnNhan.TabIndex = 2;
            btnNhan.Text = "x";
            btnNhan.UseVisualStyleBackColor = true;
            btnNhan.Click += btnNhan_Click;
            // 
            // btnChia
            // 
            btnChia.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold);
            btnChia.ForeColor = Color.FromArgb(64, 0, 64);
            btnChia.Location = new Point(297, 127);
            btnChia.Name = "btnChia";
            btnChia.Size = new Size(65, 48);
            btnChia.TabIndex = 2;
            btnChia.Text = "/";
            btnChia.UseVisualStyleBackColor = true;
            btnChia.Click += btnChia_Click;
            // 
            // btnXoaLichSu
            // 
            btnXoaLichSu.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXoaLichSu.ForeColor = Color.Red;
            btnXoaLichSu.Location = new Point(237, 193);
            btnXoaLichSu.Name = "btnXoaLichSu";
            btnXoaLichSu.Size = new Size(125, 45);
            btnXoaLichSu.TabIndex = 3;
            btnXoaLichSu.Text = "Xóa lịch sử";
            btnXoaLichSu.UseVisualStyleBackColor = true;
            btnXoaLichSu.Click += btnXoaLichSu_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(41, 255);
            label5.Name = "label5";
            label5.Size = new Size(98, 15);
            label5.TabIndex = 5;
            label5.Text = "Lịch sử tính toán:";
            // 
            // lstLichSu
            // 
            lstLichSu.FormattingEnabled = true;
            lstLichSu.Location = new Point(41, 283);
            lstLichSu.Name = "lstLichSu";
            lstLichSu.Size = new Size(321, 139);
            lstLichSu.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Blue;
            label3.Location = new Point(54, 211);
            label3.Name = "label3";
            label3.Size = new Size(59, 17);
            label3.TabIndex = 4;
            label3.Text = "Kết quả:";
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Location = new Point(119, 213);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(16, 15);
            lblKetQua.TabIndex = 5;
            lblKetQua.Text = "...";
            lblKetQua.Click += lblKetQua_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(393, 450);
            Controls.Add(lstLichSu);
            Controls.Add(label5);
            Controls.Add(lblKetQua);
            Controls.Add(label3);
            Controls.Add(btnXoaLichSu);
            Controls.Add(btnChia);
            Controls.Add(btnNhan);
            Controls.Add(btnTru);
            Controls.Add(btnCong);
            Controls.Add(txtSo2);
            Controls.Add(label2);
            Controls.Add(txtSo1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSo1;
        private Label label2;
        private TextBox txtSo2;
        private Button btnCong;
        private Button btnTru;
        private Button btnNhan;
        private Button btnChia;
        private Button btnXoaLichSu;
        private Label label5;
        private ListBox lstLichSu;
        private Label label3;
        private Label lblKetQua;
    }
}
