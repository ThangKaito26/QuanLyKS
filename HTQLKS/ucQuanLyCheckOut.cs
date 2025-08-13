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
using System.Windows.Forms;

namespace HTQLKS
{
    public partial class ucQuanLyCheckOut : UserControl
    {
        private QLKSDataSet qlksDataSet;
        private QLKSDataSetTableAdapters.DATPHONGTableAdapter datPhongAdapter;
        private QLKSDataSetTableAdapters.KHACHHANGTableAdapter khachHangAdapter;
        private QLKSDataSetTableAdapters.PHONGTableAdapter phongAdapter;
        private QLKSDataSetTableAdapters.LOAIPHONGTableAdapter loaiPhongAdapter;
        private BindingSource bindingSource = new BindingSource();
        // Xóa biến không dùng nữa
        // private string currentMaDatPhong = null;

        public ucQuanLyCheckOut()
        {
            InitializeComponent();
            this.Load += ucQuanLyCheckOut_Load;
        }

        private void ucQuanLyCheckOut_Load(object sender, EventArgs e)
        {
            InitializeDataAccess();
            LoadData();
            ConfigureGridView();
            LoadComboBoxData();
            SetupEventHandlers();
            dtpCheckOut.Format = DateTimePickerFormat.Custom;
            dtpCheckOut.CustomFormat = "dd/MM/yyyy";
            dtpCheckOut.Value = DateTime.Now;
            
            // Thêm tooltip cho DateTimePicker để hướng dẫn người dùng
            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(dtpCheckOut, 
                "Lưu ý:\n" +
                "- Ngày checkout phải sau ngày check-in\n" +
                "- Ngày checkout không được quá xa trong quá khứ\n" +
                "- Ngày checkout không được quá xa trong tương lai (tối đa 30 ngày)\n" +
                "- Ngày checkout phải hợp lệ theo lịch");
            
            Filters_Changed(null, null); // Gọi hàm lọc khi load xong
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
        }

