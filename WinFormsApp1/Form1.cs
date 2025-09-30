namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private List<SinhVien> danhSachSinhVien = new List<SinhVien>();
        public int ktraTrung(string maSV)
        {
            foreach (var item in danhSachSinhVien)
            {
                if (item.MaSV == maSV)
                    return 1;
            }
            return 0;
        }
        public Form1()
        {
            InitializeComponent();
        }
        public string[] dantoc = { "Kinh", "Tày", "Thái", "Hoa", "Mường", "Khơ Me", "Nùng", "H'Mông", "Dao", "Gia Rai" };
        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (var item in dantoc)
            {
                cmbDanToc.Items.Add(item);
            }
            cmbDanToc.SelectedIndex = 0;
            lstvSinhVien.ContextMenuStrip = contextMenuStrip1;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (ktraTrung(txtMaSV.Text) == 1)
            {
                MessageBox.Show("Mã số SV đã tồn tại");
                return;
            }
            else
            {
                string maSV = txtMaSV.Text;
            }
            if (string.IsNullOrWhiteSpace(txtHoTen.Text) || string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ!");
                return;
            }
            string hoTen = txtHoTen.Text;
            string gioiTinh = "";
            if (radNam.Checked)
                gioiTinh = "Nam";
            else if (radNu.Checked)
                gioiTinh = "Nữ";

            string ngoaiNgu = "";
            if (chkAnh.Checked) ngoaiNgu += "Anh, ";
            if (chkPhap.Checked) ngoaiNgu += "Pháp, ";
            if (chkHoa.Checked) ngoaiNgu += "Hoa, ";
            if (ngoaiNgu.Length > 0)
                ngoaiNgu = ngoaiNgu.Substring(0, ngoaiNgu.Length - 2);
            string danToc = cmbDanToc.SelectedItem?.ToString() ?? "";
            SinhVien sv = new SinhVien(txtMaSV.Text, hoTen, gioiTinh, ngoaiNgu, danToc);
            danhSachSinhVien.Add(sv);
            UpdateStudentList();

            txtMaSV.Clear();
            txtHoTen.Clear();
            radNam.Checked = true;
            chkAnh.Checked = chkPhap.Checked = chkHoa.Checked = false;
            cmbDanToc.SelectedIndex = 0;
        }
        public void UpdateStudentList()
        {
            lstvSinhVien.Items.Clear();
            foreach (SinhVien sv in danhSachSinhVien)
            {
                var item = new ListViewItem(sv.HoTen);
                item.SubItems.Add(sv.MaSV);
                item.SubItems.Add(sv.GioiTinh);
                item.SubItems.Add(sv.NgoaiNgu);
                item.SubItems.Add(sv.DanToc);
                lstvSinhVien.Items.Add(item);
            }

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            lstvSinhVien.Items.Clear();
        }

        private void xóaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in lstvSinhVien.SelectedItems)
            {
                lstvSinhVien.Items.Remove(item);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaSV.Text != "")
            {
                MessageBox.Show("Không thể sửa mã sinh viên!");
            }
            else
            {
                if (lstvSinhVien.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn sinh viên cần sửa!");
                    return;
                }

                // Get the selected item
                var selectedItem = lstvSinhVien.SelectedItems[0];
                string currentMaSV = selectedItem.SubItems[1].Text; // Get current MaSV from ListView

                // Validate input fields
                if (string.IsNullOrWhiteSpace(txtHoTen.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }

                // Find the student in the list
                SinhVien svToUpdate = danhSachSinhVien.FirstOrDefault(sv => sv.MaSV == currentMaSV);
                if (svToUpdate == null)
                {
                    MessageBox.Show("Không tìm thấy sinh viên trong danh sách!");
                    return;
                }

                // Update the SinhVien object with new data
                svToUpdate.HoTen = txtHoTen.Text;
                if (radNam.Checked)
                    svToUpdate.GioiTinh = "Nam";
                else if (radNu.Checked)
                    svToUpdate.GioiTinh = "Nữ";

                // Update foreign languages
                string ngoaiNgu = "";
                if (chkAnh.Checked) ngoaiNgu += "Anh, ";
                if (chkPhap.Checked) ngoaiNgu += "Pháp, ";
                if (chkHoa.Checked) ngoaiNgu += "Hoa, ";
                if (ngoaiNgu.Length > 0)
                    ngoaiNgu = ngoaiNgu.Substring(0, ngoaiNgu.Length - 2);
                svToUpdate.NgoaiNgu = ngoaiNgu;

                // Update ethnicity
                svToUpdate.DanToc = cmbDanToc.SelectedItem?.ToString() ?? "";

                // Update the ListView to reflect changes
                UpdateStudentList();

                MessageBox.Show("Sửa thông tin sinh viên thành công!");
            }
        }
    }
}
