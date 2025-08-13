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
using System.IO;

namespace HTQLKS
{
    public partial class ucQuanLyDatPhongOnline : UserControl
    {
        // Nguồn dữ liệu chính và các adapter để truy cập bảng liên quan đến đặt phòng online
        private QLKSDataSet qlksDataSet;
        private QLKSDataSetTableAdapters.DATPHONGTableAdapter datPhongAdapter;
        private QLKSDataSetTableAdapters.KHACHHANGTableAdapter khachHangAdapter;
        private QLKSDataSetTableAdapters.PHONGTableAdapter phongAdapter;
        private QLKSDataSetTableAdapters.LOAIPHONGTableAdapter loaiPhongAdapter;
        // BindingSource để liên kết dữ liệu hiển thị lên DataGridView
        private BindingSource bindingSource = new BindingSource();
        // private bool isEditing = false; // Không sử dụng trong chức năng này
        // Mã đặt phòng hiện được chọn để thao tác chi tiết
        private string currentMaDatPhong = null;

        // Khởi tạo control và gắn sự kiện tải dữ liệu ban đầu
        public ucQuanLyDatPhongOnline()
        {
            InitializeComponent();
            this.Load += ucQuanLyDatPhongOnline_Load;
        }

        // Chuỗi thao tác khi control được nạp: chuẩn bị truy cập dữ liệu, tải dữ liệu, cấu hình UI, nạp combobox, gắn events và áp dụng bộ lọc lần đầu
        private void ucQuanLyDatPhongOnline_Load(object sender, EventArgs e)
        {
            InitializeDataAccess();
            LoadData();
            ConfigureGridView();
            LoadComboBoxData();
            SetupEventHandlers();
            SetupFilters();
            ApplyFilters(); // Gọi hàm lọc khi load xong
        }

        // Khởi tạo DataSet và các TableAdapter với cùng một SqlConnection
        private void InitializeDataAccess()
        {
            string connectionString = Properties.Settings.Default.QLKSConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            qlksDataSet = new QLKSDataSet();
            datPhongAdapter = new QLKSDataSetTableAdapters.DATPHONGTableAdapter() { Connection = connection };
            khachHangAdapter = new QLKSDataSetTableAdapters.KHACHHANGTableAdapter() { Connection = connection };
            phongAdapter = new QLKSDataSetTableAdapters.PHONGTableAdapter() { Connection = connection };
            loaiPhongAdapter = new QLKSDataSetTableAdapters.LOAIPHONGTableAdapter() { Connection = connection };
        }