        private void LoadData()
        {
            try
            {
                datPhongAdapter.Fill(qlksDataSet.DATPHONG);
                khachHangAdapter.Fill(qlksDataSet.KHACHHANG);
                phongAdapter.Fill(qlksDataSet.PHONG);
                loaiPhongAdapter.Fill(qlksDataSet.LOAIPHONG);
                DisplayCheckOutData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load data from the database. Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayCheckOutData()
        {
            // Chỉ hiển thị các phòng đã check-in, chưa check-out
            var checkOutData = from dp in qlksDataSet.DATPHONG
                               join kh in qlksDataSet.KHACHHANG on dp.MaKH equals kh.MaKH
                               join p in qlksDataSet.PHONG on dp.MaPhong equals p.MaPhong
                               join lp in qlksDataSet.LOAIPHONG on p.MaLoaiPhong equals lp.MaLoaiPhong
                               where dp.TrangThai == "Đã check-in"
                               select new
                               {
                                   MaDatPhong = dp.MaDatPhong,
                                   TenKhachHang = kh.HoTen,
                                   SoPhong = p.SoPhong,
                                   LoaiPhong = lp.TenLoaiPhong,
                                   NgayCheckIn = dp.NgayCheckIn,
                                   NgayCheckOut = dp.NgayCheckOut
                               };
            bindingSource.DataSource = checkOutData.ToList();
            dgvCheckOut.DataSource = bindingSource;
        }

        private void ConfigureGridView()
        {
            dgvCheckOut.Columns["MaDatPhong"].HeaderText = "Mã đặt phòng";
            dgvCheckOut.Columns["TenKhachHang"].HeaderText = "Tên khách hàng";
            dgvCheckOut.Columns["SoPhong"].HeaderText = "Số phòng";
            dgvCheckOut.Columns["LoaiPhong"].HeaderText = "Loại phòng";
            dgvCheckOut.Columns["NgayCheckIn"].HeaderText = "Ngày check-in";
            dgvCheckOut.Columns["NgayCheckOut"].HeaderText = "Ngày check-out";

            DataGridViewButtonColumn checkOutButton = new DataGridViewButtonColumn
            {
                Name = "CheckOut",
                Text = "Check-out",
                UseColumnTextForButtonValue = true,
                HeaderText = "Thao tác",
                FlatStyle = FlatStyle.Flat,
                DefaultCellStyle = { BackColor = Color.FromArgb(49, 130, 206), ForeColor = Color.White }
            };
            dgvCheckOut.Columns.Add(checkOutButton);
        }

        private void LoadComboBoxData()
        {
            // Lọc loại phòng (join sang LOAIPHONG để lấy tên)
            var roomTypesFilter = qlksDataSet.LOAIPHONG
                .Select(lp => lp.TenLoaiPhong)
                .Distinct()
                .ToList();
            roomTypesFilter.Insert(0, "Tất cả loại phòng");
            cmbFilterLoaiPhong.DataSource = roomTypesFilter;
            cmbFilterLoaiPhong.SelectedIndex = 0;

            // Lọc số phòng
            var roomNumbersFilter = qlksDataSet.PHONG
                .Select(p => p.SoPhong)
                .Distinct()
                .ToList();
            roomNumbersFilter.Insert(0, "Tất cả số phòng");
            cmbFilterSoPhong.DataSource = roomNumbersFilter;
            cmbFilterSoPhong.SelectedIndex = 0;
        }

        private void SetupEventHandlers()
        {
            dgvCheckOut.CellContentClick += DgvCheckOut_CellContentClick;
            btnXacNhan.Click += BtnXacNhan_Click;
            btnHuy.Click += BtnHuy_Click;
            btnExport.Click += BtnExport_Click;
            cmbFilterLoaiPhong.SelectedIndexChanged += Filters_Changed;
            cmbFilterSoPhong.SelectedIndexChanged += Filters_Changed;
        }

        private void Filters_Changed(object sender, EventArgs e)
        {
            var query = from dp in qlksDataSet.DATPHONG
                        join kh in qlksDataSet.KHACHHANG on dp.MaKH equals kh.MaKH
                        join p in qlksDataSet.PHONG on dp.MaPhong equals p.MaPhong
                        join lp in qlksDataSet.LOAIPHONG on p.MaLoaiPhong equals lp.MaLoaiPhong
                        where dp.TrangThai == "Đã check-in"
                        select new
                        {
                            MaDatPhong = dp.MaDatPhong,
                            TenKhachHang = kh.HoTen,
                            SoPhong = p.SoPhong,
                            LoaiPhong = lp.TenLoaiPhong,
                            NgayCheckIn = dp.NgayCheckIn,
                            NgayCheckOut = dp.NgayCheckOut
                        };

            // Lọc loại phòng
            if (cmbFilterLoaiPhong.SelectedIndex > 0)
            {
                string selectedType = cmbFilterLoaiPhong.SelectedItem.ToString();
                query = query.Where(r => r.LoaiPhong == selectedType);
            }

            // Lọc số phòng
            if (cmbFilterSoPhong.SelectedIndex > 0)
            {
                string selectedRoom = cmbFilterSoPhong.SelectedItem.ToString();
                query = query.Where(r => r.SoPhong == selectedRoom);
            }

            bindingSource.DataSource = query.ToList();
            dgvCheckOut.DataSource = bindingSource;
        }

        private void DgvCheckOut_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            
            try
            {
                // Khi click vào dòng, hiển thị thông tin lên form
                string maDatPhong = dgvCheckOut.Rows[e.RowIndex].Cells["MaDatPhong"].Value?.ToString();
                if (string.IsNullOrEmpty(maDatPhong)) return;
                
                txtMaDatPhong.Text = maDatPhong;
                
                // Lấy thông tin đặt phòng để hiển thị ngày checkout mặc định
                var datPhongRow = qlksDataSet.DATPHONG.FindByMaDatPhong(maDatPhong);
                if (datPhongRow != null)
                {
                    // Sử dụng ngày checkout từ database nếu có, nếu không thì dùng ngày hiện tại
                    DateTime defaultCheckOut = datPhongRow.NgayCheckOut;
                    if (defaultCheckOut <= datPhongRow.NgayCheckIn)
                    {
                        // Nếu ngày checkout <= ngày check-in, sử dụng ngày hiện tại
                        defaultCheckOut = DateTime.Now;
                    }
                    
                    // Đảm bảo ngày checkout không quá xa trong quá khứ
                    if (defaultCheckOut.Date < DateTime.Now.AddDays(-1).Date)
                    {
                        defaultCheckOut = DateTime.Now;
                    }
                    
                    dtpCheckOut.Value = defaultCheckOut;
                }
                else
                {
                    // Sử dụng thời gian thực tại nếu không tìm thấy thông tin
                    dtpCheckOut.Value = DateTime.Now;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi khi chọn đặt phòng: {ex.Message}");
                MessageBox.Show($"Lỗi khi chọn đặt phòng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateCheckOutDate(DateTime checkInDate, DateTime checkOutDate)
        {
            // Ngày checkout phải sau ngày check-in
            if (checkOutDate.Date < checkInDate.Date)
            {
                return false;
            }

            // Ngày checkout không thể trong quá khứ xa (trước hôm qua)
            if (checkOutDate.Date < DateTime.Now.AddDays(-1).Date)
            {
                return false;
            }

            // Ngày checkout không thể trong tương lai quá xa (giới hạn 30 ngày)
            if (checkOutDate.Date > DateTime.Now.AddDays(30).Date)
            {
                return false;
            }

            // Ngày checkout phải là ngày hợp lệ
            if (checkOutDate.Year < 2020 || checkOutDate.Year > 2030)
            {
                return false;
            }

            return true;
        }

        private void BtnXacNhan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDatPhong.Text))
            {
                MessageBox.Show("Vui lòng chọn mã đặt phòng từ danh sách.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            string maDatPhong = txtMaDatPhong.Text;
            DateTime actualCheckOutTime = dtpCheckOut.Value;
            
            try
            {
                // Lấy thông tin đặt phòng từ database
                var datPhongRow = qlksDataSet.DATPHONG.FindByMaDatPhong(maDatPhong);
                if (datPhongRow == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin đặt phòng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Kiểm tra ràng buộc ngày checkout
                DateTime checkInDate = datPhongRow.NgayCheckIn;
                
                // Sử dụng hàm validation
                if (!ValidateCheckOutDate(checkInDate, actualCheckOutTime))
                {
                    MessageBox.Show("Ngày checkout không hợp lệ!\n\n" +
                                  "Vui lòng kiểm tra:\n" +
                                  "- Ngày checkout phải sau ngày check-in\n" +
                                  "- Ngày checkout không được quá xa trong quá khứ\n" +
                                  "- Ngày checkout không được quá xa trong tương lai (tối đa 30 ngày)\n" +
                                  "- Ngày checkout phải hợp lệ theo lịch", 
                                  "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Refresh dữ liệu từ database để tránh lỗi concurrency
                try
                {
                    datPhongAdapter.Fill(qlksDataSet.DATPHONG);
                    datPhongRow = qlksDataSet.DATPHONG.FindByMaDatPhong(maDatPhong);
                    if (datPhongRow == null)
                    {
                        MessageBox.Show("Không tìm thấy thông tin đặt phòng sau khi refresh.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi refresh dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Cập nhật ngày checkout thực tế vào database
                try
                {
                    // Cập nhật ngày checkout thực tế
                    datPhongRow.NgayCheckOut = actualCheckOutTime;
                    
                    // Lưu thay đổi vào database
                    datPhongAdapter.Update(qlksDataSet.DATPHONG);
                    
                    MessageBox.Show("Đã cập nhật ngày checkout thực tế thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    // Xử lý lỗi constraint violation với thông báo thân thiện
                    string userMessage = GetUserFriendlyErrorMessage(ex);
                    MessageBox.Show(userMessage, "Lỗi ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Chuyển sang form lập hóa đơn
                var parent = this.Parent;
                if (parent != null && !string.IsNullOrWhiteSpace(maDatPhong))
                {
                    // Đổi màu menu bên trái khi chuyển sang lập hóa đơn
                    var form = this.FindForm() as Form1;
                    if (form != null)
                    {
                        form.SetActiveButton(form.btnLapHoaDon);
                    }
                    parent.Controls.Clear();
                    // Truyền thông tin checkout thực tế sang lập hóa đơn
                    var uc = new ucLapHoaDon(maDatPhong, actualCheckOutTime);
                    uc.Dock = DockStyle.Fill;
                    parent.Controls.Add(uc);
                    parent.Refresh();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi khi xử lý check-out: {ex.Message}");
                MessageBox.Show($"Lỗi khi xử lý check-out: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            txtMaDatPhong.Clear();
            dtpCheckOut.Value = DateTime.Now;
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có dữ liệu để xuất không
                if (dgvCheckOut.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Hiển thị dialog chọn nơi lưu file
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV files (*.csv)|*.csv";
                saveDialog.FileName = "Bao_cao_check_out_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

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
                writer.WriteLine("Mã đặt phòng,Tên khách hàng,Số phòng,Loại phòng,Ngày check-in,Ngày check-out");

                // Dữ liệu
                foreach (DataGridViewRow row in dgvCheckOut.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        var values = new List<string>
                        {
                            EscapeCsvValue(row.Cells["MaDatPhong"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["TenKhachHang"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["SoPhong"].Value?.ToString() ?? ""),
                            EscapeCsvValue(row.Cells["LoaiPhong"].Value?.ToString() ?? ""),
                            EscapeCsvValue(FormatDate(row.Cells["NgayCheckIn"].Value)),
                            EscapeCsvValue(FormatDate(row.Cells["NgayCheckOut"].Value))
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

        private string GetUserFriendlyErrorMessage(Exception ex)
        {
            string message = ex.Message;
            
            // Xử lý các lỗi constraint cụ thể
            if (message.Contains("CK_DATPHONG_NgayCheckOut"))
            {
                return "Ngày checkout vi phạm quy tắc của hệ thống!\n\n" +
                       "Nguyên nhân có thể:\n" +
                       "• Ngày checkout trước ngày check-in\n" +
                       "• Ngày checkout quá xa trong quá khứ\n" +
                       "• Ngày checkout quá xa trong tương lai\n" +
                       "• Ngày checkout không hợp lệ theo lịch\n\n" +
                       "Vui lòng chọn ngày checkout hợp lệ.";
            }
            
            if (message.Contains("CHECK constraint"))
            {
                return "Dữ liệu không đáp ứng yêu cầu của hệ thống!\n\n" +
                       "Vui lòng kiểm tra lại thông tin nhập vào.";
            }
            
            if (message.Contains("FOREIGN KEY constraint"))
            {
                return "Thông tin tham chiếu không hợp lệ!\n\n" +
                       "Vui lòng kiểm tra lại mã đặt phòng.";
            }
            
            if (message.Contains("UNIQUE constraint"))
            {
                return "Thông tin đã tồn tại trong hệ thống!\n\n" +
                       "Vui lòng kiểm tra lại dữ liệu.";
            }
            
            // Trả về lỗi gốc nếu không phải lỗi constraint
            return message;
        }
    }
} 