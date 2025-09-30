namespace WinFormsApp1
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
            components = new System.ComponentModel.Container();
            lstvSinhVien = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            btnThem = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtHoTen = new TextBox();
            txtMaSV = new TextBox();
            radNam = new RadioButton();
            radNu = new RadioButton();
            chkAnh = new CheckBox();
            chkPhap = new CheckBox();
            chkHoa = new CheckBox();
            cmbDanToc = new ComboBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            xóaToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lstvSinhVien
            // 
            lstvSinhVien.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5 });
            lstvSinhVien.FullRowSelect = true;
            lstvSinhVien.GridLines = true;
            lstvSinhVien.Location = new Point(57, 269);
            lstvSinhVien.Name = "lstvSinhVien";
            lstvSinhVien.Size = new Size(670, 238);
            lstvSinhVien.TabIndex = 0;
            lstvSinhVien.UseCompatibleStateImageBehavior = false;
            lstvSinhVien.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Họ Tên";
            columnHeader1.Width = 230;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Mã SV";
            columnHeader2.Width = 120;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Giới Tính";
            columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Ngôn Ngữ";
            columnHeader4.Width = 100;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Dân Tộc";
            columnHeader5.Width = 100;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(142, 511);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(109, 37);
            btnThem.TabIndex = 1;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(326, 511);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(109, 37);
            btnXoa.TabIndex = 1;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(511, 511);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(109, 37);
            btnSua.TabIndex = 1;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(142, 20);
            label1.Name = "label1";
            label1.Size = new Size(56, 20);
            label1.TabIndex = 2;
            label1.Text = "Họ Tên";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(142, 62);
            label2.Name = "label2";
            label2.Size = new Size(51, 20);
            label2.TabIndex = 2;
            label2.Text = "Mã SV";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(142, 113);
            label3.Name = "label3";
            label3.Size = new Size(68, 20);
            label3.TabIndex = 2;
            label3.Text = "Giới Tính";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(142, 158);
            label4.Name = "label4";
            label4.Size = new Size(83, 20);
            label4.TabIndex = 2;
            label4.Text = "Ngoại Ngữ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(142, 216);
            label5.Name = "label5";
            label5.Size = new Size(64, 20);
            label5.TabIndex = 2;
            label5.Text = "Dân Tộc";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(288, 17);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(360, 27);
            txtHoTen.TabIndex = 3;
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(288, 58);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(360, 27);
            txtMaSV.TabIndex = 3;
            // 
            // radNam
            // 
            radNam.AutoSize = true;
            radNam.Location = new Point(345, 116);
            radNam.Name = "radNam";
            radNam.Size = new Size(62, 24);
            radNam.TabIndex = 4;
            radNam.TabStop = true;
            radNam.Text = "Nam";
            radNam.UseVisualStyleBackColor = true;
            // 
            // radNu
            // 
            radNu.AutoSize = true;
            radNu.Location = new Point(511, 116);
            radNu.Name = "radNu";
            radNu.Size = new Size(50, 24);
            radNu.TabIndex = 4;
            radNu.TabStop = true;
            radNu.Text = "Nữ";
            radNu.UseVisualStyleBackColor = true;
            // 
            // chkAnh
            // 
            chkAnh.AutoSize = true;
            chkAnh.Location = new Point(291, 164);
            chkAnh.Name = "chkAnh";
            chkAnh.Size = new Size(57, 24);
            chkAnh.TabIndex = 5;
            chkAnh.Text = "Anh";
            chkAnh.UseVisualStyleBackColor = true;
            // 
            // chkPhap
            // 
            chkPhap.AutoSize = true;
            chkPhap.Location = new Point(430, 164);
            chkPhap.Name = "chkPhap";
            chkPhap.Size = new Size(64, 24);
            chkPhap.TabIndex = 5;
            chkPhap.Text = "Pháp";
            chkPhap.UseVisualStyleBackColor = true;
            // 
            // chkHoa
            // 
            chkHoa.AutoSize = true;
            chkHoa.Location = new Point(574, 164);
            chkHoa.Name = "chkHoa";
            chkHoa.Size = new Size(59, 24);
            chkHoa.TabIndex = 5;
            chkHoa.Text = "Hoa";
            chkHoa.UseVisualStyleBackColor = true;
            // 
            // cmbDanToc
            // 
            cmbDanToc.FormattingEnabled = true;
            cmbDanToc.Location = new Point(288, 222);
            cmbDanToc.Name = "cmbDanToc";
            cmbDanToc.Size = new Size(360, 28);
            cmbDanToc.TabIndex = 6;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { xóaToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(105, 28);
            // 
            // xóaToolStripMenuItem
            // 
            xóaToolStripMenuItem.Name = "xóaToolStripMenuItem";
            xóaToolStripMenuItem.Size = new Size(104, 24);
            xóaToolStripMenuItem.Text = "Xóa";
            xóaToolStripMenuItem.Click += xóaToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(765, 573);
            Controls.Add(cmbDanToc);
            Controls.Add(chkHoa);
            Controls.Add(chkPhap);
            Controls.Add(chkAnh);
            Controls.Add(radNu);
            Controls.Add(radNam);
            Controls.Add(txtMaSV);
            Controls.Add(txtHoTen);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnThem);
            Controls.Add(lstvSinhVien);
            Name = "Form1";
            Text = "Danh sách sinh viên";
            Load += Form1_Load;
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView lstvSinhVien;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private Button btnThem;
        private Button btnXoa;
        private Button btnSua;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtHoTen;
        private TextBox txtMaSV;
        private RadioButton radNam;
        private RadioButton radNu;
        private CheckBox chkAnh;
        private CheckBox chkPhap;
        private CheckBox chkHoa;
        private ComboBox cmbDanToc;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem xóaToolStripMenuItem;
    }
}
