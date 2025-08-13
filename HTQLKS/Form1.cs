using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HTQLKS
{
    public partial class Form1 : Form
    {
        // Tập hợp các nút trong thanh điều hướng để quản lý trạng thái kích hoạt
        private List<Button> menuButtons;
        // Màu của nút đang được chọn (active)
        private Color activeColor = Color.FromArgb(0, 122, 204);
        // Màu của các nút không được chọn (inactive)
        private Color inactiveColor = Color.FromArgb(26, 32, 44);

        // Khởi tạo Form chính và gán xử lý sự kiện cho các nút điều hướng
        public Form1()
        {
            InitializeComponent();
            InitializeMenuButtons();
            btnLapHoaDon.Click += btnLapHoaDon_Click;
            btnQLKhachHang.Click += btnQLKhachHang_Click;
        }

        // Gom các nút menu để tiện đổi trạng thái giao diện
        private void InitializeMenuButtons()
        {
            menuButtons = new List<Button> { btnQLPhong, btnQLCheckIn, btnQLCheckOut, btnQLKhachHang, btnLapHoaDon };
        }

        // Đánh dấu nút được chọn và trả các nút khác về màu mặc định
        public void SetActiveButton(Button activeButton)
        {
            foreach (var button in menuButtons)
            {
                if (button == activeButton)
                {
                    button.BackColor = activeColor;
                }
                else
                {
                    button.BackColor = inactiveColor;
                }
            }
        }

        // Khi mở ứng dụng, hiển thị mặc định màn hình Quản lý Phòng
        private void Form1_Load(object sender, EventArgs e)
        {
            // Nạp user control mặc định khi khởi động và đặt trạng thái nút đang chọn
            btnQLPhong_Click(btnQLPhong, EventArgs.Empty);
        }
        // Màn hình Quản lý Phòng
        private void btnQLPhong_Click(object sender, EventArgs e)
        {
            displayPanel.Controls.Clear();
            ucQuanLyPhong uc = new ucQuanLyPhong();
            uc.Dock = DockStyle.Fill;
            displayPanel.Controls.Add(uc);
            SetActiveButton(sender as Button);
        }

        // Màn hình Quản lý Check-in
        private void btnQLCheckIn_Click(object sender, EventArgs e)
        {
            displayPanel.Controls.Clear();
            ucQuanLyCheckIn uc = new ucQuanLyCheckIn();
            uc.Dock = DockStyle.Fill;
            displayPanel.Controls.Add(uc);
            SetActiveButton(sender as Button);
        }

        // Màn hình Quản lý Check-out
        private void btnQLCheckOut_Click(object sender, EventArgs e)
        {
            displayPanel.Controls.Clear();
            ucQuanLyCheckOut uc = new ucQuanLyCheckOut();
            uc.Dock = DockStyle.Fill;
            displayPanel.Controls.Add(uc);
            SetActiveButton(sender as Button);
        }

        // Màn hình Lập Hóa Đơn
        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            displayPanel.Controls.Clear();
            ucLapHoaDon uc = new ucLapHoaDon("");
            uc.Dock = DockStyle.Fill;
            displayPanel.Controls.Add(uc);
            SetActiveButton(sender as Button);
        }

        // Màn hình Quản lý Đặt Phòng Online
        private void btnQLKhachHang_Click(object sender, EventArgs e)
        {
            displayPanel.Controls.Clear();
            ucQuanLyDatPhongOnline uc = new ucQuanLyDatPhongOnline();
            uc.Dock = DockStyle.Fill;
            displayPanel.Controls.Add(uc);
            SetActiveButton(sender as Button);
        }
    }
}