        // Nạp dữ liệu từ các bảng liên quan và hiển thị lên lưới
        private void LoadData()
        {
            try
            {
                datPhongAdapter.Fill(qlksDataSet.DATPHONG);
                khachHangAdapter.Fill(qlksDataSet.KHACHHANG);
                phongAdapter.Fill(qlksDataSet.PHONG);
                loaiPhongAdapter.Fill(qlksDataSet.LOAIPHONG);
                DisplayOnlineBookingData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu từ cơ sở dữ liệu: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Truy vấn join giữa DATPHONG, KHACHHANG, PHONG, LOAIPHONG để hiển thị danh sách đặt phòng online
        private void DisplayOnlineBookingData()
        {
            // Hiển thị tất cả các đặt phòng online
            var onlineBookingData = from dp in qlksDataSet.DATPHONG
                                   join kh in qlksDataSet.KHACHHANG on dp.MaKH equals kh.MaKH
                                   join p in qlksDataSet.PHONG on dp.MaPhong equals p.MaPhong
                                   join lp in qlksDataSet.LOAIPHONG on p.MaLoaiPhong equals lp.MaLoaiPhong
                                   select new
                                   {
                                       MaDatPhong = dp.MaDatPhong,
                                       TenKhachHang = kh.HoTen,
                                       CCCD = kh.IsCCCDNull() ? "" : kh.CCCD,
                                       SDT = kh.IsSDTNull() ? "" : kh.SDT,
                                       Email = kh.IsEmailNull() ? "" : kh.Email,
                                       LoaiPhong = lp.TenLoaiPhong,
                                       SoPhong = p.SoPhong,
                                       NgayDat = dp.NgayDat,
                                       NgayCheckIn = dp.NgayCheckIn,
                                       NgayCheckOut = dp.NgayCheckOut,
                                       SoNguoi = dp.SoNguoi,
                                       TrangThai = dp.TrangThai,
                                       GhiChu = dp.IsGhiChuNull() ? "" : dp.GhiChu
                                   };
            bindingSource.DataSource = onlineBookingData.ToList();
            dgvOnlineBookings.DataSource = bindingSource;
        }

        // Cấu hình tiêu đề cột và ẩn các cột phụ
        private void ConfigureGridView()
        {
            dgvOnlineBookings.Columns["MaDatPhong"].HeaderText = "Mã đặt phòng";
            dgvOnlineBookings.Columns["TenKhachHang"].HeaderText = "Tên khách hàng";
            dgvOnlineBookings.Columns["CCCD"].HeaderText = "CCCD";
            dgvOnlineBookings.Columns["SDT"].HeaderText = "Số điện thoại";
            dgvOnlineBookings.Columns["Email"].HeaderText = "Email";
            dgvOnlineBookings.Columns["LoaiPhong"].HeaderText = "Loại phòng";
            dgvOnlineBookings.Columns["SoPhong"].HeaderText = "Số phòng";
            dgvOnlineBookings.Columns["NgayDat"].HeaderText = "Ngày đặt";
            dgvOnlineBookings.Columns["NgayCheckIn"].HeaderText = "Ngày check-in";
            dgvOnlineBookings.Columns["NgayCheckOut"].HeaderText = "Ngày check-out";
            dgvOnlineBookings.Columns["SoNguoi"].HeaderText = "Số người";
            dgvOnlineBookings.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgvOnlineBookings.Columns["GhiChu"].HeaderText = "Ghi chú";

            // Ẩn một số cột không cần thiết
            dgvOnlineBookings.Columns["GhiChu"].Visible = false;
        }

        // Nạp dữ liệu cho combobox lọc theo loại phòng và trạng thái
        private void LoadComboBoxData()
        {
            // Load loại phòng cho filter
            var loaiPhongList = qlksDataSet.LOAIPHONG.Select(lp => lp.TenLoaiPhong).Distinct().ToList();
            loaiPhongList.Insert(0, "Tất cả");
            cmbFilterLoaiPhong.DataSource = loaiPhongList;
            cmbFilterLoaiPhong.SelectedIndex = 0;

            // Load tất cả các trạng thái có trong database
            var trangThaiList = qlksDataSet.DATPHONG.Select(dp => dp.TrangThai).Distinct().ToList();
            trangThaiList.Insert(0, "Tất cả");
            cmbFilterTrangThai.DataSource = trangThaiList;
            cmbFilterTrangThai.SelectedIndex = 0;
        }

        // Gắn sự kiện cho các nút và điều khiển
        private void SetupEventHandlers()
        {
            btnAddNew.Click += BtnAddNew_Click;
            btnExport.Click += BtnExport_Click;
            btnConfirm.Click += BtnConfirm_Click;
            btnCancel.Click += BtnCancel_Click;
            btnReject.Click += BtnReject_Click;
            dgvOnlineBookings.CellClick += DgvOnlineBookings_CellClick;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            cmbFilterLoaiPhong.SelectedIndexChanged += Filters_Changed;
            cmbFilterTrangThai.SelectedIndexChanged += Filters_Changed;
            dtpFilterNgayDat.ValueChanged += Filters_Changed;
            
            // Thêm xử lý để đảm bảo bảng không bị mất khi combobox mất focus
            cmbFilterLoaiPhong.LostFocus += (sender, e) => {
                if (dgvOnlineBookings.DataSource == null)
                {
                    ApplyFilters();
                }
            };
            
            cmbFilterTrangThai.LostFocus += (sender, e) => {
                if (dgvOnlineBookings.DataSource == null)
                {
                    ApplyFilters();
                }
            };
        }

        // Cấu hình UI cho khu vực lọc và placeholder hộp tìm kiếm
        private void SetupFilters()
        {
            dtpFilterNgayDat.Format = DateTimePickerFormat.Custom;
            dtpFilterNgayDat.CustomFormat = "dd/MM/yyyy";
            dtpFilterNgayDat.ShowCheckBox = true;
            dtpFilterNgayDat.Checked = false;
            
            // Thiết lập placeholder cho search box
            txtSearch.Text = "Tìm kiếm theo mã, tên, SĐT, email...";
            txtSearch.ForeColor = System.Drawing.Color.Gray;
            
            txtSearch.GotFocus += (sender, e) => {
                if (txtSearch.Text == "Tìm kiếm theo mã, tên, SĐT, email...")
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = System.Drawing.Color.White;
                }
            };
            
            txtSearch.LostFocus += (sender, e) => {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "Tìm kiếm theo mã, tên, SĐT, email...";
                    txtSearch.ForeColor = System.Drawing.Color.Gray;
                }
            };
        }

