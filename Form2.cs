using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class FrmSach : Form
    {
        public FrmSach()
        {
            InitializeComponent();
        }
        private void LamMoi()
        {
            txtMaSach.Clear();
            txtTenSach.Clear();
            txtTacGia.Clear();
            txtNXB.Clear();
            txtSoLuong.Clear();
            txtTimKiem.Clear();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            int ma, sl;

            if (!int.TryParse(txtMaSach.Text, out ma) ||
                !int.TryParse(txtSoLuong.Text, out sl))
            {
                MessageBox.Show("Mã sách và số lượng phải là số!");
                return;
            }

            if (txtTenSach.Text == "" || txtTacGia.Text == "" ||
                txtNXB.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            SqlConnection conn = KetNoi.TaoKetNoi();

            string sql = "INSERT INTO Sach VALUES (@ma, @ten, @tg, @nxb, @sl)";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@ma", ma);
            cmd.Parameters.AddWithValue("@ten", txtTenSach.Text);
            cmd.Parameters.AddWithValue("@tg", txtTacGia.Text);
            cmd.Parameters.AddWithValue("@nxb", txtNXB.Text);
            cmd.Parameters.AddWithValue("@sl", sl);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            MessageBox.Show("Thêm sách thành công!");
            LoadSach();
            LamMoi();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
            LoadSach();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadSach();
        }
        private void LoadSach()
        {
            lvSach.Items.Clear();

            SqlConnection conn = KetNoi.TaoKetNoi();
            SqlCommand cmd = new SqlCommand(
                "SELECT Sach.Masach, Sach.Tensach, Tacgia.Tentacgia FROM Sach INNER JOIN Tacgia on Sach.Matacgia = Tacgia.Matacgia", conn);

            conn.Open();
            SqlDataReader sqlDataReader = cmd.ExecuteReader();
            SqlDataReader rd = sqlDataReader;

            while (rd.Read())
            {
                ListViewItem item = new ListViewItem(rd["Masach"].ToString());
                item.SubItems.Add(rd["Tensach"].ToString());
                item.SubItems.Add(rd["Tentacgia"].ToString());

                lvSach.Items.Add(item);
            }

            rd.Close();
            conn.Close();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int ma, sl;

            if (!int.TryParse(txtMaSach.Text, out ma) ||
                !int.TryParse(txtSoLuong.Text, out sl))
            {
                MessageBox.Show("Mã sách và số lượng phải là số!");
                return;
            }

            SqlConnection conn = KetNoi.TaoKetNoi();

            string sql = "UPDATE Sach SET Tensach=@ten, Tacgia=@tg, Nhaxuatban=@nxb, Soluongton=@sl WHERE Masach=@ma";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@ma", ma);
            cmd.Parameters.AddWithValue("@ten", txtTenSach.Text);
            cmd.Parameters.AddWithValue("@tg", txtTacGia.Text);
            cmd.Parameters.AddWithValue("@nxb", txtNXB.Text);
            cmd.Parameters.AddWithValue("@sl", sl);

            conn.Open();
            int kq = cmd.ExecuteNonQuery();
            conn.Close();

            if (kq > 0)
                MessageBox.Show("Sửa sách thành công!");
            else
                MessageBox.Show("Không tìm thấy sách!");

            LoadSach();
            LamMoi();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaSach.Text == "")
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa!");
                return;
            }

            DialogResult hoi = MessageBox.Show(
                "Bạn có chắc muốn xóa sách này không?",
                "Thông báo", MessageBoxButtons.YesNo);

            if (hoi == DialogResult.Yes)
            {
                SqlConnection conn = KetNoi.TaoKetNoi();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Sach WHERE Masach=@ma", conn);

                cmd.Parameters.AddWithValue("@ma", txtMaSach.Text);

                conn.Open();
                int kq = cmd.ExecuteNonQuery();
                conn.Close();

                if (kq > 0)
                    MessageBox.Show("Xóa sách thành công!");
                else
                    MessageBox.Show("Không tìm thấy sách!");

                LoadSach();
                LamMoi();
            }
        }

        private void lvSach_Click(object sender, EventArgs e)
        {
            if (lvSach.SelectedItems.Count > 0)
            {
                string ma = lvSach.SelectedItems[0].Text;

                SqlConnection conn = KetNoi.TaoKetNoi();
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Sach WHERE Masach=@ma", conn);

                cmd.Parameters.AddWithValue("@ma", ma);

                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();

                if (rd.Read())
                {
                    txtMaSach.Text = rd["Masach"].ToString();
                    txtTenSach.Text = rd["Tensach"].ToString();
                    txtTacGia.Text = lvSach.SelectedItems[0].SubItems[2].Text;
                    txtNXB.Text = rd["Nhaxuatban"].ToString();
                    txtSoLuong.Text = rd["Soluongton"].ToString();
                }

                rd.Close();
                conn.Close();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            lvSach.Items.Clear();

            SqlConnection conn = KetNoi.TaoKetNoi();

            string sql = "SELECT Sach.Masach, Sach.Tensach, Tacgia.Tentacgia FROM Sach INNER JOIN Tacgia on Sach.Matacgia = Tacgia.Matacgia WHERE Sach.Tensach LIKE @tk OR Tacgia.Tentacgia LIKE @tk";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@tk", "%" + txtTimKiem.Text + "%");

            conn.Open();
            SqlDataReader rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                ListViewItem item = new ListViewItem(rd["Masach"].ToString());
                item.SubItems.Add(rd["Tensach"].ToString());
                item.SubItems.Add(rd["Tentacgia"].ToString());

                lvSach.Items.Add(item);
            }

            rd.Close();
            conn.Close();
        }

        private void lvSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvSach.SelectedItems.Count == 0) return;
            txtTacGia.Text = lvSach.SelectedItems[0].SubItems[2].Text;
        }
    }
}
