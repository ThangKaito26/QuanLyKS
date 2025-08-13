namespace HTQLKS
{
    partial class ucLapHoaDon
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.TableLayoutPanel infoPanel;
        private System.Windows.Forms.TableLayoutPanel summaryPanel;
        private System.Windows.Forms.FlowLayoutPanel buttonPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblBookingId;
        private System.Windows.Forms.TextBox txtBookingId;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.TextBox txtCustomer;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.TextBox txtRoom;
        private System.Windows.Forms.Label lblCheckIn;
        private System.Windows.Forms.TextBox txtCheckIn;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.TextBox txtCheckOut;
        private System.Windows.Forms.DataGridView dgvServices;
        private System.Windows.Forms.Label lblRoomCharge;
        private System.Windows.Forms.TextBox txtRoomCharge;
        private System.Windows.Forms.Label lblSurcharge;
        private System.Windows.Forms.TextBox txtSurcharge;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Button btnConfirmPayment;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.DataGridView dgvBookingList;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlMain = new System.Windows.Forms.Panel();
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.infoPanel = new System.Windows.Forms.TableLayoutPanel();
            this.summaryPanel = new System.Windows.Forms.TableLayoutPanel();
            this.buttonPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblBookingId = new System.Windows.Forms.Label();
            this.txtBookingId = new System.Windows.Forms.TextBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.txtCustomer = new System.Windows.Forms.TextBox();
            this.lblRoom = new System.Windows.Forms.Label();
            this.txtRoom = new System.Windows.Forms.TextBox();
            this.lblCheckIn = new System.Windows.Forms.Label();
            this.txtCheckIn = new System.Windows.Forms.TextBox();
            this.lblCheckOut = new System.Windows.Forms.Label();
            this.txtCheckOut = new System.Windows.Forms.TextBox();
            this.dgvServices = new System.Windows.Forms.DataGridView();
            this.lblRoomCharge = new System.Windows.Forms.Label();
            this.txtRoomCharge = new System.Windows.Forms.TextBox();
            this.lblSurcharge = new System.Windows.Forms.Label();
            this.txtSurcharge = new System.Windows.Forms.TextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.btnConfirmPayment = new System.Windows.Forms.Button();
            this.dgvBookingList = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookingList)).BeginInit();
            this.SuspendLayout();
            // pnlMain
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Padding = new System.Windows.Forms.Padding(27, 25, 27, 25);
            this.pnlMain.Size = new System.Drawing.Size(1352, 897);
            // mainLayout
            this.mainLayout.ColumnCount = 1;
            this.mainLayout.RowCount = 5;
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F)); // Header
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F)); // Info
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F)); // Dịch vụ
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F)); // Tổng kết
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F)); // Nút
            this.mainLayout.BackColor = System.Drawing.Color.Transparent;
            // Header
            // Thay thế headerPanel bằng headerLayout
            var headerLayout = new System.Windows.Forms.TableLayoutPanel();
            headerLayout.ColumnCount = 1;
            headerLayout.RowCount = 1;
            headerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            headerLayout.BackColor = System.Drawing.Color.Transparent;
            headerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F)); // Tiêu đề
            headerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.lblTitle.Text = "Lập Hóa Đơn";
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            headerLayout.Controls.Add(this.lblTitle, 0, 0);
            // Info Panel
            this.infoPanel.ColumnCount = 6;
            this.infoPanel.RowCount = 2;
            this.infoPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.infoPanel.BackColor = System.Drawing.Color.FromArgb(26, 32, 44);
            this.infoPanel.Padding = new System.Windows.Forms.Padding(10);
            this.infoPanel.ColumnStyles.Clear();
            for (int i = 0; i < 6; i++)
                this.infoPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.infoPanel.RowStyles.Clear();
            for (int i = 0; i < 2; i++)
                this.infoPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.infoPanel.Controls.Clear();
            // Hàng 1
            this.infoPanel.Controls.Add(this.lblBookingId, 0, 0);
            this.infoPanel.Controls.Add(this.txtBookingId, 1, 0);
            this.infoPanel.Controls.Add(this.lblCustomer, 2, 0);
            this.infoPanel.Controls.Add(this.txtCustomer, 3, 0);
            this.infoPanel.Controls.Add(this.lblRoom, 4, 0);
            this.infoPanel.Controls.Add(this.txtRoom, 5, 0);
            // Hàng 2
            this.infoPanel.Controls.Add(this.lblCheckIn, 0, 1);
            this.infoPanel.Controls.Add(this.txtCheckIn, 1, 1);
            this.infoPanel.Controls.Add(this.lblCheckOut, 2, 1);
            this.infoPanel.Controls.Add(this.txtCheckOut, 3, 1);
            // Đảm bảo label AutoSize true, không Dock=Fill
            foreach (var lbl in new[] { this.lblBookingId, this.lblCustomer, this.lblRoom, this.lblCheckIn, this.lblCheckOut })
            {
                lbl.AutoSize = true;
                lbl.Dock = System.Windows.Forms.DockStyle.None;
                lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
                lbl.ForeColor = System.Drawing.Color.White;
                lbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
                lbl.MinimumSize = new System.Drawing.Size(100, 24);
            }
            // Đảm bảo chỉ Dock textbox, không Dock label
            foreach (var ctrl in this.infoPanel.Controls)
                if (ctrl is System.Windows.Forms.TextBox c) c.Dock = System.Windows.Forms.DockStyle.Fill;
            // Đặt lại text cho label
            this.lblBookingId.Text = "Mã đặt phòng";
            this.lblCustomer.Text = "Khách hàng";
            this.lblRoom.Text = "Phòng";
            this.lblCheckIn.Text = "Check-in";
            this.lblCheckOut.Text = "Check-out";
            this.lblRoomCharge.Text = "Tiền phòng";
            this.lblSurcharge.Text = "Phụ thu";

            this.lblTotal.Text = "Tổng cộng";
            // Đảm bảo label AutoSize true, không Dock=Fill
            foreach (var lbl in new[] { this.lblBookingId, this.lblCustomer, this.lblRoom, this.lblCheckIn, this.lblCheckOut, this.lblRoomCharge, this.lblSurcharge, this.lblTotal })
            {
                lbl.AutoSize = true;
                lbl.Dock = System.Windows.Forms.DockStyle.None;
                lbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
                lbl.ForeColor = System.Drawing.Color.White;
                lbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
                lbl.MinimumSize = new System.Drawing.Size(100, 24);
            }
            // Đặt lại text cho button

            this.btnConfirmPayment.Text = "Xác nhận thanh toán";
            // Đảm bảo button hiển thị rõ
            this.btnConfirmPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnConfirmPayment.ForeColor = System.Drawing.Color.White;
            this.btnConfirmPayment.BackColor = System.Drawing.Color.FromArgb(49, 130, 206);
            this.btnConfirmPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmPayment.MinimumSize = new System.Drawing.Size(160, 40);
            this.btnConfirmPayment.AutoSize = true;
            this.btnConfirmPayment.Dock = System.Windows.Forms.DockStyle.None;
            // TableLayoutPanel: label 35%, textbox 65%
            this.summaryPanel.ColumnStyles.Clear();
            for (int i = 0; i < 4; i++)
                this.summaryPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.summaryPanel.RowStyles.Clear();
            for (int i = 0; i < 2; i++)
                this.summaryPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            // Đảm bảo chỉ Dock textbox, không Dock label
            foreach (var ctrl in this.summaryPanel.Controls)
                if (ctrl is System.Windows.Forms.TextBox c) c.Dock = System.Windows.Forms.DockStyle.Fill;
            // Dịch vụ
            this.dgvServices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvServices.BackgroundColor = System.Drawing.Color.FromArgb(26, 32, 44);
            this.dgvServices.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvServices.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvServices.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvServices.EnableHeadersVisualStyles = false;
            this.dgvServices.GridColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.dgvServices.RowHeadersVisible = false;
            this.dgvServices.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.dgvServices.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvServices.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(26, 32, 44);
            this.dgvServices.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvServices.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(49, 130, 206);
            this.dgvServices.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            // DgvBookingList (copy style from ucQuanLyCheckOut)
            this.dgvBookingList.AllowUserToAddRows = false;
            this.dgvBookingList.AllowUserToDeleteRows = false;
            this.dgvBookingList.AllowUserToResizeRows = false;
            this.dgvBookingList.BackgroundColor = System.Drawing.Color.FromArgb(26, 32, 44);
            this.dgvBookingList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBookingList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvBookingList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            var dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(45, 55, 72);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(45, 55, 72);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBookingList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBookingList.ColumnHeadersHeight = 40;
            this.dgvBookingList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            var dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(26, 32, 44);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(49, 130, 206);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBookingList.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvBookingList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBookingList.EnableHeadersVisualStyles = false;
            this.dgvBookingList.GridColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.dgvBookingList.Name = "dgvBookingList";
            this.dgvBookingList.ReadOnly = true;
            this.dgvBookingList.RowHeadersVisible = false;
            this.dgvBookingList.RowHeadersWidth = 51;
            this.dgvBookingList.RowTemplate.Height = 35;
            this.dgvBookingList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBookingList.TabIndex = 2;
            this.dgvBookingList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            // Tổng kết
            this.summaryPanel.ColumnCount = 4;
            this.summaryPanel.RowCount = 2;
            this.summaryPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.summaryPanel.BackColor = System.Drawing.Color.FromArgb(26, 32, 44);
            this.summaryPanel.Padding = new System.Windows.Forms.Padding(10);
            this.summaryPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.summaryPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.summaryPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.summaryPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.summaryPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.summaryPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.summaryPanel.Controls.Add(this.lblRoomCharge, 0, 0);
            this.summaryPanel.Controls.Add(this.txtRoomCharge, 1, 0);
            this.summaryPanel.Controls.Add(this.lblSurcharge, 2, 0);
            this.summaryPanel.Controls.Add(this.txtSurcharge, 3, 0);

            this.summaryPanel.Controls.Add(this.lblTotal, 0, 1);
            this.summaryPanel.Controls.Add(this.txtTotal, 1, 1);
            this.summaryPanel.SetColumnSpan(this.txtTotal, 3);
            foreach (var ctrl in this.summaryPanel.Controls) if (ctrl is System.Windows.Forms.Control c) c.Dock = System.Windows.Forms.DockStyle.Fill;
            foreach (var lbl in new[] { this.lblRoomCharge, this.lblSurcharge, this.lblTotal })
                lbl.ForeColor = System.Drawing.Color.White;
            foreach (var txt in new[] { this.txtRoomCharge, this.txtSurcharge, this.txtTotal })
            {
                txt.BackColor = System.Drawing.Color.FromArgb(42, 50, 66);
                txt.ForeColor = System.Drawing.Color.White;
                txt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            }
            // Button Panel
            // Thay thế buttonPanel bằng buttonLayout
            var buttonLayout = new System.Windows.Forms.TableLayoutPanel();
            buttonLayout.ColumnCount = 2;
            buttonLayout.RowCount = 1;
            buttonLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            buttonLayout.BackColor = System.Drawing.Color.Transparent;
            buttonLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F)); // Các nút thanh toán
            buttonLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize)); // Nút xác nhận
            buttonLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            var paymentButtonsPanel = new System.Windows.Forms.FlowLayoutPanel();
            paymentButtonsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            paymentButtonsPanel.BackColor = System.Drawing.Color.Transparent;
            paymentButtonsPanel.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            paymentButtonsPanel.Padding = new System.Windows.Forms.Padding(10, 10, 10, 10);


            this.btnConfirmPayment.BackColor = System.Drawing.Color.FromArgb(49, 130, 206);
            this.btnConfirmPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnConfirmPayment.ForeColor = System.Drawing.Color.White;
            this.btnConfirmPayment.Width = 180;
            this.btnConfirmPayment.Height = 40;
            this.btnConfirmPayment.Margin = new System.Windows.Forms.Padding(20, 20, 20, 20);
            this.btnConfirmPayment.AutoSize = false;
            this.btnConfirmPayment.Anchor = System.Windows.Forms.AnchorStyles.Right;
            buttonLayout.Controls.Add(paymentButtonsPanel, 0, 0);
            buttonLayout.Controls.Add(this.btnConfirmPayment, 1, 0);
            // Thêm các panel vào mainLayout
            this.mainLayout.Controls.Add(headerLayout, 0, 0);
            this.mainLayout.Controls.Add(this.infoPanel, 0, 1);
            this.mainLayout.Controls.Add(this.dgvBookingList, 0, 2);
            this.mainLayout.Controls.Add(this.summaryPanel, 0, 3);
            this.mainLayout.Controls.Add(buttonLayout, 0, 4);
            this.pnlMain.Controls.Add(this.mainLayout);
            this.Controls.Add(this.pnlMain);
            this.Name = "ucLapHoaDon";
            this.Size = new System.Drawing.Size(1352, 897);
            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookingList)).EndInit();
            this.ResumeLayout(false);
        }
    }
} 