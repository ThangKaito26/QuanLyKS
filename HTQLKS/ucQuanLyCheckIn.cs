using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;

namespace HTQLKS
{
    public partial class ucQuanLyCheckIn : UserControl
    {
        private QLKSDataSet qlksDataSet;
        private QLKSDataSetTableAdapters.DATPHONGTableAdapter datPhongAdapter;
        private QLKSDataSetTableAdapters.KHACHHANGTableAdapter khachHangAdapter;
        private QLKSDataSetTableAdapters.PHONGTableAdapter phongAdapter;
        private QLKSDataSetTableAdapters.LOAIPHONGTableAdapter loaiPhongAdapter;
        private BindingSource bindingSource = new BindingSource();
        private bool isEditing = false;
        private string currentMaDatPhong = null;

        // Helper method để đảm bảo độ dài mã không vượt quá giới hạn
        private string EnsureMaxLength(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length > maxLength ? value.Substring(0, maxLength) : value;
        }

        // Helper method để reload dữ liệu từ database
        private void ReloadAllData()
        {
            try
            {
                // Xóa dữ liệu hiện có trước
                qlksDataSet.Clear();
                
                // Nạp lại dữ liệu (không dùng transaction)
                datPhongAdapter.Fill(qlksDataSet.DATPHONG);
                phongAdapter.Fill(qlksDataSet.PHONG);
                khachHangAdapter.Fill(qlksDataSet.KHACHHANG);
                loaiPhongAdapter.Fill(qlksDataSet.LOAIPHONG);
                
                Console.WriteLine("Data reloaded successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reloading data: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                // Không hiển thị MessageBox ở đây để tránh chặn UI
                // Ném ngoại lệ để hàm gọi xử lý
                throw new Exception($"Lỗi khi tải lại dữ liệu: {ex.Message}");
            }
        }

        public ucQuanLyCheckIn()
        {
            InitializeComponent();
            this.Load += ucQuanLyCheckIn_Load;
        }

        private void ucQuanLyCheckIn_Load(object sender, EventArgs e)
        {
            InitializeDataAccess();
            LoadData();
            ConfigureGridView();
            LoadComboBoxData();
            SetupEventHandlers();
            SetPlaceholderText();
            
            // Khởi tạo giao diện cho chế độ thêm mới
            txtMaDatPhong.Visible = false;
            cmbMaDatPhong.Visible = true;
            
            // Allow the date time picker to be toggled
            dtpFilterNgayDen.Format = DateTimePickerFormat.Custom;
            dtpFilterNgayDen.CustomFormat = "dd/MM/yyyy";
            dtpFilterNgayDen.ShowCheckBox = true;
            dtpFilterNgayDen.Checked = false;
            // Gọi hàm lọc ngay sau khi mọi thứ đã sẵn sàng
            Filters_Changed(null, null);
        }

        private void InitializeDataAccess()
        {
            string connectionString = Properties.Settings.Default.QLKSConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            qlksDataSet = new QLKSDataSet();
            datPhongAdapter = new QLKSDataSetTableAdapters.DATPHONGTableAdapter() { Connection = connection };
            khachHangAdapter = new QLKSDataSetTableAdapters.KHACHHANGTableAdapter() { Connection = connection };
            phongAdapter = new QLKSDataSetTableAdapters.PHONGTableAdapter() { Connection = connection };
            loaiPhongAdapter = new QLKSDataSetTableAdapters.LOAIPHONGTableAdapter() { Connection = connection };
            
            // Kiểm tra kết nối
            try
            {
                connection.Open();
                connection.Close();
                Console.WriteLine("Database connection successful");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database connection failed: {ex.Message}");
                MessageBox.Show($"Lỗi kết nối database: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                datPhongAdapter.Fill(qlksDataSet.DATPHONG);
                khachHangAdapter.Fill(qlksDataSet.KHACHHANG);
                phongAdapter.Fill(qlksDataSet.PHONG);
                loaiPhongAdapter.Fill(qlksDataSet.LOAIPHONG);
                DisplayCheckInData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load data from the database. Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayCheckInData()
        {
            // Tải mọi đặt phòng (bất kể trạng thái) để đảm bảo luôn hiển thị dữ liệu.
            var checkInData = from dp in qlksDataSet.DATPHONG
                              where dp.RowState != DataRowState.Deleted && dp.RowState != DataRowState.Detached
                              join kh_join in qlksDataSet.KHACHHANG.Where(k => k.RowState != DataRowState.Deleted && k.RowState != DataRowState.Detached)
                                  on dp.MaKH equals kh_join.MaKH into kh_group
                              from kh in kh_group.DefaultIfEmpty()
                              join p_join in qlksDataSet.PHONG.Where(p => p.RowState != DataRowState.Deleted && p.RowState != DataRowState.Detached)
                                  on dp.MaPhong equals p_join.MaPhong into p_group
                              from p in p_group.DefaultIfEmpty()
                              join lp_join in qlksDataSet.LOAIPHONG.Where(l => l.RowState != DataRowState.Deleted && l.RowState != DataRowState.Detached)
                                  on (p == null ? "" : p.MaLoaiPhong) equals lp_join.MaLoaiPhong into lp_group
                              from lp in lp_group.DefaultIfEmpty()
                              select new
                              {
                                  MaDatPhong = dp.MaDatPhong,
                                  TenKhachHang = (kh == null ? "N/A" : kh.HoTen),
                                  CCCD = (kh == null ? "N/A" : kh.CCCD),
                                  SDT = (kh == null ? "N/A" : kh.SDT),
                                  NgayDen = dp.NgayCheckIn,
                                  LoaiPhong = (lp == null ? "N/A" : lp.TenLoaiPhong),
                                  SoPhong = (p == null ? "N/A" : p.SoPhong)
                              };
            
            var resultList = checkInData.ToList();
            bindingSource.DataSource = resultList;
            dgvCheckIn.DataSource = bindingSource;
        }

        private void ConfigureGridView()
        {
            dgvCheckIn.Columns["MaDatPhong"].HeaderText = "Mã Đặt Phòng";
            dgvCheckIn.Columns["TenKhachHang"].HeaderText = "Tên Khách Hàng";
            dgvCheckIn.Columns["CCCD"].HeaderText = "CCCD/CMND";
            dgvCheckIn.Columns["SDT"].HeaderText = "Số Điện Thoại";
            dgvCheckIn.Columns["NgayDen"].HeaderText = "Ngày Đến";
            dgvCheckIn.Columns["LoaiPhong"].HeaderText = "Loại Phòng";
            dgvCheckIn.Columns["SoPhong"].HeaderText = "Số Phòng";

            dgvCheckIn.Columns["TenKhachHang"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            
            // Thêm cột nút Sửa và Xóa
            DataGridViewButtonColumn editButton = new DataGridViewButtonColumn
            {
                Name = "Edit",
                Text = "Sửa",
                UseColumnTextForButtonValue = true,
                HeaderText = "Thao tác",
                FlatStyle = FlatStyle.Flat,
                DefaultCellStyle = { BackColor = Color.FromArgb(49, 130, 206), ForeColor = Color.White }
            };
            dgvCheckIn.Columns.Add(editButton);

            DataGridViewButtonColumn deleteButton = new DataGridViewButtonColumn
            {
                Name = "Delete",
                Text = "Xóa",
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                DefaultCellStyle = { BackColor = Color.FromArgb(224, 79, 95), ForeColor = Color.White }
            };
            dgvCheckIn.Columns.Add(deleteButton);
        }
        
        private void LoadComboBoxData()
        {
            // --- Combobox bộ lọc ---
            var roomTypesFilter = qlksDataSet.LOAIPHONG.Select(lp => lp.TenLoaiPhong).Distinct().ToList();
            roomTypesFilter.Insert(0, "Tất cả loại phòng");
            cmbFilterLoaiPhong.DataSource = roomTypesFilter;
            cmbFilterLoaiPhong.SelectedIndex = 0;
            
            var roomNumbersFilter = qlksDataSet.PHONG.Select(p => p.SoPhong).Distinct().ToList();
            roomNumbersFilter.Insert(0, "Tất cả số phòng");
            cmbFilterSoPhong.DataSource = roomNumbersFilter;
            cmbFilterSoPhong.SelectedIndex = 0;

            // --- Combobox của form nhập ---
            // Combobox khách hàng (chỉ dùng khi chỉnh sửa)
            cmbTenKhach.DataSource = qlksDataSet.KHACHHANG;
            cmbTenKhach.DisplayMember = "HoTen";
            cmbTenKhach.ValueMember = "MaKH";
            cmbTenKhach.SelectedIndex = -1;

            // Combobox loại phòng
            cmbLoaiPhong.DataSource = qlksDataSet.LOAIPHONG;
            cmbLoaiPhong.DisplayMember = "TenLoaiPhong";
            cmbLoaiPhong.ValueMember = "MaLoaiPhong";
            cmbLoaiPhong.SelectedIndex = -1;
            
            // Load danh sách đặt phòng chờ check-in cho ComboBox
            LoadPendingCheckInBookings();
        }
        
        private void SetPlaceholderText()
        {
            txtSearch.Text = "Tìm kiếm theo mã, tên, cccd, sđt...";
            txtSearch.ForeColor = Color.Gray;
            txtSearch.GotFocus += (s, e) => {
                if (txtSearch.Text == "Tìm kiếm theo mã, tên, cccd, sđt...")
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.White;
                }
            };
            txtSearch.LostFocus += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "Tìm kiếm theo mã, tên, cccd, sđt...";
                    txtSearch.ForeColor = Color.Gray;
                }
            };
        }

        private void SetupEventHandlers()
        {
            // Sự kiện lọc
            txtSearch.TextChanged += new EventHandler(Filters_Changed);
            dtpFilterNgayDen.ValueChanged += new EventHandler(Filters_Changed);
            cmbFilterLoaiPhong.SelectedIndexChanged += new EventHandler(Filters_Changed);
            cmbFilterSoPhong.SelectedIndexChanged += new EventHandler(Filters_Changed);

            // Sự kiện form nhập liệu
            cmbTenKhach.SelectedIndexChanged += CmbTenKhach_SelectedIndexChanged;
            cmbLoaiPhong.SelectedIndexChanged += CmbLoaiPhong_SelectedIndexChanged;
            cmbMaDatPhong.SelectedIndexChanged += CmbMaDatPhong_SelectedIndexChanged;

            // Sự kiện nút
            btnAddNew.Click += BtnAddNew_Click;
            btnCheckInTrucTiep.Click += BtnCheckInTrucTiep_Click;
            btnExport.Click += BtnExport_Click;
            btnConfirm.Click += BtnConfirm_Click;
            btnCancel.Click += BtnCancel_Click;
            dgvCheckIn.CellContentClick += DgvCheckIn_CellContentClick;
        }

        private void CmbLoaiPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbLoaiPhong.SelectedValue != null && cmbLoaiPhong.SelectedValue != DBNull.Value)
            {
                string maLoaiPhong = cmbLoaiPhong.SelectedValue.ToString();
                // Luôn lấy lại danh sách phòng trống mới nhất
                var availableRooms = qlksDataSet.PHONG
                    .Where(p => p.RowState != DataRowState.Deleted 
                            && p.RowState != DataRowState.Detached
                            && p.MaLoaiPhong == maLoaiPhong 
                            && p.TrangThai == "Trống")
                    .ToList();
                cmbSoPhong.DataSource = availableRooms;
                cmbSoPhong.DisplayMember = "SoPhong";
                cmbSoPhong.ValueMember = "MaPhong";
                cmbSoPhong.SelectedIndex = availableRooms.Any() ? 0 : -1;
            }
            else
            {
                cmbSoPhong.DataSource = null;
                cmbSoPhong.Items.Clear();
            }
        }

