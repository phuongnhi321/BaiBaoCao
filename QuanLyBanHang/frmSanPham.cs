using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace QuanLyBanHang
{
    public partial class frmSanPham : Form
    {
       
        // Khai báo biến toàn cục
        SqlConnection ketNoi;
        SqlDataAdapter boDocGhi;
        DataSet dsSanPham;

        public frmSanPham()
        {
            InitializeComponent();
        }

        private void frmSanPham_Load(object sender, EventArgs e)
        {
            
            string chuoiKN = "Data Source=PHUONGNHI\\SQLEXPRESS;Initial Catalog=QuanLyBanHang;Integrated Security=True";

            // Khởi tạo kết nối
            ketNoi = new SqlConnection(chuoiKN);

            try
            {
                // Mở kết nối
                ketNoi.Open();

                // Câu lệnh SQL
                string sql = "SELECT * FROM SanPham";

                // Khởi tạo adapter và dataset
                boDocGhi = new SqlDataAdapter(sql, ketNoi);
                dsSanPham = new DataSet();

                // Đổ dữ liệu vào dataset
                boDocGhi.Fill(dsSanPham, "SanPham");

                // Gán dữ liệu vào DataGridView (giả sử bạn có dataGridView1)
                dataGridView1.DataSource = dsSanPham.Tables["SanPham"];
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
            finally
            {
                // Đóng kết nối
                ketNoi.Close();
            }
        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
