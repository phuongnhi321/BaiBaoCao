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

namespace QuanLyBanHang
{
    public partial class frmDonHang : Form
    {
        public frmDonHang()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        SqlConnection ketNoi;
        SqlDataAdapter boDocGhi;
        DataSet dsDonHang;

       

        private void frmDonHang_Load(object sender, EventArgs e)
        {
            string chuoiKN = "Data Source=PHUONGNHI\\SQLEXPRESS;Initial Catalog=QuanLyBanHang;Integrated Security=True";

            // Khởi tạo kết nối
            ketNoi = new SqlConnection(chuoiKN);

            try
            {
                // Mở kết nối
                ketNoi.Open();

                // Câu lệnh SQL để lấy dữ liệu từ bảng DonHang
                string sql = "SELECT * FROM DonHang";

                // Khởi tạo adapter và dataset
                boDocGhi = new SqlDataAdapter(sql, ketNoi);
                dsDonHang = new DataSet();

                // Đổ dữ liệu vào dataset
                boDocGhi.Fill(dsDonHang, "DonHang");

                // Gán dữ liệu vào DataGridView (giả sử bạn có dataGridViewDonHang)
                dataGridView1.DataSource = dsDonHang.Tables["DonHang"];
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
    }
    }
    