        private void CmbTenKhach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTenKhach.SelectedValue != null)
            {
                var khachHangRow = qlksDataSet.KHACHHANG.FindByMaKH(cmbTenKhach.SelectedValue.ToString());
                if (khachHangRow != null)
                {
                    txtCCCD.Text = khachHangRow.CCCD;
                    txtSDT.Text = khachHangRow.SDT;
                }
            }
        }

        private void DgvCheckIn_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string maDatPhong = dgvCheckIn.Rows[e.RowIndex].Cells["MaDatPhong"].Value.ToString();

            // Xử lý khi bấm nút Sửa
            if (e.ColumnIndex == dgvCheckIn.Columns["Edit"].Index)
            {
                isEditing = true;
                currentMaDatPhong = maDatPhong;
                lblDetailsTitle.Text = "Chỉnh sửa thông tin Check-in";
                btnConfirm.Text = "Cập nhật";

                // Hiển thị TextBox cho mã đặt phòng khi edit
                txtMaDatPhong.Visible = true;
                cmbMaDatPhong.Visible = false;

                // Luôn ẩn ComboBox, chỉ dùng TextBox cho khách hàng
                cmbTenKhach.Visible = false;
                txtTenKhach.Visible = true;

                var datPhongRow = qlksDataSet.DATPHONG.FindByMaDatPhong(maDatPhong);
                if (datPhongRow != null && datPhongRow.RowState != DataRowState.Deleted && datPhongRow.RowState != DataRowState.Detached)
                {
                    txtMaDatPhong.Text = datPhongRow.MaDatPhong;
                    
                    // Cải thiện xử lý DateTime để tránh lỗi độ chính xác
                    try
                    {
                        dtpNgayCheckIn.Value = datPhongRow.NgayCheckIn;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error setting DateTimePicker value: {ex.Message}");
                        // Fallback to current date if there's an issue
                        dtpNgayCheckIn.Value = DateTime.Now;
                    }

                    // Nạp thông tin khách hàng
                    if (!datPhongRow.IsNull("MaKH"))
                    {
                        var khachHangRow = qlksDataSet.KHACHHANG.FindByMaKH(datPhongRow.MaKH);
                        if (khachHangRow != null)
                        {
                            txtTenKhach.Text = khachHangRow.HoTen;
                            txtCCCD.Text = khachHangRow.CCCD;
                            txtSDT.Text = khachHangRow.SDT;
                        }
                    }

                    // Nạp thông tin phòng
                    if (!datPhongRow.IsNull("MaPhong"))
                    {
                        var phongRow = qlksDataSet.PHONG.FindByMaPhong(datPhongRow.MaPhong);
                        if (phongRow != null && phongRow.RowState != DataRowState.Deleted && phongRow.RowState != DataRowState.Detached)
                        {
                            cmbLoaiPhong.SelectedValue = phongRow.MaLoaiPhong;
                            // Hiển thị cả phòng đang sử dụng (của khách) và các phòng trống cùng loại
                            var soPhongList = qlksDataSet.PHONG
                                .Where(p =>
                                    p.MaLoaiPhong == phongRow.MaLoaiPhong &&
                                    (p.TrangThai == "Trống" || p.MaPhong == phongRow.MaPhong) &&
                                    p.RowState != DataRowState.Deleted && p.RowState != DataRowState.Detached)
                                .ToList();
                            cmbSoPhong.DataSource = soPhongList;
                            cmbSoPhong.DisplayMember = "SoPhong";
                            cmbSoPhong.ValueMember = "MaPhong";
                            cmbSoPhong.SelectedValue = phongRow.MaPhong;
                        }
                        else
                        {
                            cmbLoaiPhong.SelectedIndex = -1;
                            cmbSoPhong.DataSource = null;
                            cmbSoPhong.Items.Clear();
                        }
                    }
                }
            }
            // Xử lý khi bấm nút Xóa
            else if (e.ColumnIndex == dgvCheckIn.Columns["Delete"].Index)
            {
                if (MessageBox.Show($"Bạn có chắc muốn xóa check-in có mã {maDatPhong}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    // Xóa trực tiếp bằng SQL
                    using (var connection = new SqlConnection(Properties.Settings.Default.QLKSConnectionString))
                    {
                        connection.Open();
                        using (var cmd = new SqlCommand("DELETE FROM DATPHONG WHERE MaDatPhong = @MaDatPhong", connection))
                        {
                            cmd.Parameters.AddWithValue("@MaDatPhong", maDatPhong);
                            int rows = cmd.ExecuteNonQuery();
                            if (rows > 0)
                            {
                                ReloadAllData();
                                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                DisplayCheckInData();
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy dòng để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
        }

        private void Filters_Changed(object sender, EventArgs e)
        {
            var query = from dp in qlksDataSet.DATPHONG
                        where (dp.TrangThai == "Đã xác nhận" || dp.TrangThai == "Đã check-in")
                            && dp.RowState != DataRowState.Deleted 
                            && dp.RowState != DataRowState.Detached
                        join kh in qlksDataSet.KHACHHANG.Where(k => k.RowState != DataRowState.Deleted && k.RowState != DataRowState.Detached)
                            on dp.MaKH equals kh.MaKH
                        join p in qlksDataSet.PHONG.Where(p => p.RowState != DataRowState.Deleted && p.RowState != DataRowState.Detached)
                            on dp.MaPhong equals p.MaPhong
                        join lp in qlksDataSet.LOAIPHONG.Where(l => l.RowState != DataRowState.Deleted && l.RowState != DataRowState.Detached)
                            on p.MaLoaiPhong equals lp.MaLoaiPhong
                        select new
                        {
                            MaDatPhong = dp.MaDatPhong,
                            TenKhachHang = kh.HoTen,
                            CCCD = kh.CCCD,
                            SDT = kh.SDT,
                            NgayDen = dp.NgayCheckIn,
                            LoaiPhong = lp.TenLoaiPhong,
                            SoPhong = p.SoPhong
                        };

            // Ô tìm kiếm
            if (!string.IsNullOrWhiteSpace(txtSearch.Text) && txtSearch.Text != "Tìm kiếm theo mã, tên, cccd, sđt...")
            {
                string searchText = txtSearch.Text.ToLower();
                query = query.Where(r => r.MaDatPhong.ToLower().Contains(searchText) ||
                                         r.TenKhachHang.ToLower().Contains(searchText) ||
                                         r.CCCD.ToLower().Contains(searchText) ||
                                         r.SDT.ToLower().Contains(searchText));
            }

            // Bỏ bộ lọc theo tên khách (txtFilterTenKhach)

            // Lọc theo ngày đến
            if (dtpFilterNgayDen.Checked)
            {
                query = query.Where(r => r.NgayDen.Date == dtpFilterNgayDen.Value.Date);
            }

            // Lọc theo loại phòng
            if (cmbFilterLoaiPhong.SelectedIndex > 0)
            {
                string selectedType = cmbFilterLoaiPhong.SelectedItem.ToString();
                query = query.Where(r => r.LoaiPhong == selectedType);
            }

            // Lọc theo số phòng
            if (cmbFilterSoPhong.SelectedIndex > 0)
            {
                string selectedRoom = cmbFilterSoPhong.SelectedItem.ToString();
                query = query.Where(r => r.SoPhong == selectedRoom);
            }

            bindingSource.DataSource = query.ToList();
            dgvCheckIn.DataSource = bindingSource;
        }

        private void BtnAddNew_Click(object sender, EventArgs e)
        {
            ResetForm();
            LoadPendingCheckInBookings();
        }

        private void BtnCheckInTrucTiep_Click(object sender, EventArgs e)
        {
            ResetFormForDirectCheckIn();
        }

        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem có phải đang xử lý đặt phòng đã có không
            if (!string.IsNullOrEmpty(currentMaDatPhong) && cmbMaDatPhong.Visible)
            {
                // Xác nhận check-in cho đặt phòng đã có
                ConfirmCheckInForExistingBooking();
                return;
            }

            // Kiểm tra xem có phải đang xử lý check-in trực tiếp không
            if (txtMaDatPhong.Visible && !string.IsNullOrEmpty(txtMaDatPhong.Text) && !isEditing)
            {
                // Xử lý check-in trực tiếp với mã đặt phòng đã được tạo
                ProcessDirectCheckIn();
                return;
            }

            // --- Tăng cường kiểm tra hợp lệ cho thêm mới ---
            if (string.IsNullOrWhiteSpace(txtTenKhach.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCCCD.Text) || txtCCCD.Text.Length < 9 || !txtCCCD.Text.All(char.IsDigit))
            {
                MessageBox.Show("CCCD không hợp lệ. Phải có ít nhất 9 chữ số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtSDT.Text) || txtSDT.Text.Length != 10 || !txtSDT.Text.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại không hợp lệ. Phải có 10 chữ số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            // Validation cho ngày check-in
            if (dtpNgayCheckIn.Value < DateTime.Today)
            {
                MessageBox.Show("Ngày check-in không thể là ngày trong quá khứ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            // Validation cho ngày check-out (đảm bảo >= ngày check-in)
            DateTime ngayCheckOut = dtpNgayCheckIn.Value.AddDays(1);
            if (ngayCheckOut <= dtpNgayCheckIn.Value)
            {
                MessageBox.Show("Ngày check-out phải lớn hơn ngày check-in.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbLoaiPhong.SelectedIndex == -1 || cmbLoaiPhong.SelectedValue == null || cmbLoaiPhong.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Vui lòng chọn loại phòng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbSoPhong.SelectedIndex == -1 || cmbSoPhong.Items.Count == 0 || cmbSoPhong.SelectedValue == null || cmbSoPhong.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Không có phòng trống cho loại phòng đã chọn hoặc bạn chưa chọn phòng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (isEditing)
                {
                    // Sử dụng direct SQL update để tránh lỗi concurrency
                    UpdateExistingRecord();
                }
                else
                {
                    // Add new customer
                    var rand = new Random();
                    string newMaKH;
                    do {
                        newMaKH = EnsureMaxLength($"KH{DateTime.Now:HHmmss}{rand.Next(10,99)}", 10);
                    } while (qlksDataSet.KHACHHANG.Any(kh => kh.MaKH == newMaKH));

                    var newKhachHangRow = qlksDataSet.KHACHHANG.NewKHACHHANGRow();
                    newKhachHangRow.MaKH = newMaKH;
                    newKhachHangRow.HoTen = txtTenKhach.Text;
                    newKhachHangRow.CCCD = txtCCCD.Text;
                    newKhachHangRow.SDT = txtSDT.Text;
                    qlksDataSet.KHACHHANG.AddKHACHHANGRow(newKhachHangRow);

                    // Cập nhật KHACHHANG xuống DB trước để tránh lỗi khóa ngoại
                    khachHangAdapter.Update(qlksDataSet.KHACHHANG.Select(null, null, DataViewRowState.Added));
                    qlksDataSet.KHACHHANG.AcceptChanges();

                    // Đảm bảo phòng vẫn còn trống
                    var selectedMaPhong = cmbSoPhong.SelectedValue?.ToString();
                    if (string.IsNullOrEmpty(selectedMaPhong))
                    {
                        MessageBox.Show("Vui lòng chọn phòng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    
                    // Đảm bảo MaPhong không vượt quá 10 ký tự
                    selectedMaPhong = EnsureMaxLength(selectedMaPhong, 10);
                    
                    var phongRow = qlksDataSet.PHONG.FirstOrDefault(p => p.MaPhong == selectedMaPhong && p.TrangThai == "Trống" && p.RowState != DataRowState.Deleted && p.RowState != DataRowState.Detached);
                    if (phongRow == null)
                    {
                        MessageBox.Show("Phòng đã được đặt hoặc không còn phòng trống. Vui lòng chọn lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Thêm mới booking bằng direct SQL
                    AddNewBooking(newMaKH, selectedMaPhong);
                    ReloadAllData();
                    MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DisplayCheckInData();
                    ResetForm();
                    return;
                }

                // Debug: Kiểm tra các dòng sẵn sàng cập nhật
                var modifiedKhachHang = qlksDataSet.KHACHHANG.Select(null, null, DataViewRowState.ModifiedCurrent);
                var addedDatPhong = qlksDataSet.DATPHONG.Select(null, null, DataViewRowState.Added);
                var modifiedDatPhong = qlksDataSet.DATPHONG.Select(null, null, DataViewRowState.ModifiedCurrent);
                var modifiedPhong = qlksDataSet.PHONG.Select(null, null, DataViewRowState.ModifiedCurrent);

                Console.WriteLine($"Modified KHACHHANG: {modifiedKhachHang.Length}");
                Console.WriteLine($"Added DATPHONG: {addedDatPhong.Length}");
                Console.WriteLine($"Modified DATPHONG: {modifiedDatPhong.Length}");
                Console.WriteLine($"Modified PHONG: {modifiedPhong.Length}");

                // Debug: Kiểm tra có thay đổi nào hay không
                bool hasAnyChanges = modifiedKhachHang.Length > 0 || addedDatPhong.Length > 0 || 
                                   modifiedDatPhong.Length > 0 || modifiedPhong.Length > 0;
                
                if (!hasAnyChanges && !isEditing)
                {
                    Console.WriteLine("No changes detected in DataSet");
                    MessageBox.Show("Không có thay đổi nào được phát hiện trong dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Sử dụng transaction scope đơn giản hơn
                using (var transaction = new TransactionScope())
                {
                    try
                    {
                // Lưu thay đổi theo đúng thứ tự và xử lý lỗi phù hợp
                        int khachHangUpdated = 0;
                        int datPhongUpdated = 0;
                        int phongUpdated = 0;

                        // Update KHACHHANG
                        var khachHangRows = qlksDataSet.KHACHHANG.Select(null, null, DataViewRowState.ModifiedCurrent);
                        if (khachHangRows.Length > 0)
                        {
                            khachHangUpdated = khachHangAdapter.Update(khachHangRows);
                            Console.WriteLine($"KHACHHANG updated: {khachHangUpdated} rows");
                        }

                        // Update DATPHONG (chỉ cho edit mode, thêm mới đã dùng direct SQL)
                        if (isEditing)
                        {
                            var datPhongRows = qlksDataSet.DATPHONG.Select(null, null, DataViewRowState.Added | DataViewRowState.ModifiedCurrent);
                            if (datPhongRows.Length > 0)
                            {
                                datPhongUpdated = datPhongAdapter.Update(datPhongRows.Cast<QLKSDataSet.DATPHONGRow>().ToArray());
                                Console.WriteLine($"DATPHONG updated: {datPhongUpdated} rows");
                            }
                        }

                        // Update PHONG (chỉ cho edit mode, thêm mới đã dùng direct SQL)
                        if (isEditing)
                        {
                            var phongRows = qlksDataSet.PHONG.Select(null, null, DataViewRowState.Added | DataViewRowState.ModifiedCurrent);
                            if (phongRows.Length > 0)
                            {
                                phongUpdated = phongAdapter.Update(phongRows.Cast<QLKSDataSet.PHONGRow>().ToArray());
                                Console.WriteLine($"PHONG updated: {phongUpdated} rows");
                            }
                        }

                        // Kiểm tra cập nhật thất bại
                        if (khachHangUpdated < 0 || datPhongUpdated < 0 || phongUpdated < 0)
                        {
                            throw new Exception($"Lỗi cập nhật: KHACHHANG={khachHangUpdated}, DATPHONG={datPhongUpdated}, PHONG={phongUpdated}");
                        }

                        // Xác nhận ít nhất một bảng được cập nhật
                        if (khachHangUpdated == 0 && datPhongUpdated == 0 && phongUpdated == 0 && !isEditing)
                        {
                            throw new Exception("Không có bản ghi nào được cập nhật. Vui lòng kiểm tra lại dữ liệu.");
                        }

                        transaction.Complete();
                        qlksDataSet.AcceptChanges();
                    }
                    catch (Exception ex)
                    {
                        qlksDataSet.RejectChanges();
                        throw new Exception($"Lỗi cập nhật dữ liệu: {ex.Message}. Vui lòng thử lại.");
                    }
                }

                // Tải lại dữ liệu sau khi cập nhật thành công (ngoài transaction)
                try
                {
                    ReloadAllData();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Warning: Could not reload data after update: {ex.Message}");
                }

                // Làm mới lại dữ liệu phòng và combobox sau khi cập nhật/thêm mới
                phongAdapter.Fill(qlksDataSet.PHONG);
                LoadComboBoxData();

                MessageBox.Show(isEditing ? "Cập nhật thành công!" : "Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DisplayCheckInData();
                ResetForm();
            }
            catch (Exception ex)
            {
                // Log chi tiết lỗi để debug
                Console.WriteLine($"Error in BtnConfirm_Click: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                
                // Kiểm tra nếu là lỗi concurrency violation
                if (ex.Message.Contains("Concurrency violation") || 
                    ex.Message.Contains("affected 0 of the expected 1 records") ||
                    ex.Message.Contains("Row not found") ||
                    ex.Message.Contains("Update requires a valid UpdateCommand"))
                {
                    // Reload dữ liệu và thử lại
                    try
                    {
                        ReloadAllData();
                        Console.WriteLine("Data reloaded successfully after concurrency error");
                    }
                    catch (Exception reloadEx)
                    {
                        Console.WriteLine($"Warning: Could not reload data: {reloadEx.Message}");
                    }
                    MessageBox.Show("Dữ liệu đã được cập nhật bởi người khác. Vui lòng thử lại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (ex.Message.Contains("Không thể cập nhật") || ex.Message.Contains("Không tìm thấy"))
                {
                    // Lỗi cụ thể từ direct SQL update
                    MessageBox.Show(ex.Message, "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (ex.Message.Contains("Phòng đã được đặt") || ex.Message.Contains("Phòng không tồn tại"))
                {
                    // Lỗi liên quan đến phòng
                    MessageBox.Show(ex.Message, "Lỗi phòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                qlksDataSet.RejectChanges();
            }
        }

        // Phương thức mới để cập nhật record hiện có bằng direct SQL
        private void UpdateExistingRecord()
        {
            using (var connection = new SqlConnection(Properties.Settings.Default.QLKSConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Cập nhật thông tin khách hàng
                        var datPhongRow = qlksDataSet.DATPHONG.FindByMaDatPhong(currentMaDatPhong);
                        if (datPhongRow != null)
                        {
                            string maKH = datPhongRow.MaKH;
                            string currentMaPhong = datPhongRow.MaPhong; // Phòng hiện tại của booking
                            
                            Console.WriteLine($"Updating booking: {currentMaDatPhong}");
                            Console.WriteLine($"Current room: {currentMaPhong}");
                            Console.WriteLine($"Selected room: {cmbSoPhong.SelectedValue}");
                            Console.WriteLine($"Customer: {txtTenKhach.Text}");
                            Console.WriteLine($"Check-in date: {dtpNgayCheckIn.Value}");
                            
                            // Cập nhật KHACHHANG
                            string updateKhachHangSql = @"
                                UPDATE KHACHHANG 
                                SET HoTen = @HoTen, CCCD = @CCCD, SDT = @SDT 
                                WHERE MaKH = @MaKH";
                            
                            using (var cmd = new SqlCommand(updateKhachHangSql, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@HoTen", txtTenKhach.Text);
                                cmd.Parameters.AddWithValue("@CCCD", txtCCCD.Text);
                                cmd.Parameters.AddWithValue("@SDT", txtSDT.Text);
                                cmd.Parameters.AddWithValue("@MaKH", maKH);
                                
                                int khachHangUpdated = cmd.ExecuteNonQuery();
                                Console.WriteLine($"KHACHHANG updated: {khachHangUpdated} rows");
                                
                                if (khachHangUpdated == 0)
                                {
                                    throw new Exception("Không thể cập nhật thông tin khách hàng.");
                                }
                            }

                            // 2. Cập nhật DATPHONG
                            string selectedMaPhong = cmbSoPhong.SelectedValue?.ToString();
                            if (!string.IsNullOrEmpty(selectedMaPhong))
                            {
                                selectedMaPhong = EnsureMaxLength(selectedMaPhong, 10);
                                
                                // Kiểm tra xem phòng có tồn tại và trống không
                                // Cho phép phòng hiện tại đang được sử dụng bởi booking này
                                string checkRoomSql = @"
                                    SELECT COUNT(*) FROM PHONG 
                                    WHERE MaPhong = @MaPhong";
                                
                                using (var checkCmd = new SqlCommand(checkRoomSql, connection, transaction))
                                {
                                    checkCmd.Parameters.AddWithValue("@MaPhong", selectedMaPhong);
                                    int roomExists = (int)checkCmd.ExecuteScalar();
                                    
                                    if (roomExists == 0)
                                    {
                                        throw new Exception("Phòng không tồn tại trong hệ thống.");
                                    }
                                }
                                
                                // Kiểm tra xem phòng có bị đặt bởi booking khác không
                                if (selectedMaPhong != currentMaPhong)
                                {
                                    string checkRoomOccupiedSql = @"
                                        SELECT COUNT(*) FROM DATPHONG 
                                        WHERE MaPhong = @MaPhong AND MaDatPhong != @CurrentMaDatPhong 
                                        AND TrangThai IN ('Đã đặt', 'Đã check-in')";
                                    
                                    using (var checkCmd = new SqlCommand(checkRoomOccupiedSql, connection, transaction))
                                    {
                                        checkCmd.Parameters.AddWithValue("@MaPhong", selectedMaPhong);
                                        checkCmd.Parameters.AddWithValue("@CurrentMaDatPhong", currentMaDatPhong);
                                        int roomOccupied = (int)checkCmd.ExecuteScalar();
                                        
                                        if (roomOccupied > 0)
                                        {
                                            throw new Exception("Phòng đã được đặt bởi khách hàng khác.");
                                        }
                                    }
                                }
                                
                                string updateDatPhongSql = @"
                                    UPDATE DATPHONG 
                                    SET MaPhong = @MaPhong, NgayCheckIn = @NgayCheckIn, NgayCheckOut = @NgayCheckOut 
                                    WHERE MaDatPhong = @MaDatPhong";
                                
                                using (var cmd = new SqlCommand(updateDatPhongSql, connection, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@MaPhong", selectedMaPhong);
                                    cmd.Parameters.AddWithValue("@NgayCheckIn", dtpNgayCheckIn.Value);
                                    // Đảm bảo NgayCheckOut luôn >= NgayCheckIn
                                    DateTime ngayCheckOut = dtpNgayCheckIn.Value.AddDays(1);
                                    cmd.Parameters.AddWithValue("@NgayCheckOut", ngayCheckOut);
                                    cmd.Parameters.AddWithValue("@MaDatPhong", currentMaDatPhong);
                                    
                                    int datPhongUpdated = cmd.ExecuteNonQuery();
                                    Console.WriteLine($"DATPHONG updated: {datPhongUpdated} rows");
                                    
                                    if (datPhongUpdated == 0)
                                    {
                                        throw new Exception("Không thể cập nhật thông tin đặt phòng.");
                                    }
                                }
                                
                                // 3. Cập nhật trạng thái phòng
                                // Nếu chuyển sang phòng khác, cập nhật trạng thái cả 2 phòng
                                if (selectedMaPhong != currentMaPhong)
                                {
                                    // Đặt phòng cũ về trạng thái trống
                                    string updateOldRoomSql = @"
                                        UPDATE PHONG 
                                        SET TrangThai = N'Trống' 
                                        WHERE MaPhong = @MaPhong";
                                    
                                    using (var cmd = new SqlCommand(updateOldRoomSql, connection, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@MaPhong", currentMaPhong);
                                        int oldRoomUpdated = cmd.ExecuteNonQuery();
                                        Console.WriteLine($"Old PHONG updated: {oldRoomUpdated} rows");
                                    }
                                    
                                    // Đặt phòng mới về trạng thái đang sử dụng
                                    string updateNewRoomSql = @"
                                        UPDATE PHONG 
                                        SET TrangThai = N'Đang sử dụng' 
                                        WHERE MaPhong = @MaPhong";
                                    
                                    using (var cmd = new SqlCommand(updateNewRoomSql, connection, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@MaPhong", selectedMaPhong);
                                        int newRoomUpdated = cmd.ExecuteNonQuery();
                                        Console.WriteLine($"New PHONG updated: {newRoomUpdated} rows");
                                    }
                                }
                                else
                                {
                                    // Nếu vẫn giữ nguyên phòng, chỉ cập nhật ngày check-in
                                    Console.WriteLine("Same room selected, no room status update needed");
                                }
                            }

                            transaction.Commit();
                            Console.WriteLine("Update completed successfully");
                        }
                        else
                        {
                            throw new Exception("Không tìm thấy thông tin đặt phòng.");
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception($"Lỗi cập nhật: {ex.Message}");
                    }
                }
            }
        }

        // Phương thức mới để thêm booking bằng direct SQL
        private void AddNewBooking(string maKH, string selectedMaPhong, string maDatPhong = null)
        {
            using (var connection = new SqlConnection(Properties.Settings.Default.QLKSConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Nếu không có maDatPhong được truyền vào, tạo mới
                        if (string.IsNullOrEmpty(maDatPhong))
                        {
                            var rand = new Random();
                            do {
                                // Format: DP + 5 random digits (e.g., DP12345) - max 7 characters
                                maDatPhong = $"DP{rand.Next(10000, 99999)}";
                            } while (qlksDataSet.DATPHONG.Any(dp => dp.MaDatPhong == maDatPhong));
                        }

                        // Thêm mới DATPHONG bằng direct SQL
                        string insertDatPhongSql = @"
                            INSERT INTO DATPHONG (MaDatPhong, MaKH, MaPhong, NgayDat, NgayCheckIn, NgayCheckOut, SoNguoi, TrangThai, GhiChu)
                            VALUES (@MaDatPhong, @MaKH, @MaPhong, @NgayDat, @NgayCheckIn, @NgayCheckOut, @SoNguoi, N'Đã check-in', @GhiChu)";
                        
                        using (var cmd = new SqlCommand(insertDatPhongSql, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@MaDatPhong", maDatPhong);
                            cmd.Parameters.AddWithValue("@MaKH", maKH);
                            cmd.Parameters.AddWithValue("@MaPhong", selectedMaPhong);
                            cmd.Parameters.AddWithValue("@NgayDat", DateTime.Now);
                            cmd.Parameters.AddWithValue("@NgayCheckIn", dtpNgayCheckIn.Value);
                            cmd.Parameters.AddWithValue("@NgayCheckOut", dtpNgayCheckIn.Value.AddDays(1));
                            cmd.Parameters.AddWithValue("@SoNguoi", 1);
                            cmd.Parameters.AddWithValue("@GhiChu", DBNull.Value);
                            
                            int datPhongInserted = cmd.ExecuteNonQuery();
                            Console.WriteLine($"DATPHONG inserted: {datPhongInserted} rows");
                        }

                        // Cập nhật trạng thái phòng
                        string updateRoomSql = @"
                            UPDATE PHONG 
                            SET TrangThai = N'Đang sử dụng' 
                            WHERE MaPhong = @MaPhong";
                        
                        using (var cmd = new SqlCommand(updateRoomSql, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@MaPhong", selectedMaPhong);
                            int roomUpdated = cmd.ExecuteNonQuery();
                            Console.WriteLine($"PHONG updated: {roomUpdated} rows");
                        }

                        transaction.Commit();
                        Console.WriteLine("Add new booking completed successfully");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception($"Lỗi thêm mới booking: {ex.Message}");
                    }
                }
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        // Phương thức mới: Load danh sách đặt phòng chờ check-in
        private void LoadPendingCheckInBookings()
        {
            try
            {
                var pendingBookings = from dp in qlksDataSet.DATPHONG
                                     join kh in qlksDataSet.KHACHHANG on dp.MaKH equals kh.MaKH
                                     join p in qlksDataSet.PHONG on dp.MaPhong equals p.MaPhong
                                     join lp in qlksDataSet.LOAIPHONG on p.MaLoaiPhong equals lp.MaLoaiPhong
                                     where dp.TrangThai == "Chờ Check-in"
                                     select new
                                     {
                                         MaDatPhong = dp.MaDatPhong,
                                         DisplayText = $"{dp.MaDatPhong} - {kh.HoTen} - {p.SoPhong} ({lp.TenLoaiPhong})",
                                         TenKhachHang = kh.HoTen,
                                         CCCD = kh.CCCD,
                                         SDT = kh.SDT,
                                         Email = kh.Email,
                                         LoaiPhong = lp.TenLoaiPhong,
                                         SoPhong = p.SoPhong,
                                         MaPhong = p.MaPhong,
                                         MaLoaiPhong = lp.MaLoaiPhong,
                                         NgayCheckIn = dp.NgayCheckIn,
                                         NgayCheckOut = dp.NgayCheckOut,
                                         SoNguoi = dp.SoNguoi
                                     };

                cmbMaDatPhong.DataSource = pendingBookings.ToList();
                cmbMaDatPhong.DisplayMember = "DisplayText";
                cmbMaDatPhong.ValueMember = "MaDatPhong";
                cmbMaDatPhong.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách đặt phòng chờ check-in: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức mới: Xử lý khi chọn mã đặt phòng
        private void CmbMaDatPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMaDatPhong.SelectedValue != null)
            {
                string selectedMaDatPhong = cmbMaDatPhong.SelectedValue.ToString();
                LoadBookingDetailsForCheckIn(selectedMaDatPhong);
            }
        }

        // Phương thức mới: Load thông tin chi tiết đặt phòng cho check-in
        private void LoadBookingDetailsForCheckIn(string maDatPhong)
        {
            try
            {
                var datPhongRow = qlksDataSet.DATPHONG.FindByMaDatPhong(maDatPhong);
                if (datPhongRow != null && datPhongRow.TrangThai == "Chờ Check-in")
                {
                    var khachHangRow = qlksDataSet.KHACHHANG.FindByMaKH(datPhongRow.MaKH);
                    var phongRow = qlksDataSet.PHONG.FindByMaPhong(datPhongRow.MaPhong);
                    var loaiPhongRow = qlksDataSet.LOAIPHONG.FindByMaLoaiPhong(phongRow.MaLoaiPhong);

                    if (khachHangRow != null && phongRow != null && loaiPhongRow != null)
                    {
                        // Hiển thị thông tin khách hàng
                        txtTenKhach.Text = khachHangRow.HoTen;
                        txtCCCD.Text = khachHangRow.CCCD;
                        txtSDT.Text = khachHangRow.SDT;

                        // Hiển thị thông tin phòng
                        cmbLoaiPhong.SelectedValue = loaiPhongRow.MaLoaiPhong;
                        
                        // Load danh sách phòng cùng loại (bao gồm phòng hiện tại)
                        var availableRooms = qlksDataSet.PHONG
                            .Where(p => p.MaLoaiPhong == loaiPhongRow.MaLoaiPhong && 
                                      (p.TrangThai == "Trống" || p.MaPhong == phongRow.MaPhong))
                            .ToList();
                        
                        cmbSoPhong.DataSource = availableRooms;
                        cmbSoPhong.DisplayMember = "SoPhong";
                        cmbSoPhong.ValueMember = "MaPhong";
                        cmbSoPhong.SelectedValue = phongRow.MaPhong;

                        // Hiển thị ngày check-in và check-out
                        dtpNgayCheckIn.Value = datPhongRow.NgayCheckIn;
                        
                        // Lưu mã đặt phòng hiện tại
                        currentMaDatPhong = maDatPhong;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load thông tin đặt phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Phương thức mới: Xác nhận check-in cho đặt phòng đã có
        private void ConfirmCheckInForExistingBooking()
        {
            if (string.IsNullOrEmpty(currentMaDatPhong))
            {
                MessageBox.Show("Vui lòng chọn đặt phòng từ danh sách.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = new SqlConnection(Properties.Settings.Default.QLKSConnectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // 1. Cập nhật trạng thái đặt phòng thành "Đã check-in"
                            string updateDatPhongSql = @"
                                UPDATE DATPHONG 
                                SET TrangThai = N'Đã check-in', NgayCheckIn = @NgayCheckIn 
                                WHERE MaDatPhong = @MaDatPhong AND TrangThai = N'Chờ Check-in'";
                            
                            using (var cmd = new SqlCommand(updateDatPhongSql, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@NgayCheckIn", dtpNgayCheckIn.Value);
                                cmd.Parameters.AddWithValue("@MaDatPhong", currentMaDatPhong);
                                
                                int rowsAffected = cmd.ExecuteNonQuery();
                                if (rowsAffected == 0)
                                {
                                    throw new Exception("Không thể cập nhật trạng thái đặt phòng. Có thể đặt phòng đã được xử lý.");
                                }
                            }

                            // 2. Cập nhật trạng thái phòng thành "Đang sử dụng"
                            string selectedMaPhong = cmbSoPhong.SelectedValue?.ToString();
                            if (!string.IsNullOrEmpty(selectedMaPhong))
                            {
                                string updatePhongSql = @"
                                    UPDATE PHONG 
                                    SET TrangThai = N'Đang sử dụng' 
                                    WHERE MaPhong = @MaPhong";
                                
                                using (var cmd = new SqlCommand(updatePhongSql, connection, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@MaPhong", selectedMaPhong);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                            
                            // Refresh data
                            ReloadAllData();
                            DisplayCheckInData();
                            
                            MessageBox.Show("Xác nhận check-in thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ResetForm();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw new Exception($"Lỗi khi xác nhận check-in: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xác nhận check-in: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetForm()
        {
            isEditing = false;
            currentMaDatPhong = null;
            lblDetailsTitle.Text = "Thông tin Check-in";
            btnConfirm.Text = "Xác nhận Check-in";

            // Thay đổi từ TextBox sang ComboBox cho mã đặt phòng
            txtMaDatPhong.Visible = false;
            cmbMaDatPhong.Visible = true;
            
            // Show TextBox, hide ComboBox for add new
            txtTenKhach.Visible = true;
            cmbTenKhach.Visible = false;

            // Clear selections and text fields
            txtTenKhach.Clear();
            txtCCCD.Clear();
            txtSDT.Clear();
            dtpNgayCheckIn.Value = DateTime.Now;
            cmbLoaiPhong.SelectedIndex = -1;
            
            // Clear room ComboBox and its data source
            cmbSoPhong.DataSource = null;
            cmbSoPhong.Items.Clear();
            
            // Load danh sách đặt phòng chờ check-in
            LoadPendingCheckInBookings();
        }

        private void ResetFormForDirectCheckIn()
        {
            isEditing = false;
            currentMaDatPhong = null;
            lblDetailsTitle.Text = "Check-in trực tiếp";
            btnConfirm.Text = "Xác nhận Check-in";

            // Hiển thị TextBox cho mã đặt phòng và tạo mã ngẫu nhiên
            txtMaDatPhong.Visible = true;
            cmbMaDatPhong.Visible = false;
            
            // Generate random booking ID (max 7 characters)
            var rand = new Random();
            string newMaDatPhong;
            do {
                // Format: DP + 5 random digits (e.g., DP12345)
                newMaDatPhong = $"DP{rand.Next(10000, 99999)}";
            } while (qlksDataSet.DATPHONG.Any(dp => dp.MaDatPhong == newMaDatPhong));
            
            txtMaDatPhong.Text = newMaDatPhong;
            
            // Show TextBox, hide ComboBox for customer
            txtTenKhach.Visible = true;
            cmbTenKhach.Visible = false;

            // Clear selections and text fields
            txtTenKhach.Clear();
            txtCCCD.Clear();
            txtSDT.Clear();
            dtpNgayCheckIn.Value = DateTime.Now;
            cmbLoaiPhong.SelectedIndex = -1;
            
            // Clear room ComboBox and its data source
            cmbSoPhong.DataSource = null;
            cmbSoPhong.Items.Clear();
        }

        private void ProcessDirectCheckIn()
        {
            // Validation cho check-in trực tiếp
            if (string.IsNullOrWhiteSpace(txtTenKhach.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCCCD.Text) || txtCCCD.Text.Length < 9 || !txtCCCD.Text.All(char.IsDigit))
            {
                MessageBox.Show("CCCD không hợp lệ. Phải có ít nhất 9 chữ số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtSDT.Text) || txtSDT.Text.Length != 10 || !txtSDT.Text.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại không hợp lệ. Phải có 10 chữ số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            // Validation cho ngày check-in
            if (dtpNgayCheckIn.Value < DateTime.Today)
            {
                MessageBox.Show("Ngày check-in không thể là ngày trong quá khứ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbLoaiPhong.SelectedIndex == -1 || cmbLoaiPhong.SelectedValue == null || cmbLoaiPhong.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Vui lòng chọn loại phòng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cmbSoPhong.SelectedIndex == -1 || cmbSoPhong.Items.Count == 0 || cmbSoPhong.SelectedValue == null || cmbSoPhong.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Không có phòng trống cho loại phòng đã chọn hoặc bạn chưa chọn phòng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Thêm khách hàng mới
                var rand = new Random();
                string newMaKH;
                do {
                    newMaKH = EnsureMaxLength($"KH{DateTime.Now:HHmmss}{rand.Next(10,99)}", 10);
                } while (qlksDataSet.KHACHHANG.Any(kh => kh.MaKH == newMaKH));

                var newKhachHangRow = qlksDataSet.KHACHHANG.NewKHACHHANGRow();
                newKhachHangRow.MaKH = newMaKH;
                newKhachHangRow.HoTen = txtTenKhach.Text;
                newKhachHangRow.CCCD = txtCCCD.Text;
                newKhachHangRow.SDT = txtSDT.Text;
                qlksDataSet.KHACHHANG.AddKHACHHANGRow(newKhachHangRow);

                // Cập nhật KHACHHANG xuống DB trước để tránh lỗi khóa ngoại
                khachHangAdapter.Update(qlksDataSet.KHACHHANG.Select(null, null, DataViewRowState.Added));
                qlksDataSet.KHACHHANG.AcceptChanges();

                // Ensure selected room is still available
                var selectedMaPhong = cmbSoPhong.SelectedValue?.ToString();
                if (string.IsNullOrEmpty(selectedMaPhong))
                {
                    MessageBox.Show("Vui lòng chọn phòng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Đảm bảo MaPhong không vượt quá 10 ký tự
                selectedMaPhong = EnsureMaxLength(selectedMaPhong, 10);
                
                var phongRow = qlksDataSet.PHONG.FirstOrDefault(p => p.MaPhong == selectedMaPhong && p.TrangThai == "Trống" && p.RowState != DataRowState.Deleted && p.RowState != DataRowState.Detached);
                if (phongRow == null)
                {
                    MessageBox.Show("Phòng đã được đặt hoặc không còn trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Add new booking with the generated booking ID
                AddNewBooking(newMaKH, selectedMaPhong, txtMaDatPhong.Text);

                // Refresh data
                ReloadAllData();
                DisplayCheckInData();

                MessageBox.Show("Check-in trực tiếp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetFormForDirectCheckIn();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thực hiện check-in trực tiếp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có dữ liệu để xuất không
                if (dgvCheckIn.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Hiển thị dialog chọn nơi lưu file
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV files (*.csv)|*.csv";
                saveDialog.FileName = "Bao_cao_check_in_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToCSV(saveDialog.FileName);
                    MessageBox.Show("Xuất báo cáo CSV thành công!\nFile được lưu tại: " + saveDialog.FileName + 
                        "\n\nExcel có thể mở file CSV trực tiếp để xem dữ liệu.", 
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCSV(string filePath)
        {
            // Đảm bảo file có extension .csv
            if (!filePath.EndsWith(".csv"))
                filePath += ".csv";

            using (StreamWriter writer = new StreamWriter(filePath, false, new UTF8Encoding(true)))
            {
                // Header
                writer.WriteLine("Mã đặt phòng,Tên khách hàng,CCCD,Số điện thoại,Ngày đến,Loại phòng,Số phòng");

                // Dữ liệu
                foreach (DataGridViewRow row in dgvCheckIn.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        var values = new List<string>
                        {
                            EscapeCsvValue(row.Cells["MaDatPhong"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["TenKhachHang"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["CCCD"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["SDT"].Value?.ToString() ?? ""),
                            EscapeCsvValue(FormatDate(row.Cells["NgayDen"].Value)),
                            EscapeCsvValue(row.Cells["LoaiPhong"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["SoPhong"].Value?.ToString() ?? "")
                        };

                        writer.WriteLine(string.Join(",", values));
                    }
                }
            }
        }

        private string EscapeCsvValue(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            
            // Nếu giá trị chứa dấu phẩy, dấu ngoặc kép hoặc xuống dòng, bọc trong dấu ngoặc kép
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
            {
                // Thay thế dấu ngoặc kép bằng hai dấu ngoặc kép
                value = value.Replace("\"", "\"\"");
                return $"\"{value}\"";
            }
            
            return value;
        }

        private string FormatDate(object dateValue)
        {
            if (dateValue == null || dateValue == DBNull.Value)
                return "";
            
            if (dateValue is DateTime date)
            {
                return date.ToString("dd/MM/yyyy");
            }
            
            return dateValue.ToString();
        }
    }
} 