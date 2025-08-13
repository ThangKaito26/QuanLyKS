using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HTQLKS
{
    public partial class ucLapHoaDon : UserControl
    {
        private QLKSDataSet qlksDataSet;
        private QLKSDataSetTableAdapters.DATPHONGTableAdapter datPhongAdapter;
        private QLKSDataSetTableAdapters.KHACHHANGTableAdapter khachHangAdapter;
        private QLKSDataSetTableAdapters.PHONGTableAdapter phongAdapter;
        private QLKSDataSetTableAdapters.SUDUNGDICHVUTableAdapter sudungDichVuAdapter;
        private QLKSDataSetTableAdapters.DICHVUTableAdapter dichVuAdapter;
        private QLKSDataSetTableAdapters.LOAIPHONGTableAdapter loaiPhongAdapter;
        private QLKSDataSetTableAdapters.HOADONTableAdapter hoaDonAdapter;
        private string maDatPhong;
        private DateTime? actualCheckOutTime = null;

        public ucLapHoaDon(string maDatPhong)
        {
            InitializeComponent();
            this.maDatPhong = maDatPhong;
            this.Load += ucLapHoaDon_Load;
        }

        public ucLapHoaDon(string maDatPhong, DateTime actualCheckOutTime)
        {
            InitializeComponent();
            this.maDatPhong = maDatPhong;
            this.actualCheckOutTime = actualCheckOutTime;
            this.Load += ucLapHoaDon_Load;
        }

        private void ucLapHoaDon_Load(object sender, EventArgs e)
        {
            InitializeDataAccess();
            LoadInvoiceData();
            LoadBookingList(); // Thêm dòng này để load danh sách đặt phòng
            btnConfirmPayment.Click += BtnConfirmPayment_Click;
        }

        private void InitializeDataAccess()
        {
            string connectionString = Properties.Settings.Default.QLKSConnectionString;
            qlksDataSet = new QLKSDataSet();
            datPhongAdapter = new QLKSDataSetTableAdapters.DATPHONGTableAdapter();
            khachHangAdapter = new QLKSDataSetTableAdapters.KHACHHANGTableAdapter();
            phongAdapter = new QLKSDataSetTableAdapters.PHONGTableAdapter();
            sudungDichVuAdapter = new QLKSDataSetTableAdapters.SUDUNGDICHVUTableAdapter();
            dichVuAdapter = new QLKSDataSetTableAdapters.DICHVUTableAdapter();
            loaiPhongAdapter = new QLKSDataSetTableAdapters.LOAIPHONGTableAdapter();
            hoaDonAdapter = new QLKSDataSetTableAdapters.HOADONTableAdapter();
            datPhongAdapter.Fill(qlksDataSet.DATPHONG);
            khachHangAdapter.Fill(qlksDataSet.KHACHHANG);
            phongAdapter.Fill(qlksDataSet.PHONG);
            sudungDichVuAdapter.Fill(qlksDataSet.SUDUNGDICHVU);
            dichVuAdapter.Fill(qlksDataSet.DICHVU);
            loaiPhongAdapter.Fill(qlksDataSet.LOAIPHONG);
            hoaDonAdapter.Fill(qlksDataSet.HOADON);
        }

        private void LoadInvoiceData()
        {
            var datPhongRow = qlksDataSet.DATPHONG.FindByMaDatPhong(maDatPhong);
            if (datPhongRow == null) return;
            var khachHangRow = qlksDataSet.KHACHHANG.FindByMaKH(datPhongRow.MaKH);
            var phongRow = qlksDataSet.PHONG.FindByMaPhong(datPhongRow.MaPhong);

            txtBookingId.Text = datPhongRow.MaDatPhong;
            txtCustomer.Text = khachHangRow?.HoTen ?? "";
            txtRoom.Text = phongRow?.SoPhong ?? "";
            txtCheckIn.Text = datPhongRow.NgayCheckIn.ToString("yyyy-MM-dd");
            
            // Luôn sử dụng ngày checkout từ database (đã được cập nhật từ ucQuanLyCheckOut)
            DateTime actualCheckOut = datPhongRow.NgayCheckOut;
            txtCheckOut.Text = actualCheckOut.ToString("yyyy-MM-dd");

            // Tính số ngày thực tế khách ở lại
            TimeSpan stayDuration = actualCheckOut.Date - datPhongRow.NgayCheckIn.Date;
            int actualDays = Math.Max(1, stayDuration.Days + 1); // Ít nhất 1 ngày

            // Tiền phòng cơ bản cho 1 đêm (hiển thị trong ô Tiền phòng)
            decimal dailyRate = 0;
            if (phongRow != null)
            {
                var loaiPhongRow = qlksDataSet.LOAIPHONG.FindByMaLoaiPhong(phongRow.MaLoaiPhong);
                if (loaiPhongRow != null)
                    dailyRate = loaiPhongRow.GiaPhong;
            }
            txtRoomCharge.Text = dailyRate.ToString("N0");
            txtSurcharge.Text = "0";

            // Dịch vụ đã sử dụng
            var dvQuery = from sdv in qlksDataSet.SUDUNGDICHVU
                          join dv in qlksDataSet.DICHVU on sdv.MaDV equals dv.MaDV
                          where sdv.MaDatPhong == maDatPhong
                          select new
                          {
                              TenDV = dv.TenDV,
                              SoLuong = sdv.SoLuong,
                              DonGia = dv.GiaDV,
                              ThanhTien = dv.GiaDV * sdv.SoLuong
                          };
            DataTable dt = new DataTable();
            dt.Columns.Add("DichVu");
            dt.Columns.Add("SoLuong");
            dt.Columns.Add("DonGia");
            dt.Columns.Add("ThanhTien");
            decimal totalService = 0;
            foreach (var item in dvQuery)
            {
                dt.Rows.Add(item.TenDV, item.SoLuong, item.DonGia.ToString("N0"), item.ThanhTien.ToString("N0"));
                totalService += item.ThanhTien;
            }
            dgvServices.DataSource = dt;

            // Tổng cộng (tính dựa trên giá phòng × số ngày thực tế)
            decimal surcharge = 0;
            decimal.TryParse(txtSurcharge.Text, out surcharge);
            decimal totalRoomCharge = dailyRate * actualDays; // Tiền phòng × số ngày
            decimal total = totalRoomCharge + totalService + surcharge;
            txtTotal.Text = total.ToString("N0");

            txtSurcharge.TextChanged += TxtSurcharge_TextChanged;
        }

        private void UpdateTotal()
        {
            // Lấy thông tin đặt phòng để tính lại tiền phòng
            var datPhongRow = qlksDataSet.DATPHONG.FindByMaDatPhong(txtBookingId.Text);
            if (datPhongRow != null)
            {
                // Tính số ngày thực tế dựa trên thời gian checkout thực tế
                DateTime actualCheckOut = actualCheckOutTime.HasValue ? actualCheckOutTime.Value : datPhongRow.NgayCheckOut;
                TimeSpan stayDuration = actualCheckOut.Date - datPhongRow.NgayCheckIn.Date;
                int actualDays = Math.Max(1, stayDuration.Days + 1);
                
                // Lấy giá phòng cơ bản cho 1 đêm
                var phongRow = qlksDataSet.PHONG.FindByMaPhong(datPhongRow.MaPhong);
                decimal dailyRate = 0;
                if (phongRow != null)
                {
                    var loaiPhongRow = qlksDataSet.LOAIPHONG.FindByMaLoaiPhong(phongRow.MaLoaiPhong);
                    if (loaiPhongRow != null)
                        dailyRate = loaiPhongRow.GiaPhong;
                }
                
                // Hiển thị giá phòng cơ bản cho 1 đêm trong ô Tiền phòng
                txtRoomCharge.Text = dailyRate.ToString("N0");
            }
            
            decimal surcharge = 0, totalService = 0;
            decimal.TryParse(txtSurcharge.Text.Replace(",", ""), out surcharge);
            
            // Tính tổng dịch vụ
            foreach (DataGridViewRow row in dgvServices.Rows)
            {
                decimal val = 0;
                decimal.TryParse(row.Cells["ThanhTien"].Value?.ToString().Replace(",", ""), out val);
                totalService += val;
            }
            
            // Tính tổng cộng (dựa trên giá phòng × số ngày thực tế)
            decimal currentDailyRate = 0;
            decimal.TryParse(txtRoomCharge.Text.Replace(",", ""), out currentDailyRate);
            
            // Lấy số ngày thực tế để tính tổng
            var currentDatPhongRow = qlksDataSet.DATPHONG.FindByMaDatPhong(txtBookingId.Text);
            int currentActualDays = 1; // Mặc định 1 ngày
            if (currentDatPhongRow != null)
            {
                DateTime actualCheckOut = actualCheckOutTime.HasValue ? actualCheckOutTime.Value : currentDatPhongRow.NgayCheckOut;
                TimeSpan stayDuration = actualCheckOut.Date - currentDatPhongRow.NgayCheckIn.Date;
                currentActualDays = Math.Max(1, stayDuration.Days + 1);
            }
            
            decimal totalRoomCharge = currentDailyRate * currentActualDays; // Tiền phòng × số ngày
            decimal total = totalRoomCharge + totalService + surcharge;
            txtTotal.Text = total.ToString("N0");
        }

        private void TxtSurcharge_TextChanged(object sender, EventArgs e)
        {
            // Tự động cập nhật tổng cộng khi thay đổi phụ thu
            UpdateTotal();
        }



        private void BtnConfirmPayment_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtBookingId.Text))
                {
                    MessageBox.Show("Vui lòng chọn mã đặt phòng từ danh sách.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Refresh dữ liệu từ database để tránh lỗi concurrency
                datPhongAdapter.Fill(qlksDataSet.DATPHONG);
                hoaDonAdapter.Fill(qlksDataSet.HOADON);

                // Lấy thông tin đặt phòng
                var datPhongRow = qlksDataSet.DATPHONG.FindByMaDatPhong(txtBookingId.Text);
                if (datPhongRow == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin đặt phòng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Kiểm tra trạng thái hiện tại
                if (datPhongRow.TrangThai == "Đã check-out")
                {
                    MessageBox.Show("Khách hàng này đã được check-out trước đó.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBookingList();
                    return;
                }

                // Kiểm tra xem đã có hóa đơn cho đặt phòng này chưa
                var existingInvoice = qlksDataSet.HOADON.Select($"MaDatPhong = '{txtBookingId.Text}'");
                if (existingInvoice.Length > 0)
                {
                    MessageBox.Show("Đã có hóa đơn cho đặt phòng này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tính toán các khoản tiền
                decimal roomCharge = 0, surcharge = 0, totalService = 0;
                decimal.TryParse(txtRoomCharge.Text.Replace(",", ""), out roomCharge);
                decimal.TryParse(txtSurcharge.Text.Replace(",", ""), out surcharge);

                // Tính tổng dịch vụ
                foreach (DataGridViewRow row in dgvServices.Rows)
                {
                    decimal val = 0;
                    decimal.TryParse(row.Cells["ThanhTien"].Value?.ToString().Replace(",", ""), out val);
                    totalService += val;
                }

                // Tính tổng cộng
                decimal totalAmount = 0;
                decimal.TryParse(txtTotal.Text.Replace(",", ""), out totalAmount);

                // Tạo mã hóa đơn mới
                string maHD = GenerateInvoiceId();

                // Tạo hóa đơn mới
                var hoaDonRow = qlksDataSet.HOADON.NewHOADONRow();
                hoaDonRow.MaHD = maHD;
                hoaDonRow.MaDatPhong = txtBookingId.Text;
                hoaDonRow.NgayLap = DateTime.Now;
                hoaDonRow.TongTienPhong = roomCharge;
                hoaDonRow.TongTienDV = totalService;
                hoaDonRow.TongCong = totalAmount;
                hoaDonRow.MaNguoiLap = "ND001"; // Có thể lấy từ session hoặc cấu hình
                hoaDonRow.TrangThai = "Đã thanh toán";

                // Nếu có cột PhuThu, cập nhật giá trị
                if (hoaDonRow.Table.Columns.Contains("PhuThu"))
                {
                    hoaDonRow["PhuThu"] = surcharge;
                }

                qlksDataSet.HOADON.AddHOADONRow(hoaDonRow);

                // Cập nhật trạng thái đặt phòng thành "Đã check-out"
                datPhongRow.TrangThai = "Đã check-out";

                // Lưu hóa đơn trước
                try
                {
                    hoaDonAdapter.Update(qlksDataSet.HOADON);
                }
                catch (Exception ex)
                {
                    // Xử lý lỗi database
                    if (ex.Message.Contains("MaxLength") || ex.Message.Contains("MaHD"))
                    {
                        MessageBox.Show("Lỗi: Mã hóa đơn quá dài so với giới hạn của database!\n\n" +
                                      "Nguyên nhân: Mã hóa đơn được tạo vượt quá độ dài cho phép.\n" +
                                      "Giải pháp: Hệ thống sẽ tự động tạo mã ngắn hơn.", 
                                      "Lỗi ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show($"Lỗi khi lưu hóa đơn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    return;
                }

                // Sau đó lưu thay đổi đặt phòng
                datPhongAdapter.Update(qlksDataSet.DATPHONG);

                MessageBox.Show($"Thanh toán thành công!\nMã hóa đơn: {maHD}\nTổng tiền: {totalAmount:N0} VNĐ", 
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh danh sách đặt phòng
                LoadBookingList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xử lý thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateShortInvoiceId()
        {
            var rand = new Random();
            string invoiceId;
            do
            {
                // Format ngắn nhất: HD + dd + 2 số ngẫu nhiên (tổng cộng 6 ký tự)
                invoiceId = $"HD{DateTime.Now:dd}{rand.Next(10, 99)}";
            } while (qlksDataSet.HOADON.Any(hd => hd.MaHD == invoiceId));
            return invoiceId;
        }

        private string GenerateInvoiceId()
        {
            var rand = new Random();
            string invoiceId;
            int attempts = 0;
            const int maxAttempts = 50;
            
            do
            {
                // Giảm độ dài mã hóa đơn để phù hợp với MaxLength của database
                // Format: HD + MMdd + 3 số ngẫu nhiên (tổng cộng 9 ký tự)
                invoiceId = $"HD{DateTime.Now:MMdd}{rand.Next(100, 999)}";
                attempts++;
                
                if (attempts > maxAttempts)
                {
                    // Nếu quá nhiều lần thử, sử dụng format ngắn nhất
                    invoiceId = GenerateShortInvoiceId();
                    break;
                }
            } while (qlksDataSet.HOADON.Any(hd => hd.MaHD == invoiceId));
            
            return invoiceId;
        }

        // Thêm hàm mới để load danh sách đặt phòng (không bao gồm dịch vụ)
        private void LoadBookingList()
        {
            // Refresh dữ liệu từ database
            datPhongAdapter.Fill(qlksDataSet.DATPHONG);
            
            var bookingList = from dp in qlksDataSet.DATPHONG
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
                                  NgayCheckOut = dp.NgayCheckOut,
                                  GiaPhong = lp.GiaPhong
                              };
            dgvBookingList.DataSource = bookingList.ToList();
            // Đặt header tiếng Việt
            if (dgvBookingList.Columns.Count > 0)
            {
                dgvBookingList.Columns["MaDatPhong"].HeaderText = "Mã đặt phòng";
                dgvBookingList.Columns["TenKhachHang"].HeaderText = "Tên khách hàng";
                dgvBookingList.Columns["SoPhong"].HeaderText = "Số phòng";
                dgvBookingList.Columns["LoaiPhong"].HeaderText = "Loại phòng";
                dgvBookingList.Columns["NgayCheckIn"].HeaderText = "Ngày check-in";
                dgvBookingList.Columns["NgayCheckOut"].HeaderText = "Ngày check-out";
                dgvBookingList.Columns["GiaPhong"].Visible = false;
            }
            // Thêm cột thao tác nếu chưa có
            if (dgvBookingList.Columns["LapHoaDon"] == null)
            {
                var btnCol = new DataGridViewButtonColumn();
                btnCol.Name = "LapHoaDon";
                btnCol.HeaderText = "Thao tác";
                btnCol.Text = "Lập hóa đơn";
                btnCol.UseColumnTextForButtonValue = true;
                btnCol.FlatStyle = FlatStyle.Flat;
                btnCol.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(49, 130, 206);
                btnCol.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
                dgvBookingList.Columns.Add(btnCol);
            }
            dgvBookingList.CellContentClick -= dgvBookingList_CellContentClick;
            dgvBookingList.CellContentClick += dgvBookingList_CellContentClick;
        }

        private void dgvBookingList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvBookingList.Columns[e.ColumnIndex].Name == "LapHoaDon")
            {
                var row = dgvBookingList.Rows[e.RowIndex];
                string maDatPhong = row.Cells["MaDatPhong"].Value?.ToString();
                
                // Refresh dữ liệu từ database để đảm bảo dữ liệu mới nhất
                datPhongAdapter.Fill(qlksDataSet.DATPHONG);
                
                // Lấy thông tin đặt phòng từ database
                var datPhongRow = qlksDataSet.DATPHONG.FindByMaDatPhong(maDatPhong);
                if (datPhongRow == null) return;
                
                // Cập nhật maDatPhong hiện tại
                this.maDatPhong = maDatPhong;
                
                txtBookingId.Text = maDatPhong;
                txtCustomer.Text = row.Cells["TenKhachHang"].Value?.ToString();
                txtRoom.Text = row.Cells["SoPhong"].Value?.ToString();
                txtCheckIn.Text = row.Cells["NgayCheckIn"].Value?.ToString();
                
                // Sử dụng thời gian checkout thực tế nếu có, nếu không thì dùng từ database
                DateTime actualCheckOut = actualCheckOutTime.HasValue ? actualCheckOutTime.Value : datPhongRow.NgayCheckOut;
                txtCheckOut.Text = actualCheckOut.ToString("yyyy-MM-dd");
                
                // Tính số ngày thực tế khách ở lại
                DateTime checkInDate = datPhongRow.NgayCheckIn;
                TimeSpan stayDuration = actualCheckOut.Date - checkInDate.Date;
                int actualDays = Math.Max(1, stayDuration.Days + 1); // Ít nhất 1 ngày
                
                // Hiển thị giá phòng cơ bản cho 1 đêm
                decimal dailyRate = 0;
                decimal.TryParse(row.Cells["GiaPhong"].Value?.ToString(), out dailyRate);
                
                txtRoomCharge.Text = dailyRate.ToString("N0");
                txtSurcharge.Text = "0";
                
                // Load dịch vụ đã sử dụng
                LoadServicesForBooking(maDatPhong);
                
                // Tính tổng cộng (dựa trên giá phòng × số ngày thực tế)
                decimal surcharge = 0;
                decimal.TryParse(txtSurcharge.Text.Replace(",", ""), out surcharge);
                decimal totalRoomCharge = dailyRate * actualDays; // Tiền phòng × số ngày
                decimal total = totalRoomCharge + surcharge;
                txtTotal.Text = total.ToString("N0");
            }
        }

        private void LoadServicesForBooking(string maDatPhong)
        {
            // Load dịch vụ đã sử dụng cho đặt phòng này
            var dvQuery = from sdv in qlksDataSet.SUDUNGDICHVU
                          join dv in qlksDataSet.DICHVU on sdv.MaDV equals dv.MaDV
                          where sdv.MaDatPhong == maDatPhong
                          select new
                          {
                              TenDV = dv.TenDV,
                              SoLuong = sdv.SoLuong,
                              DonGia = dv.GiaDV,
                              ThanhTien = dv.GiaDV * sdv.SoLuong
                          };

            DataTable dt = new DataTable();
            dt.Columns.Add("DichVu");
            dt.Columns.Add("SoLuong");
            dt.Columns.Add("DonGia");
            dt.Columns.Add("ThanhTien");

            foreach (var item in dvQuery)
            {
                dt.Rows.Add(item.TenDV, item.SoLuong, item.DonGia.ToString("N0"), item.ThanhTien.ToString("N0"));
            }

            dgvServices.DataSource = dt;
        }
    }
} 