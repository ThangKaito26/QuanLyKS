namespace HTQLKS
{
    partial class ucQuanLyDatPhongOnline
    {
        // Quản lý tài nguyên điều khiển của control
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnAddNew;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.TableLayoutPanel tblFilters;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbFilterLoaiPhong;
        private System.Windows.Forms.ComboBox cmbFilterTrangThai;
        private System.Windows.Forms.DateTimePicker dtpFilterNgayDat;
        private System.Windows.Forms.DataGridView dgvOnlineBookings;
        private System.Windows.Forms.Panel pnlDetails;
        private System.Windows.Forms.Label lblDetailsTitle;
        private System.Windows.Forms.TableLayoutPanel pnlInputFields;
        private System.Windows.Forms.Label lblMaDatPhong;
        private System.Windows.Forms.TextBox txtMaDatPhong;
        private System.Windows.Forms.Label lblTenKhachHang;
        private System.Windows.Forms.TextBox txtTenKhachHang;
        private System.Windows.Forms.Label lblCCCD;
        private System.Windows.Forms.TextBox txtCCCD;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblLoaiPhong;
        private System.Windows.Forms.TextBox txtLoaiPhong;
        private System.Windows.Forms.Label lblSoPhong;
        private System.Windows.Forms.TextBox txtSoPhong;
        private System.Windows.Forms.Label lblNgayDat;
        private System.Windows.Forms.DateTimePicker dtpNgayDat;
        private System.Windows.Forms.Label lblNgayCheckIn;
        private System.Windows.Forms.DateTimePicker dtpNgayCheckIn;
        private System.Windows.Forms.Label lblNgayCheckOut;
        private System.Windows.Forms.DateTimePicker dtpNgayCheckOut;
        private System.Windows.Forms.Label lblSoNguoi;
        private System.Windows.Forms.NumericUpDown numSoNguoi;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Button btnCancel;

        // Giải phóng tài nguyên khi control được hủy
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // Khởi tạo giao diện: bố cục panel, lưới dữ liệu, khu vực lọc và chi tiết
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.dgvOnlineBookings = new System.Windows.Forms.DataGridView();
            this.pnlDetails = new System.Windows.Forms.Panel();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnReject = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlInputFields = new System.Windows.Forms.TableLayoutPanel();
            this.lblMaDatPhong = new System.Windows.Forms.Label();
            this.txtMaDatPhong = new System.Windows.Forms.TextBox();
            this.lblTenKhachHang = new System.Windows.Forms.Label();
            this.txtTenKhachHang = new System.Windows.Forms.TextBox();
            this.lblCCCD = new System.Windows.Forms.Label();
            this.txtCCCD = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblLoaiPhong = new System.Windows.Forms.Label();
            this.txtLoaiPhong = new System.Windows.Forms.TextBox();
            this.lblSoPhong = new System.Windows.Forms.Label();
            this.txtSoPhong = new System.Windows.Forms.TextBox();
            this.lblNgayDat = new System.Windows.Forms.Label();
            this.dtpNgayDat = new System.Windows.Forms.DateTimePicker();
            this.lblNgayCheckIn = new System.Windows.Forms.Label();
            this.dtpNgayCheckIn = new System.Windows.Forms.DateTimePicker();
            this.lblNgayCheckOut = new System.Windows.Forms.Label();
            this.dtpNgayCheckOut = new System.Windows.Forms.DateTimePicker();
            this.lblSoNguoi = new System.Windows.Forms.Label();
            this.numSoNguoi = new System.Windows.Forms.NumericUpDown();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblDetailsTitle = new System.Windows.Forms.Label();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.tblFilters = new System.Windows.Forms.TableLayoutPanel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbFilterLoaiPhong = new System.Windows.Forms.ComboBox();
            this.cmbFilterTrangThai = new System.Windows.Forms.ComboBox();
            this.dtpFilterNgayDat = new System.Windows.Forms.DateTimePicker();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnAddNew = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOnlineBookings)).BeginInit();
            this.pnlDetails.SuspendLayout();
            this.pnlInputFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoNguoi)).BeginInit();
            this.pnlFilters.SuspendLayout();
            this.tblFilters.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();

            // pnlMain: chứa header, bộ lọc, danh sách và chi tiết đặt phòng
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.pnlMain.Controls.Add(this.dgvOnlineBookings);
            this.pnlMain.Controls.Add(this.pnlDetails);
            this.pnlMain.Controls.Add(this.pnlFilters);
            this.pnlMain.Controls.Add(this.pnlHeader);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.pnlMain.Size = new System.Drawing.Size(1352, 897);
            this.pnlMain.TabIndex = 0;

            // dgvOnlineBookings: hiển thị danh sách đặt phòng online
            this.dgvOnlineBookings.AllowUserToAddRows = false;
            this.dgvOnlineBookings.AllowUserToDeleteRows = false;
            this.dgvOnlineBookings.AllowUserToResizeRows = false;
            this.dgvOnlineBookings.BackgroundColor = System.Drawing.Color.FromArgb(26, 32, 44);
            this.dgvOnlineBookings.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvOnlineBookings.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvOnlineBookings.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(45, 55, 72);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(45, 55, 72);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOnlineBookings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOnlineBookings.ColumnHeadersHeight = 40;
            this.dgvOnlineBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(26, 32, 44);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(49, 130, 206);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOnlineBookings.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvOnlineBookings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOnlineBookings.EnableHeadersVisualStyles = false;
            this.dgvOnlineBookings.GridColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.dgvOnlineBookings.Location = new System.Drawing.Point(27, 167);
            this.dgvOnlineBookings.Name = "dgvOnlineBookings";
            this.dgvOnlineBookings.ReadOnly = true;
            this.dgvOnlineBookings.RowHeadersVisible = false;
            this.dgvOnlineBookings.RowHeadersWidth = 51;
            this.dgvOnlineBookings.RowTemplate.Height = 35;
            this.dgvOnlineBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOnlineBookings.Size = new System.Drawing.Size(1298, 386);
            this.dgvOnlineBookings.TabIndex = 2;
            this.dgvOnlineBookings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // pnlDetails: hiển thị/nhập thông tin chi tiết và các nút thao tác xác nhận/từ chối
            this.pnlDetails.BackColor = System.Drawing.Color.FromArgb(26, 32, 44);
            this.pnlDetails.Controls.Add(this.btnConfirm);
            this.pnlDetails.Controls.Add(this.btnReject);
            this.pnlDetails.Controls.Add(this.btnCancel);
            this.pnlDetails.Controls.Add(this.pnlInputFields);
            this.pnlDetails.Controls.Add(this.lblDetailsTitle);
            this.pnlDetails.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDetails.Location = new System.Drawing.Point(27, 553);
            this.pnlDetails.Name = "pnlDetails";
            this.pnlDetails.Padding = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.pnlDetails.Size = new System.Drawing.Size(1298, 319);
            this.pnlDetails.TabIndex = 3;
            this.pnlDetails.Visible = false;

            // btnConfirm: xác nhận đặt phòng đang chọn
            this.btnConfirm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(49, 130, 206);
            this.btnConfirm.FlatAppearance.BorderSize = 0;
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Location = new System.Drawing.Point(1063, 255);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(200, 43);
            this.btnConfirm.TabIndex = 3;
            this.btnConfirm.Text = "Xác nhận đặt phòng";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnConfirm.Padding = new System.Windows.Forms.Padding(0);
            this.btnConfirm.Dock = System.Windows.Forms.DockStyle.None;

            // btnReject: từ chối đặt phòng đang chọn
            this.btnReject.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReject.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnReject.FlatAppearance.BorderSize = 0;
            this.btnReject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReject.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnReject.ForeColor = System.Drawing.Color.White;
            this.btnReject.Location = new System.Drawing.Point(857, 255);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(200, 43);
            this.btnReject.TabIndex = 4;
            this.btnReject.Text = "Từ chối đặt phòng";
            this.btnReject.UseVisualStyleBackColor = false;
            this.btnReject.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnReject.Padding = new System.Windows.Forms.Padding(0);
            this.btnReject.Dock = System.Windows.Forms.DockStyle.None;

            // btnCancel: hủy/đóng khu vực chi tiết
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(704, 255);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(147, 43);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnCancel.Padding = new System.Windows.Forms.Padding(0);
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.None;

            // pnlInputFields: lưới nhập liệu cho thông tin đặt phòng
            this.pnlInputFields.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlInputFields.ColumnCount = 4;
            this.pnlInputFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.pnlInputFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlInputFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.pnlInputFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlInputFields.Controls.Add(this.lblMaDatPhong, 0, 0);
            this.pnlInputFields.Controls.Add(this.txtMaDatPhong, 1, 0);
            this.pnlInputFields.Controls.Add(this.lblTenKhachHang, 2, 0);
            this.pnlInputFields.Controls.Add(this.txtTenKhachHang, 3, 0);
            this.pnlInputFields.Controls.Add(this.lblCCCD, 0, 1);
            this.pnlInputFields.Controls.Add(this.txtCCCD, 1, 1);
            this.pnlInputFields.Controls.Add(this.lblSDT, 2, 1);
            this.pnlInputFields.Controls.Add(this.txtSDT, 3, 1);
            this.pnlInputFields.Controls.Add(this.lblEmail, 0, 2);
            this.pnlInputFields.Controls.Add(this.txtEmail, 1, 2);
            this.pnlInputFields.Controls.Add(this.lblLoaiPhong, 2, 2);
            this.pnlInputFields.Controls.Add(this.txtLoaiPhong, 3, 2);
            this.pnlInputFields.Controls.Add(this.lblSoPhong, 0, 3);
            this.pnlInputFields.Controls.Add(this.txtSoPhong, 1, 3);
            this.pnlInputFields.Controls.Add(this.lblNgayDat, 2, 3);
            this.pnlInputFields.Controls.Add(this.dtpNgayDat, 3, 3);
            this.pnlInputFields.Controls.Add(this.lblNgayCheckIn, 0, 4);
            this.pnlInputFields.Controls.Add(this.dtpNgayCheckIn, 1, 4);
            this.pnlInputFields.Controls.Add(this.lblNgayCheckOut, 2, 4);
            this.pnlInputFields.Controls.Add(this.dtpNgayCheckOut, 3, 4);
            this.pnlInputFields.Controls.Add(this.lblSoNguoi, 0, 5);
            this.pnlInputFields.Controls.Add(this.numSoNguoi, 1, 5);
            this.pnlInputFields.Controls.Add(this.lblGhiChu, 2, 5);
            this.pnlInputFields.Controls.Add(this.txtGhiChu, 3, 5);
            this.pnlInputFields.Location = new System.Drawing.Point(27, 62);
            this.pnlInputFields.Name = "pnlInputFields";
            this.pnlInputFields.RowCount = 6;
            this.pnlInputFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.67F));
            this.pnlInputFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.67F));
            this.pnlInputFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.67F));
            this.pnlInputFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.67F));
            this.pnlInputFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.67F));
            this.pnlInputFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.67F));
            this.pnlInputFields.Size = new System.Drawing.Size(1244, 185);
            this.pnlInputFields.TabIndex = 1;

            // Labels và TextBoxes - Giao diện đồng nhất
            this.lblMaDatPhong.AutoSize = true;
            this.lblMaDatPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMaDatPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblMaDatPhong.ForeColor = System.Drawing.Color.White;
            this.lblMaDatPhong.Location = new System.Drawing.Point(4, 0);
            this.lblMaDatPhong.Name = "lblMaDatPhong";
            this.lblMaDatPhong.Size = new System.Drawing.Size(152, 30);
            this.lblMaDatPhong.TabIndex = 0;
            this.lblMaDatPhong.Text = "Mã đặt phòng";
            this.lblMaDatPhong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtMaDatPhong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMaDatPhong.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtMaDatPhong.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMaDatPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular);
            this.txtMaDatPhong.ForeColor = System.Drawing.Color.White;
            this.txtMaDatPhong.Location = new System.Drawing.Point(184, 3);
            this.txtMaDatPhong.Name = "txtMaDatPhong";
            this.txtMaDatPhong.ReadOnly = true;
            this.txtMaDatPhong.Size = new System.Drawing.Size(454, 26);
            this.txtMaDatPhong.TabIndex = 1;
            this.txtMaDatPhong.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);

            this.lblTenKhachHang.AutoSize = true;
            this.lblTenKhachHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTenKhachHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblTenKhachHang.ForeColor = System.Drawing.Color.White;
            this.lblTenKhachHang.Location = new System.Drawing.Point(646, 0);
            this.lblTenKhachHang.Name = "lblTenKhachHang";
            this.lblTenKhachHang.Size = new System.Drawing.Size(152, 30);
            this.lblTenKhachHang.TabIndex = 2;
            this.lblTenKhachHang.Text = "Tên khách hàng";
            this.lblTenKhachHang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtTenKhachHang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTenKhachHang.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtTenKhachHang.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTenKhachHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular);
            this.txtTenKhachHang.ForeColor = System.Drawing.Color.White;
            this.txtTenKhachHang.Location = new System.Drawing.Point(806, 3);
            this.txtTenKhachHang.Name = "txtTenKhachHang";
            this.txtTenKhachHang.ReadOnly = true;
            this.txtTenKhachHang.Size = new System.Drawing.Size(454, 26);
            this.txtTenKhachHang.TabIndex = 3;
            this.txtTenKhachHang.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);

            // CCCD
            this.lblCCCD.AutoSize = true;
            this.lblCCCD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCCCD.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblCCCD.ForeColor = System.Drawing.Color.White;
            this.lblCCCD.Location = new System.Drawing.Point(4, 30);
            this.lblCCCD.Name = "lblCCCD";
            this.lblCCCD.Size = new System.Drawing.Size(152, 30);
            this.lblCCCD.TabIndex = 4;
            this.lblCCCD.Text = "CCCD";
            this.lblCCCD.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtCCCD.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCCCD.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtCCCD.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCCCD.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular);
            this.txtCCCD.ForeColor = System.Drawing.Color.White;
            this.txtCCCD.Location = new System.Drawing.Point(184, 33);
            this.txtCCCD.Name = "txtCCCD";
            this.txtCCCD.ReadOnly = true;
            this.txtCCCD.Size = new System.Drawing.Size(454, 26);
            this.txtCCCD.TabIndex = 5;
            this.txtCCCD.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);

            // Số điện thoại
            this.lblSDT.AutoSize = true;
            this.lblSDT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSDT.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblSDT.ForeColor = System.Drawing.Color.White;
            this.lblSDT.Location = new System.Drawing.Point(646, 30);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(152, 30);
            this.lblSDT.TabIndex = 6;
            this.lblSDT.Text = "Số điện thoại";
            this.lblSDT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtSDT.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSDT.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtSDT.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSDT.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular);
            this.txtSDT.ForeColor = System.Drawing.Color.White;
            this.txtSDT.Location = new System.Drawing.Point(806, 33);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.ReadOnly = true;
            this.txtSDT.Size = new System.Drawing.Size(454, 26);
            this.txtSDT.TabIndex = 7;
            this.txtSDT.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);

            // Email
            this.lblEmail.AutoSize = true;
            this.lblEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.White;
            this.lblEmail.Location = new System.Drawing.Point(4, 60);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(152, 30);
            this.lblEmail.TabIndex = 8;
            this.lblEmail.Text = "Email";
            this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular);
            this.txtEmail.ForeColor = System.Drawing.Color.White;
            this.txtEmail.Location = new System.Drawing.Point(184, 63);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.ReadOnly = true;
            this.txtEmail.Size = new System.Drawing.Size(454, 26);
            this.txtEmail.TabIndex = 9;
            this.txtEmail.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);

            // Loại phòng
            this.lblLoaiPhong.AutoSize = true;
            this.lblLoaiPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLoaiPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblLoaiPhong.ForeColor = System.Drawing.Color.White;
            this.lblLoaiPhong.Location = new System.Drawing.Point(646, 60);
            this.lblLoaiPhong.Name = "lblLoaiPhong";
            this.lblLoaiPhong.Size = new System.Drawing.Size(152, 30);
            this.lblLoaiPhong.TabIndex = 10;
            this.lblLoaiPhong.Text = "Loại phòng";
            this.lblLoaiPhong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtLoaiPhong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLoaiPhong.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtLoaiPhong.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLoaiPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular);
            this.txtLoaiPhong.ForeColor = System.Drawing.Color.White;
            this.txtLoaiPhong.Location = new System.Drawing.Point(806, 63);
            this.txtLoaiPhong.Name = "txtLoaiPhong";
            this.txtLoaiPhong.ReadOnly = true;
            this.txtLoaiPhong.Size = new System.Drawing.Size(454, 26);
            this.txtLoaiPhong.TabIndex = 11;
            this.txtLoaiPhong.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);

            // Số phòng
            this.lblSoPhong.AutoSize = true;
            this.lblSoPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSoPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblSoPhong.ForeColor = System.Drawing.Color.White;
            this.lblSoPhong.Location = new System.Drawing.Point(4, 90);
            this.lblSoPhong.Name = "lblSoPhong";
            this.lblSoPhong.Size = new System.Drawing.Size(152, 30);
            this.lblSoPhong.TabIndex = 12;
            this.lblSoPhong.Text = "Số phòng";
            this.lblSoPhong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtSoPhong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSoPhong.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtSoPhong.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSoPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular);
            this.txtSoPhong.ForeColor = System.Drawing.Color.White;
            this.txtSoPhong.Location = new System.Drawing.Point(184, 93);
            this.txtSoPhong.Name = "txtSoPhong";
            this.txtSoPhong.ReadOnly = true;
            this.txtSoPhong.Size = new System.Drawing.Size(454, 26);
            this.txtSoPhong.TabIndex = 13;
            this.txtSoPhong.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);

            // Ngày đặt
            this.lblNgayDat.AutoSize = true;
            this.lblNgayDat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNgayDat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblNgayDat.ForeColor = System.Drawing.Color.White;
            this.lblNgayDat.Location = new System.Drawing.Point(646, 90);
            this.lblNgayDat.Name = "lblNgayDat";
            this.lblNgayDat.Size = new System.Drawing.Size(152, 30);
            this.lblNgayDat.TabIndex = 14;
            this.lblNgayDat.Text = "Ngày đặt";
            this.lblNgayDat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.dtpNgayDat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpNgayDat.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpNgayDat.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular);
            this.dtpNgayDat.ForeColor = System.Drawing.Color.White;
            this.dtpNgayDat.Location = new System.Drawing.Point(806, 93);
            this.dtpNgayDat.Name = "dtpNgayDat";
            this.dtpNgayDat.Size = new System.Drawing.Size(454, 26);
            this.dtpNgayDat.TabIndex = 15;
            this.dtpNgayDat.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayDat.Value = new System.DateTime(2025, 7, 29, 0, 0, 0, 0);

            // Ngày check-in
            this.lblNgayCheckIn.AutoSize = true;
            this.lblNgayCheckIn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNgayCheckIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblNgayCheckIn.ForeColor = System.Drawing.Color.White;
            this.lblNgayCheckIn.Location = new System.Drawing.Point(4, 120);
            this.lblNgayCheckIn.Name = "lblNgayCheckIn";
            this.lblNgayCheckIn.Size = new System.Drawing.Size(152, 30);
            this.lblNgayCheckIn.TabIndex = 16;
            this.lblNgayCheckIn.Text = "Ngày check-in";
            this.lblNgayCheckIn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.dtpNgayCheckIn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpNgayCheckIn.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpNgayCheckIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular);
            this.dtpNgayCheckIn.ForeColor = System.Drawing.Color.White;
            this.dtpNgayCheckIn.Location = new System.Drawing.Point(184, 123);
            this.dtpNgayCheckIn.Name = "dtpNgayCheckIn";
            this.dtpNgayCheckIn.Size = new System.Drawing.Size(454, 26);
            this.dtpNgayCheckIn.TabIndex = 17;
            this.dtpNgayCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayCheckIn.Value = new System.DateTime(2025, 7, 29, 0, 0, 0, 0);

            // Ngày check-out
            this.lblNgayCheckOut.AutoSize = true;
            this.lblNgayCheckOut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNgayCheckOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblNgayCheckOut.ForeColor = System.Drawing.Color.White;
            this.lblNgayCheckOut.Location = new System.Drawing.Point(646, 120);
            this.lblNgayCheckOut.Name = "lblNgayCheckOut";
            this.lblNgayCheckOut.Size = new System.Drawing.Size(152, 30);
            this.lblNgayCheckOut.TabIndex = 18;
            this.lblNgayCheckOut.Text = "Ngày check-out";
            this.lblNgayCheckOut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.dtpNgayCheckOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpNgayCheckOut.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.dtpNgayCheckOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular);
            this.dtpNgayCheckOut.ForeColor = System.Drawing.Color.White;
            this.dtpNgayCheckOut.Location = new System.Drawing.Point(806, 123);
            this.dtpNgayCheckOut.Name = "dtpNgayCheckOut";
            this.dtpNgayCheckOut.Size = new System.Drawing.Size(454, 26);
            this.dtpNgayCheckOut.TabIndex = 19;
            this.dtpNgayCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpNgayCheckOut.Value = new System.DateTime(2025, 7, 31, 0, 0, 0, 0);

            // Số người
            this.lblSoNguoi.AutoSize = true;
            this.lblSoNguoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSoNguoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblSoNguoi.ForeColor = System.Drawing.Color.White;
            this.lblSoNguoi.Location = new System.Drawing.Point(4, 150);
            this.lblSoNguoi.Name = "lblSoNguoi";
            this.lblSoNguoi.Size = new System.Drawing.Size(152, 30);
            this.lblSoNguoi.TabIndex = 20;
            this.lblSoNguoi.Text = "Số người";
            this.lblSoNguoi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.numSoNguoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numSoNguoi.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.numSoNguoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular);
            this.numSoNguoi.ForeColor = System.Drawing.Color.White;
            this.numSoNguoi.Location = new System.Drawing.Point(184, 153);
            this.numSoNguoi.Name = "numSoNguoi";
            this.numSoNguoi.Size = new System.Drawing.Size(454, 26);
            this.numSoNguoi.TabIndex = 21;
            this.numSoNguoi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSoNguoi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSoNguoi.Maximum = new decimal(new int[] { 10, 0, 0, 0 });

            // Ghi chú
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGhiChu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblGhiChu.ForeColor = System.Drawing.Color.White;
            this.lblGhiChu.Location = new System.Drawing.Point(646, 150);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(152, 30);
            this.lblGhiChu.TabIndex = 22;
            this.lblGhiChu.Text = "Ghi chú";
            this.lblGhiChu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtGhiChu.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.txtGhiChu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGhiChu.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular);
            this.txtGhiChu.ForeColor = System.Drawing.Color.White;
            this.txtGhiChu.Location = new System.Drawing.Point(806, 153);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(454, 26);
            this.txtGhiChu.TabIndex = 23;
            this.txtGhiChu.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);

            // lblDetailsTitle
            this.lblDetailsTitle.AutoSize = true;
            this.lblDetailsTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblDetailsTitle.ForeColor = System.Drawing.Color.FromArgb(49, 130, 206);
            this.lblDetailsTitle.Location = new System.Drawing.Point(31, 18);
            this.lblDetailsTitle.Name = "lblDetailsTitle";
            this.lblDetailsTitle.Size = new System.Drawing.Size(300, 29);
            this.lblDetailsTitle.TabIndex = 0;
            this.lblDetailsTitle.Text = "Thông tin đặt phòng online";

            // pnlFilters: bộ lọc gồm tìm kiếm, loại phòng, trạng thái, ngày đặt
            this.pnlFilters.BackColor = System.Drawing.Color.FromArgb(26, 32, 44);
            this.pnlFilters.Controls.Add(this.tblFilters);
            this.pnlFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilters.Location = new System.Drawing.Point(27, 87);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Padding = new System.Windows.Forms.Padding(13, 12, 13, 12);
            this.pnlFilters.Size = new System.Drawing.Size(1298, 80);
            this.pnlFilters.TabIndex = 1;

            // tblFilters: bố cục ngang các điều kiện lọc
            this.tblFilters.ColumnCount = 4;
            this.tblFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tblFilters.Controls.Add(this.txtSearch, 0, 0);
            this.tblFilters.Controls.Add(this.cmbFilterLoaiPhong, 1, 0);
            this.tblFilters.Controls.Add(this.cmbFilterTrangThai, 2, 0);
            this.tblFilters.Controls.Add(this.dtpFilterNgayDat, 3, 0);
            this.tblFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblFilters.Location = new System.Drawing.Point(13, 12);
            this.tblFilters.Name = "tblFilters";
            this.tblFilters.RowCount = 1;
            this.tblFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblFilters.Size = new System.Drawing.Size(1272, 56);
            this.tblFilters.TabIndex = 5;

            // txtSearch
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.txtSearch.ForeColor = System.Drawing.Color.White;
            this.txtSearch.Location = new System.Drawing.Point(4, 15);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(312, 26);
            this.txtSearch.TabIndex = 4;
            this.txtSearch.Text = "Tìm kiếm theo mã, tên, SĐT, email...";

            // cmbFilterLoaiPhong
            this.cmbFilterLoaiPhong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbFilterLoaiPhong.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.cmbFilterLoaiPhong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterLoaiPhong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbFilterLoaiPhong.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.cmbFilterLoaiPhong.ForeColor = System.Drawing.Color.White;
            this.cmbFilterLoaiPhong.FormattingEnabled = true;
            this.cmbFilterLoaiPhong.Location = new System.Drawing.Point(322, 14);
            this.cmbFilterLoaiPhong.Name = "cmbFilterLoaiPhong";
            this.cmbFilterLoaiPhong.Size = new System.Drawing.Size(312, 28);
            this.cmbFilterLoaiPhong.TabIndex = 2;

            // cmbFilterTrangThai
            this.cmbFilterTrangThai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbFilterTrangThai.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.cmbFilterTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterTrangThai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbFilterTrangThai.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.cmbFilterTrangThai.ForeColor = System.Drawing.Color.White;
            this.cmbFilterTrangThai.FormattingEnabled = true;
            this.cmbFilterTrangThai.Location = new System.Drawing.Point(640, 14);
            this.cmbFilterTrangThai.Name = "cmbFilterTrangThai";
            this.cmbFilterTrangThai.Size = new System.Drawing.Size(312, 28);
            this.cmbFilterTrangThai.TabIndex = 3;

            // dtpFilterNgayDat
            this.dtpFilterNgayDat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpFilterNgayDat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.dtpFilterNgayDat.Location = new System.Drawing.Point(958, 15);
            this.dtpFilterNgayDat.Name = "dtpFilterNgayDat";
            this.dtpFilterNgayDat.Size = new System.Drawing.Size(312, 26);
            this.dtpFilterNgayDat.TabIndex = 0;

            // pnlHeader: tiêu đề và các nút thao tác nhanh (thêm mới, xuất)
            this.pnlHeader.Controls.Add(this.btnAddNew);
            this.pnlHeader.Controls.Add(this.btnExport);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(27, 25);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1298, 62);
            this.pnlHeader.TabIndex = 0;

            // btnAddNew
            this.btnAddNew.BackColor = System.Drawing.Color.FromArgb(56, 161, 105);
            this.btnAddNew.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnAddNew.FlatAppearance.BorderSize = 0;
            this.btnAddNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddNew.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnAddNew.ForeColor = System.Drawing.Color.White;
            this.btnAddNew.Location = new System.Drawing.Point(898, 0);
            this.btnAddNew.Name = "btnAddNew";
            this.btnAddNew.Size = new System.Drawing.Size(200, 62);
            this.btnAddNew.TabIndex = 1;
            this.btnAddNew.Text = "Thêm mới";
            this.btnAddNew.UseVisualStyleBackColor = false;

            // btnExport
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(49, 130, 206);
            this.btnExport.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(1098, 0);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(200, 62);
            this.btnExport.TabIndex = 2;
            this.btnExport.Text = "Xuất báo cáo";
            this.btnExport.UseVisualStyleBackColor = false;

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(300, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Quản lý Đặt Phòng Online";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Padding = new System.Windows.Forms.Padding(0);

            // ucQuanLyDatPhongOnline
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Name = "ucQuanLyDatPhongOnline";
            this.Size = new System.Drawing.Size(1352, 897);
            this.pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOnlineBookings)).EndInit();
            this.pnlDetails.ResumeLayout(false);
            this.pnlDetails.PerformLayout();
            this.pnlInputFields.ResumeLayout(false);
            this.pnlInputFields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoNguoi)).EndInit();
            this.pnlFilters.ResumeLayout(false);
            this.tblFilters.ResumeLayout(false);
            this.tblFilters.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
        }
    }
} 