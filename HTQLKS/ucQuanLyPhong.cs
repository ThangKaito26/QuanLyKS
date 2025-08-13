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
    public partial class ucQuanLyPhong : UserControl
    {
        // Bảng dữ liệu phục vụ quản lý phòng, loại phòng, hình ảnh và đặt phòng
        private QLKSDataSet.PHONGDataTable phongTable;
        private QLKSDataSet.LOAIPHONGDataTable loaiPhongTable;
        private QLKSDataSet.HINHANH_PHONGDataTable hinhAnhPhongTable;
        private QLKSDataSet.DATPHONGDataTable datPhongTable;
        // Bộ adapter tương ứng để thao tác dữ liệu
        private QLKSDataSetTableAdapters.PHONGTableAdapter phongAdapter;
        private QLKSDataSetTableAdapters.LOAIPHONGTableAdapter loaiPhongAdapter;
        private QLKSDataSetTableAdapters.HINHANH_PHONGTableAdapter hinhAnhPhongAdapter;
        private QLKSDataSetTableAdapters.DATPHONGTableAdapter datPhongAdapter;

        // Khởi tạo control quản lý phòng
        public ucQuanLyPhong()
        {
            InitializeComponent();
        }

        // Chu trình nạp control: chuẩn bị adapter, tải dữ liệu, cập nhật thống kê, thiết lập bộ lọc và hiển thị dạng lưới
        private void ucQuanLyPhong_Load(object sender, EventArgs e)
        {
            InitializeAdapters();
            LoadData();
            UpdateStats();
            SetupFilters();
            DisplayRoomsAsGrid(); // Default view
        }

        // Tạo SqlConnection dùng chung cho các adapter
        private void InitializeAdapters()
        {
            string connectionString = Properties.Settings.Default.QLKSConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            phongAdapter = new QLKSDataSetTableAdapters.PHONGTableAdapter { Connection = connection };
            loaiPhongAdapter = new QLKSDataSetTableAdapters.LOAIPHONGTableAdapter { Connection = connection };
            hinhAnhPhongAdapter = new QLKSDataSetTableAdapters.HINHANH_PHONGTableAdapter { Connection = connection };
            datPhongAdapter = new QLKSDataSetTableAdapters.DATPHONGTableAdapter { Connection = connection };
        }

        // Nạp bảng dữ liệu vào DataSet nội bộ
        private void LoadData()
        {
            phongTable = qLKSDataSet.PHONG;
            loaiPhongTable = qLKSDataSet.LOAIPHONG;
            hinhAnhPhongTable = qLKSDataSet.HINHANH_PHONG;
            datPhongTable = qLKSDataSet.DATPHONG;

            try
            {
                phongAdapter.Fill(phongTable);
                loaiPhongAdapter.Fill(loaiPhongTable);
                hinhAnhPhongAdapter.Fill(hinhAnhPhongTable);
                datPhongAdapter.Fill(datPhongTable);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu từ cơ sở dữ liệu: " + ex.Message, "Lỗi database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        // Tính toán và hiển thị số liệu thống kê phòng
        private void UpdateStats()
        {
            lblTotalRooms.Text = phongTable.Count.ToString();
            lblAvailableRooms.Text = phongTable.AsEnumerable().Count(row => row.Field<string>("TrangThai") == "Trống").ToString();
            lblOccupiedRooms.Text = phongTable.AsEnumerable().Count(row => row.Field<string>("TrangThai") == "Đang sử dụng").ToString();
            lblMaintenance.Text = phongTable.AsEnumerable().Count(row => row.Field<string>("TrangThai") == "Bảo trì").ToString();
            lblCleaning.Text = phongTable.AsEnumerable().Count(row => row.Field<string>("TrangThai") == "Đang dọn").ToString();
            
            // Tính số phòng đã đặt từ bảng DATPHONG
            var bookedRooms = datPhongTable.AsEnumerable()
                .Where(dp => dp.Field<string>("TrangThai") == "Đã đặt" || dp.Field<string>("TrangThai") == "Chờ Check-in")
                .Select(dp => dp.Field<string>("MaPhong"))
                .Distinct()
                .Count();
            lblBookedRooms.Text = bookedRooms.ToString();
        }

        // Thiết lập danh sách bộ lọc (tầng, loại phòng, trạng thái) và gán sự kiện thay đổi
        private void SetupFilters()
        {
            // Floor Filter
            var floors = phongTable.AsEnumerable().Select(row => row.Field<int>("Tang")).Distinct().OrderBy(f => f).ToList();
            cmbFloor.Items.Add("Tất cả tầng");
            foreach (var floor in floors)
            {
                cmbFloor.Items.Add($"Tầng {floor}");
            }
            cmbFloor.SelectedIndex = 0;

            // Type Filter
            var types = loaiPhongTable.AsEnumerable().Select(row => row.Field<string>("TenLoaiPhong")).Distinct().ToList();
            cmbType.Items.Add("Tất cả loại");
            cmbType.Items.AddRange(types.ToArray());
            cmbType.SelectedIndex = 0;

            // Status Filter
            var statuses = phongTable.AsEnumerable().Select(row => row.Field<string>("TrangThai")).Distinct().ToList();
            statuses.Add("Đã đặt"); // Thêm trạng thái "Đã đặt"
            cmbStatus.Items.Add("Tất cả trạng thái");
            cmbStatus.Items.AddRange(statuses.ToArray());
            cmbStatus.SelectedIndex = 0;

            // Event Handlers
            txtSearch.TextChanged += (s, e) => FilterAndDisplayRooms();
            cmbFloor.SelectedIndexChanged += (s, e) => FilterAndDisplayRooms();
            cmbType.SelectedIndexChanged += (s, e) => FilterAndDisplayRooms();
            cmbStatus.SelectedIndexChanged += (s, e) => FilterAndDisplayRooms();
            btnAddRoom.Click += BtnAddRoom_Click;
            btnViewGrid.Click += (s, e) => {
                DisplayRoomsAsGrid();
                dataGridViewRooms.Visible = false;
                flowLayoutPanelRooms.Visible = true;
            };
            btnViewList.Click += (s, e) => {
                DisplayRoomsAsList();
                flowLayoutPanelRooms.Visible = false;
                dataGridViewRooms.Visible = true;
            };
        }

        // Khi thay đổi điều kiện lọc, hiển thị lại theo chế độ hiện tại (grid/list)
        private void FilterAndDisplayRooms()
        {
            var filteredData = GetFilteredRoomData();
            if (dataGridViewRooms.Visible)
            {
                DisplayRoomsAsList(filteredData);
            }
            else
            {
                DisplayRoomsAsGrid(filteredData);
            }
        }

        // Lọc dữ liệu phòng theo từ khóa, tầng, loại phòng và trạng thái (bao gồm trạng thái Đã đặt)
        private EnumerableRowCollection<QLKSDataSet.PHONGRow> GetFilteredRoomData()
        {
            var query = phongTable.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                string searchText = txtSearch.Text.ToLower();
                query = query.Where(r => r.Field<string>("SoPhong").ToLower().Contains(searchText));
            }

            if (cmbFloor.SelectedIndex > 0)
            {
                int selectedFloor = int.Parse(cmbFloor.SelectedItem.ToString().Replace("Tầng ", ""));
                query = query.Where(r => r.Field<int>("Tang") == selectedFloor);
            }
            
            if (cmbType.SelectedIndex > 0)
            {
                string selectedType = cmbType.SelectedItem.ToString();
                var maLoaiPhongList = loaiPhongTable.AsEnumerable()
                                      .Where(lp => lp.Field<string>("TenLoaiPhong") == selectedType)
                                      .Select(lp => lp.Field<string>("MaLoaiPhong"));
                query = query.Where(r => maLoaiPhongList.Contains(r.Field<string>("MaLoaiPhong")));
            }

            if (cmbStatus.SelectedIndex > 0)
            {
                string selectedStatus = cmbStatus.SelectedItem.ToString();
                if (selectedStatus == "Đã đặt")
                {
                    // Lọc phòng đã đặt từ bảng DATPHONG
                    var bookedRoomIds = datPhongTable.AsEnumerable()
                        .Where(dp => dp.Field<string>("TrangThai") == "Đã đặt" || dp.Field<string>("TrangThai") == "Chờ Check-in")
                        .Select(dp => dp.Field<string>("MaPhong"))
                        .Distinct();
                    query = query.Where(r => bookedRoomIds.Contains(r.Field<string>("MaPhong")));
                }
                else
                {
                    query = query.Where(r => r.Field<string>("TrangThai") == selectedStatus);
                }
            }

            return query;
        }


        // Hiển thị phòng theo dạng thẻ (grid), kèm hình ảnh, tiện nghi và các nút thao tác
        private void DisplayRoomsAsGrid(EnumerableRowCollection<QLKSDataSet.PHONGRow> rooms = null)
        {
            flowLayoutPanelRooms.Controls.Clear();
            var roomsToDisplay = rooms ?? GetFilteredRoomData();

            foreach (var roomRow in roomsToDisplay)
            {
                var loaiPhongRow = loaiPhongTable.FindByMaLoaiPhong(roomRow.MaLoaiPhong);
                Panel roomCard = CreateRoomCard(roomRow, loaiPhongRow);
                flowLayoutPanelRooms.Controls.Add(roomCard);
            }
        }
        
        // Hiển thị phòng theo danh sách (DataGridView)
        private void DisplayRoomsAsList(EnumerableRowCollection<QLKSDataSet.PHONGRow> rooms = null)
        {
            var roomsToDisplay = rooms ?? GetFilteredRoomData();

            var listData = from phong in roomsToDisplay
                           join loaiPhong in loaiPhongTable.AsEnumerable()
                           on phong.MaLoaiPhong equals loaiPhong.MaLoaiPhong
                           select new
                           {
                               MaPhong = phong.MaPhong,
                               SoPhong = phong.SoPhong,
                               Tang = phong.Tang,
                               LoaiPhong = loaiPhong.TenLoaiPhong,
                               Gia = loaiPhong.GiaPhong,
                               TrangThai = phong.TrangThai
                           };

            dataGridViewRooms.DataSource = listData.ToList();
            dataGridViewRooms.Columns["MaPhong"].HeaderText = "Mã Phòng";
            dataGridViewRooms.Columns["SoPhong"].HeaderText = "Số Phòng";
            dataGridViewRooms.Columns["Tang"].HeaderText = "Tầng";
            dataGridViewRooms.Columns["LoaiPhong"].HeaderText = "Loại Phòng";
            dataGridViewRooms.Columns["Gia"].HeaderText = "Giá (VND)";
            dataGridViewRooms.Columns["Gia"].DefaultCellStyle.Format = "N0";
            dataGridViewRooms.Columns["TrangThai"].HeaderText = "Trạng Thái";
        }


        // Tạo nút tròn từ một control hình chữ nhật
        private void MakeControlCircular(Control control)
        {
            if (control.Width != control.Height)
                control.Height = control.Width;

            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, control.Width, control.Height);
            control.Region = new Region(path);
        }

        // Tạo thẻ phòng hiển thị ảnh, thông tin, tiện nghi và nút sửa/xóa
        private Panel CreateRoomCard(QLKSDataSet.PHONGRow room, QLKSDataSet.LOAIPHONGRow roomType)
        {
            // Panel thẻ phòng (card)
            Panel card = new Panel
            {
                Width = 300,
                Height = 400, // Tăng chiều cao để chứa nhiều tiện nghi hơn
                Margin = new Padding(10),
                BackColor = Color.FromArgb(71, 85, 105),
                Tag = room.MaPhong
            };

            // Ảnh phòng (PictureBox)
            PictureBox picRoomImage = new PictureBox
            {
                Location = new Point(0, 0),
                Size = new Size(300, 180),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.FromArgb(42, 50, 66)
            };
            var hinhAnhRow = hinhAnhPhongTable.FirstOrDefault(h => h.MaLoaiPhong == roomType.MaLoaiPhong);
            if (hinhAnhRow != null)
            {
                // Xây dựng đúng đường dẫn ảnh từ thư mục chạy ứng dụng
                string relativePath = hinhAnhRow.LinkHinh.TrimStart('/');
                string imagePath = Path.Combine(Application.StartupPath, relativePath.Replace('/', Path.DirectorySeparatorChar));

                if (File.Exists(imagePath))
                {
                    picRoomImage.Image = Image.FromFile(imagePath);
                }
            }
            card.Controls.Add(picRoomImage);

            // Status Badge
            string displayStatus = room.TrangThai;
            Color statusColor = GetStatusColor(room.TrangThai);
            
            // Kiểm tra xem phòng có đang được đặt không
            var isBooked = datPhongTable.AsEnumerable()
                .Any(dp => dp.Field<string>("MaPhong") == room.MaPhong && 
                           (dp.Field<string>("TrangThai") == "Đã đặt" || dp.Field<string>("TrangThai") == "Chờ Check-in"));
            
            if (isBooked)
            {
                displayStatus = "Đã đặt";
                statusColor = GetStatusColor("Đã đặt");
            }
            
            Label lblStatusBadge = new Label
            {
                Text = displayStatus,
                Font = new Font("Poppins", 8, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = statusColor,
                Location = new Point(card.Width - 85, 10),
                Padding = new Padding(8, 4, 8, 4),
                AutoSize = true
            };
            card.Controls.Add(lblStatusBadge);
            lblStatusBadge.BringToFront();

            int detailsYStart = 180;

            // Room Info
            card.Controls.Add(new Label { Text = $"Phòng {room.SoPhong}", Font = new Font("Poppins", 16, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(15, detailsYStart + 10) });
            card.Controls.Add(new Label { Text = $"{roomType?.GiaPhong:N0}đ /đêm", Font = new Font("Poppins", 12, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(170, detailsYStart + 14), RightToLeft = RightToLeft.Yes });
            card.Controls.Add(new Label { Text = $"Tầng {room.Tang} • {roomType?.TenLoaiPhong ?? "N/A"}", Font = new Font("Poppins", 9), ForeColor = Color.LightGray, AutoSize = true, Location = new Point(15, detailsYStart + 45) });
            card.Controls.Add(new Label { Text = roomType.IsMoTaNull() ? "" : roomType.MoTa, Font = new Font("Poppins", 8), ForeColor = Color.LightGray, AutoSize = true, Location = new Point(15, detailsYStart + 70) });

            // Khu tiện nghi (FlowLayoutPanel) - tăng chiều cao và vị trí phù hợp
            FlowLayoutPanel flowAmenities = new FlowLayoutPanel
            {
                Location = new Point(15, detailsYStart + 95),
                Size = new Size(270, 60), // Tăng chiều cao để xuống dòng
                BackColor = Color.Transparent
            };
            if (roomType != null && !roomType.IsTienNghiNull())
            {
                var amenities = roomType.TienNghi.Split(',').Select(s => s.Trim());
                foreach (var amenity in amenities)
                {
                    Label lblAmenity = new Label { Text = amenity, Font = new Font("Poppins", 8), BackColor = Color.FromArgb(90, 103, 122), ForeColor = Color.White, Padding = new Padding(8, 4, 8, 4), Margin = new Padding(3), AutoSize = true };
                    flowAmenities.Controls.Add(lblAmenity);
                }
            }
            card.Controls.Add(flowAmenities);

            // Nút tròn Sửa/Xóa - đặt vị trí phù hợp
            Label btnEdit = new Label { Text = "✎", Font = new Font("Segoe UI Symbol", 12, FontStyle.Bold), BackColor = Color.FromArgb(49, 130, 206), ForeColor = Color.White, Size = new Size(30, 30), Location = new Point(220, detailsYStart + 165), TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand };
            Label btnDelete = new Label { Text = "🗑", Font = new Font("Segoe UI Symbol", 12, FontStyle.Bold), BackColor = Color.FromArgb(224, 79, 95), ForeColor = Color.White, Size = new Size(30, 30), Location = new Point(255, detailsYStart + 165), TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand };
            MakeControlCircular(btnEdit);
            MakeControlCircular(btnDelete);
            card.Controls.Add(btnEdit);
            card.Controls.Add(btnDelete);

            // Attach event handlers
            btnEdit.Click += (s, e) => { EditRoom(card.Tag.ToString()); };
            btnDelete.Click += (s, e) => { DeleteRoom(card.Tag.ToString()); };

            return card;
        }

        // Chuyển trạng thái sang màu tương ứng để gắn nhãn hiển thị
        private Color GetStatusColor(string status)
        {
            switch (status)
            {
                case "Trống":
                    return Color.FromArgb(56, 161, 105);
                case "Đang sử dụng":
                    return Color.FromArgb(224, 79, 95);
                case "Đang dọn":
                    return Color.FromArgb(235, 162, 81);
                case "Bảo trì":
                    return Color.FromArgb(113, 128, 150);
                case "Đã đặt":
                    return Color.FromArgb(156, 39, 176);
                default:
                    return Color.Gray;
            }
        }
        
        // Xử lý thêm phòng mới với form chi tiết
        private void BtnAddRoom_Click(object sender, EventArgs e)
        {
            QLKSDataSet.PHONGRow newRow = phongTable.NewPHONGRow();
            
            using (FormRoomDetails frm = new FormRoomDetails(newRow, loaiPhongTable, hinhAnhPhongTable, hinhAnhPhongAdapter))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.LoaiPhongRow.RowState == DataRowState.Detached)
                    {
                        loaiPhongTable.AddLOAIPHONGRow(frm.LoaiPhongRow);
                    }
                    phongTable.AddPHONGRow(newRow);

                    try
                    {
                        loaiPhongAdapter.Update(qLKSDataSet.LOAIPHONG);
                        phongAdapter.Update(qLKSDataSet.PHONG);
                        hinhAnhPhongAdapter.Update(qLKSDataSet.HINHANH_PHONG);
                        qLKSDataSet.AcceptChanges();
                        FilterAndDisplayRooms();
                        UpdateStats();
                        MessageBox.Show("Thêm phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi thêm phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        qLKSDataSet.RejectChanges();
                    }
                }
            }
        }

        // Mở form sửa phòng và lưu lại các thay đổi
        private void EditRoom(string maPhong)
        {
            QLKSDataSet.PHONGRow row = phongTable.FindByMaPhong(maPhong);
            if (row != null)
            {
                using (FormRoomDetails frm = new FormRoomDetails(row, loaiPhongTable, hinhAnhPhongTable, hinhAnhPhongAdapter))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            loaiPhongAdapter.Update(qLKSDataSet.LOAIPHONG);
                            phongAdapter.Update(qLKSDataSet.PHONG);
                            hinhAnhPhongAdapter.Update(qLKSDataSet.HINHANH_PHONG);
                            qLKSDataSet.AcceptChanges();
                            FilterAndDisplayRooms();
                            UpdateStats();
                            MessageBox.Show("Cập nhật phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                             MessageBox.Show("Lỗi khi cập nhật phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                             qLKSDataSet.RejectChanges();
                        }
                    }
                }
            }
        }

        // Xóa phòng sau khi người dùng xác nhận
        private void DeleteRoom(string maPhong)
        {
            QLKSDataSet.PHONGRow row = phongTable.FindByMaPhong(maPhong);
            if (row != null)
            {
                if (MessageBox.Show($"Bạn có chắc muốn xóa phòng {row.SoPhong}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    row.Delete();
                    try
                    {
                        phongAdapter.Update(qLKSDataSet.PHONG);
                        qLKSDataSet.PHONG.AcceptChanges();
                        FilterAndDisplayRooms();
                        UpdateStats();
                        MessageBox.Show("Xóa phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        qLKSDataSet.PHONG.RejectChanges();
                    }
                }
            }
        }
    }
} 