        // Chuẩn bị form để thêm mới/xử lý đặt phòng
        private void BtnAddNew_Click(object sender, EventArgs e)
        {
            ResetForm();
            lblDetailsTitle.Text = "Thông tin đặt phòng online";
            btnConfirm.Text = "Xác nhận đặt phòng";
            pnlDetails.Visible = true;
        }

        // Xuất dữ liệu hiện có trong lưới ra CSV/Excel đơn giản
        private void BtnExport_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có dữ liệu để xuất không
                if (dgvOnlineBookings.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Hiển thị dialog chọn nơi lưu file
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV files (*.csv)|*.csv|Excel files (*.xlsx)|*.xlsx";
                saveDialog.FileName = "Bao_cao_dat_phong_online_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    if (saveDialog.FilterIndex == 1) // CSV
                    {
                        ExportToCSV(saveDialog.FileName);
                        MessageBox.Show("Xuất báo cáo CSV thành công!\nFile được lưu tại: " + saveDialog.FileName, 
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else // Excel
                    {
                        ExportToExcel(saveDialog.FileName);
                        MessageBox.Show("Xuất báo cáo Excel thành công!\nFile được lưu tại: " + saveDialog.FileName, 
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Ghi file CSV theo UTF-8, escape giá trị chứa dấu phẩy/nháy
        private void ExportToCSV(string filePath)
        {
            // Đảm bảo file có extension .csv
            if (!filePath.EndsWith(".csv"))
                filePath += ".csv";

            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                // Header
                writer.WriteLine("Mã đặt phòng,Tên khách hàng,CCCD,Số điện thoại,Email,Loại phòng,Số phòng,Ngày đặt,Ngày check-in,Ngày check-out,Số người,Trạng thái");

                // Dữ liệu
                foreach (DataGridViewRow row in dgvOnlineBookings.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        var values = new List<string>
                        {
                            EscapeCsvValue(row.Cells["MaDatPhong"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["TenKhachHang"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["CCCD"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["SDT"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["Email"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["LoaiPhong"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["SoPhong"].Value?.ToString() ?? ""),
                            EscapeCsvValue(FormatDate(row.Cells["NgayDat"].Value)),
                            EscapeCsvValue(FormatDate(row.Cells["NgayCheckIn"].Value)),
                            EscapeCsvValue(FormatDate(row.Cells["NgayCheckOut"].Value)),
                            EscapeCsvValue(row.Cells["SoNguoi"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["TrangThai"].Value?.ToString() ?? "")
                        };

                        writer.WriteLine(string.Join(",", values));
                    }
                }
            }
        }

        // Ghi file với đuôi .xlsx nhưng theo định dạng CSV BOM để Excel mở tiếng Việt tốt
        private void ExportToExcel(string filePath)
        {
            // Đảm bảo file có extension .xlsx
            if (!filePath.EndsWith(".xlsx"))
                filePath += ".xlsx";

            // Tạo file CSV với encoding UTF-8 BOM để Excel có thể đọc tiếng Việt
            using (StreamWriter writer = new StreamWriter(filePath, false, new UTF8Encoding(true)))
            {
                // Header
                writer.WriteLine("Mã đặt phòng,Tên khách hàng,CCCD,Số điện thoại,Email,Loại phòng,Số phòng,Ngày đặt,Ngày check-in,Ngày check-out,Số người,Trạng thái");

                // Dữ liệu
                foreach (DataGridViewRow row in dgvOnlineBookings.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        var values = new List<string>
                        {
                            EscapeCsvValue(row.Cells["MaDatPhong"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["TenKhachHang"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["CCCD"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["SDT"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["Email"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["LoaiPhong"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["SoPhong"].Value?.ToString() ?? ""),
                            EscapeCsvValue(FormatDate(row.Cells["NgayDat"].Value)),
                            EscapeCsvValue(FormatDate(row.Cells["NgayCheckIn"].Value)),
                            EscapeCsvValue(FormatDate(row.Cells["NgayCheckOut"].Value)),
                            EscapeCsvValue(row.Cells["SoNguoi"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["TrangThai"].Value?.ToString() ?? "")
                        };

                        writer.WriteLine(string.Join(",", values));
                    }
                }
            }
        }

        // Bọc giá trị CSV nếu có ký tự đặc biệt
        private string EscapeCsvValue(string value)
        {
            if (string.IsNullOrEmpty(value))
                return "";

            // Nếu có dấu phẩy, dấu ngoặc kép hoặc xuống dòng, bọc trong dấu ngoặc kép
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            return value;
        }

        // Định dạng ngày theo dd/MM/yyyy, xử lý null
        private string FormatDate(object dateValue)
        {
            if (dateValue == null)
                return "";

            if (dateValue is DateTime date)
            {
                return date.ToString("dd/MM/yyyy");
            }

            return dateValue.ToString();
        }

        // Xác nhận đặt phòng: cập nhật trạng thái và ghi chú trực tiếp bằng SQL
        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDatPhong.Text))
            {
                MessageBox.Show("Vui lòng chọn đặt phòng từ danh sách.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string maDatPhong = txtMaDatPhong.Text;
                
                // Sử dụng SQL trực tiếp để tránh concurrency issues
                string connectionString = Properties.Settings.Default.QLKSConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    string updateQuery = @"UPDATE DATPHONG 
                                         SET TrangThai = @TrangThai, GhiChu = @GhiChu 
                                         WHERE MaDatPhong = @MaDatPhong";
                    
                    using (SqlCommand command = new SqlCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@TrangThai", "Chờ Check-in");
                        command.Parameters.AddWithValue("@GhiChu", 
                            string.IsNullOrWhiteSpace(txtGhiChu.Text) ? (object)DBNull.Value : txtGhiChu.Text);
                        command.Parameters.AddWithValue("@MaDatPhong", maDatPhong);
                        
                        int rowsAffected = command.ExecuteNonQuery();
                        
                        if (rowsAffected > 0)
                        {
                            // Refresh data từ database
                            LoadData();
                            MessageBox.Show("Xác nhận đặt phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ResetForm();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy đặt phòng để cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xác nhận đặt phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Từ chối đặt phòng: cập nhật trạng thái "Đã hủy" và ghi chú lý do
        private void BtnReject_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDatPhong.Text))
            {
                MessageBox.Show("Vui lòng chọn đặt phòng từ danh sách.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Bạn có chắc chắn muốn từ chối đặt phòng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    string maDatPhong = txtMaDatPhong.Text;
                    
                    // Sử dụng SQL trực tiếp để tránh concurrency issues
                    string connectionString = Properties.Settings.Default.QLKSConnectionString;
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        
                        string updateQuery = @"UPDATE DATPHONG 
                                             SET TrangThai = @TrangThai, GhiChu = @GhiChu 
                                             WHERE MaDatPhong = @MaDatPhong";
                        
                        using (SqlCommand command = new SqlCommand(updateQuery, connection))
                        {
                            command.Parameters.AddWithValue("@TrangThai", "Đã hủy");
                            
                            string ghiChu = "Đặt phòng bị từ chối bởi quản lý";
                            if (!string.IsNullOrWhiteSpace(txtGhiChu.Text))
                            {
                                ghiChu = "Lý do từ chối: " + txtGhiChu.Text;
                            }
                            command.Parameters.AddWithValue("@GhiChu", ghiChu);
                            command.Parameters.AddWithValue("@MaDatPhong", maDatPhong);
                            
                            int rowsAffected = command.ExecuteNonQuery();
                            
                            if (rowsAffected > 0)
                            {
                                // Refresh data từ database
                                LoadData();
                                MessageBox.Show("Đã từ chối đặt phòng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                ResetForm();
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy đặt phòng để cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi từ chối đặt phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Hủy thao tác và ẩn khu vực chi tiết
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        // Bắt sự kiện chọn dòng trên lưới để hiển thị chi tiết đặt phòng
        private void DgvOnlineBookings_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string maDatPhong = dgvOnlineBookings.Rows[e.RowIndex].Cells["MaDatPhong"].Value.ToString();
            LoadBookingDetails(maDatPhong);
        }

        // Nạp dữ liệu chi tiết cho đặt phòng được chọn
        private void LoadBookingDetails(string maDatPhong)
        {
            var datPhongRow = qlksDataSet.DATPHONG.FindByMaDatPhong(maDatPhong);
            if (datPhongRow != null)
            {
                var khachHangRow = qlksDataSet.KHACHHANG.FindByMaKH(datPhongRow.MaKH);
                var phongRow = qlksDataSet.PHONG.FindByMaPhong(datPhongRow.MaPhong);
                var loaiPhongRow = qlksDataSet.LOAIPHONG.FindByMaLoaiPhong(phongRow.MaLoaiPhong);

                txtMaDatPhong.Text = datPhongRow.MaDatPhong;
                txtTenKhachHang.Text = khachHangRow?.HoTen ?? "";
                txtCCCD.Text = khachHangRow != null && !khachHangRow.IsCCCDNull() ? khachHangRow.CCCD : "";
                txtSDT.Text = khachHangRow != null && !khachHangRow.IsSDTNull() ? khachHangRow.SDT : "";
                txtEmail.Text = khachHangRow != null && !khachHangRow.IsEmailNull() ? khachHangRow.Email : "";
                txtLoaiPhong.Text = loaiPhongRow?.TenLoaiPhong ?? "";
                txtSoPhong.Text = phongRow?.SoPhong ?? "";
                dtpNgayDat.Value = datPhongRow.NgayDat;
                dtpNgayCheckIn.Value = datPhongRow.NgayCheckIn;
                dtpNgayCheckOut.Value = datPhongRow.NgayCheckOut;
                numSoNguoi.Value = datPhongRow.SoNguoi;
                txtGhiChu.Text = datPhongRow.IsGhiChuNull() ? "" : datPhongRow.GhiChu;

                currentMaDatPhong = maDatPhong;
                pnlDetails.Visible = true;
            }
        }

        // Khi thay đổi nội dung tìm kiếm, áp dụng lọc nếu không phải placeholder
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            // Chỉ lọc khi text không phải là placeholder
            if (txtSearch.Text != "Tìm kiếm theo mã, tên, SĐT, email...")
            {
                ApplyFilters();
            }
        }

        // Áp dụng lại bộ lọc khi giá trị các điều kiện thay đổi
        private void Filters_Changed(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // Kết hợp các điều kiện lọc: trạng thái, tìm kiếm, loại phòng, ngày đặt
        private void ApplyFilters()
        {
            try
            {
                var query = from dp in qlksDataSet.DATPHONG
                            join kh in qlksDataSet.KHACHHANG on dp.MaKH equals kh.MaKH
                            join p in qlksDataSet.PHONG on dp.MaPhong equals p.MaPhong
                            join lp in qlksDataSet.LOAIPHONG on p.MaLoaiPhong equals lp.MaLoaiPhong
                            select new
                            {
                                MaDatPhong = dp.MaDatPhong,
                                TenKhachHang = kh.HoTen,
                                CCCD = kh.IsCCCDNull() ? "" : kh.CCCD,
                                SDT = kh.IsSDTNull() ? "" : kh.SDT,
                                Email = kh.IsEmailNull() ? "" : kh.Email,
                                LoaiPhong = lp.TenLoaiPhong,
                                SoPhong = p.SoPhong,
                                NgayDat = dp.NgayDat,
                                NgayCheckIn = dp.NgayCheckIn,
                                NgayCheckOut = dp.NgayCheckOut,
                                SoNguoi = dp.SoNguoi,
                                TrangThai = dp.TrangThai,
                                GhiChu = dp.IsGhiChuNull() ? "" : dp.GhiChu
                            };

                // Lọc theo trạng thái (nếu không phải "Tất cả")
                if (cmbFilterTrangThai.SelectedIndex > 0)
                {
                    string selectedStatus = cmbFilterTrangThai.SelectedItem.ToString();
                    query = query.Where(r => r.TrangThai == selectedStatus);
                }

                // Lọc theo tìm kiếm
                if (!string.IsNullOrWhiteSpace(txtSearch.Text) && txtSearch.Text != "Tìm kiếm theo mã, tên, SĐT, email...")
                {
                    string searchText = txtSearch.Text.ToLower();
                    query = query.Where(r =>
                        r.MaDatPhong.ToLower().Contains(searchText) ||
                        r.TenKhachHang.ToLower().Contains(searchText) ||
                        r.SDT.Contains(searchText) ||
                        r.Email.ToLower().Contains(searchText)
                    );
                }

                // Lọc theo loại phòng
                if (cmbFilterLoaiPhong.SelectedIndex > 0)
                {
                    string selectedType = cmbFilterLoaiPhong.SelectedItem.ToString();
                    query = query.Where(r => r.LoaiPhong == selectedType);
                }

                // Lọc theo ngày đặt
                if (dtpFilterNgayDat.Checked)
                {
                    DateTime selectedDate = dtpFilterNgayDat.Value.Date;
                    query = query.Where(r => r.NgayDat.Date == selectedDate);
                }

                bindingSource.DataSource = query.ToList();
                dgvOnlineBookings.DataSource = bindingSource;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lọc dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Nếu có lỗi, hiển thị lại tất cả dữ liệu
                DisplayOnlineBookingData();
            }
        }

        // Đưa giao diện chi tiết về trạng thái mặc định
        private void ResetForm()
        {
            txtMaDatPhong.Clear();
            txtTenKhachHang.Clear();
            txtCCCD.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtLoaiPhong.Clear();
            txtSoPhong.Clear();
            dtpNgayDat.Value = DateTime.Now;
            dtpNgayCheckIn.Value = DateTime.Now;
            dtpNgayCheckOut.Value = DateTime.Now.AddDays(1);
            numSoNguoi.Value = 1;
            txtGhiChu.Clear();
            currentMaDatPhong = null;
            pnlDetails.Visible = false;
        }
    }
} 