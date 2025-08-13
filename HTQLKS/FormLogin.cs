using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Linq; // Added for .Any()

namespace HTQLKS
{
    public partial class FormLogin : Form
    {
        // Bộ nhớ dữ liệu nội bộ (DataSet) và bộ truy cập bảng NGUOIDUNG
        private QLKSDataSet qlksDataSet;
        private QLKSDataSetTableAdapters.NGUOIDUNGTableAdapter nguoiDungAdapter;


        // Khởi tạo màn hình đăng nhập, thiết lập truy cập dữ liệu và gắn sự kiện tải form
        public FormLogin()
        {
            InitializeComponent();
            InitializeDataAccess();
            Load += FormLogin_Load;
        }

        // Tạo kết nối dữ liệu: khởi tạo DataSet, TableAdapter và nạp dữ liệu người dùng
        private void InitializeDataAccess()
        {
            string connectionString = Properties.Settings.Default.QLKSConnectionString;
            qlksDataSet = new QLKSDataSet();
            nguoiDungAdapter = new QLKSDataSetTableAdapters.NGUOIDUNGTableAdapter();
            
            try
            {
                nguoiDungAdapter.Fill(qlksDataSet.NGUOIDUNG);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Khi form tải xong, cấu hình giao diện đầu vào đăng nhập
        private void FormLogin_Load(object sender, EventArgs e)
        {
            InitializeLoginForm();
        }

        // Thiết lập text, dọn các ô nhập và điều chỉnh kích thước form cho trải nghiệm đăng nhập
        private void InitializeLoginForm()
        {
            lblTitle.Text = "ĐĂNG NHẬP";
            lblSubtitle.Text = "Vui lòng nhập thông tin đăng nhập";
            btnSubmit.Text = "Đăng nhập";
            
            // Clear fields
            txtUsername.Clear();
            txtPassword.Clear();
            
            // Adjust form height
            this.Height = 400;
        }



        // Khi nhấn nút đăng nhập, thực hiện kiểm tra thông tin
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            PerformLogin();
        }

        // Xác thực tài khoản: kiểm tra rỗng, tải lại dữ liệu và so khớp user/pass
        private void PerformLogin()
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Refresh data from database
                nguoiDungAdapter.Fill(qlksDataSet.NGUOIDUNG);
                
                var user = qlksDataSet.NGUOIDUNG.FirstOrDefault(u => 
                    u.TenDangNhap == username && u.MatKhau == password);

                if (user != null)
                {
                    MessageBox.Show($"Chào mừng {user.HoTen}!", "Đăng nhập thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Mở form chính sau khi xác thực thành công
                    Form1 mainForm = new Form1();
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đăng nhập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        // Thoát ứng dụng từ màn hình đăng nhập
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
} 