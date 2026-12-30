namespace HaspDemo.UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            grpDevices = new GroupBox();
            grpCamera = new GroupBox();
            btnConnectCamera = new Button();
            btnDisconnectCamera = new Button();
            lblCameraStatus = new Label();
            lblCameraHint = new Label();
            grpPlc = new GroupBox();
            btnConnectPLC = new Button();
            btnDisconnectPLC = new Button();
            btnStart = new Button();
            btnStop = new Button();
            lblPLCStatus = new Label();
            lblPlcAddress = new Label();
            lblFlowHint = new Label();
            picPreview = new PictureBox();
            grpResult = new GroupBox();
            lbResult = new Label();
            lbTime = new Label();
            grpLog = new GroupBox();
            txtLog = new TextBox();
            grpDetail = new GroupBox();
            dgvRecord = new DataGridView();
            colItem = new DataGridViewTextBoxColumn();
            colValue = new DataGridViewTextBoxColumn();
            colJudge = new DataGridViewTextBoxColumn();
            grpDevices.SuspendLayout();
            grpCamera.SuspendLayout();
            grpPlc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            grpResult.SuspendLayout();
            grpLog.SuspendLayout();
            grpDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecord).BeginInit();
            SuspendLayout();
            //
            // grpDevices
            //
            grpDevices.BackColor = Color.FromArgb(30, 41, 59);
            grpDevices.Controls.Add(grpCamera);
            grpDevices.Controls.Add(grpPlc);
            grpDevices.Controls.Add(lblFlowHint);
            grpDevices.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold);
            grpDevices.ForeColor = Color.FromArgb(226, 232, 240);
            grpDevices.Location = new Point(12, 12);
            grpDevices.Name = "grpDevices";
            grpDevices.Size = new Size(216, 566);
            grpDevices.TabIndex = 0;
            grpDevices.TabStop = false;
            grpDevices.Text = "设备控制";
            //
            // grpCamera
            //
            grpCamera.BackColor = Color.FromArgb(15, 23, 42);
            grpCamera.Controls.Add(btnConnectCamera);
            grpCamera.Controls.Add(btnDisconnectCamera);
            grpCamera.Controls.Add(lblCameraStatus);
            grpCamera.Controls.Add(lblCameraHint);
            grpCamera.Font = new Font("Microsoft YaHei UI", 9.5F, FontStyle.Bold);
            grpCamera.ForeColor = Color.FromArgb(125, 211, 252);
            grpCamera.Location = new Point(12, 32);
            grpCamera.Name = "grpCamera";
            grpCamera.Size = new Size(192, 150);
            grpCamera.TabIndex = 0;
            grpCamera.TabStop = false;
            grpCamera.Text = "相机 CAMERA";
            //
            // btnConnectCamera
            //
            btnConnectCamera.Location = new Point(12, 34);
            btnConnectCamera.Name = "btnConnectCamera";
            btnConnectCamera.Size = new Size(80, 38);
            btnConnectCamera.TabIndex = 0;
            btnConnectCamera.Text = "连接相机";
            btnConnectCamera.Click += btnConnectCamera_Click;
            //
            // btnDisconnectCamera
            //
            btnDisconnectCamera.Enabled = false;
            btnDisconnectCamera.Location = new Point(100, 34);
            btnDisconnectCamera.Name = "btnDisconnectCamera";
            btnDisconnectCamera.Size = new Size(80, 38);
            btnDisconnectCamera.TabIndex = 1;
            btnDisconnectCamera.Text = "断开相机";
            btnDisconnectCamera.Click += btnDisconnectCamera_Click;
            //
            // lblCameraStatus
            //
            lblCameraStatus.BackColor = Color.FromArgb(69, 10, 10);
            lblCameraStatus.Font = new Font("Microsoft YaHei UI", 9.5F, FontStyle.Bold);
            lblCameraStatus.ForeColor = Color.FromArgb(252, 165, 165);
            lblCameraStatus.Location = new Point(12, 84);
            lblCameraStatus.Name = "lblCameraStatus";
            lblCameraStatus.Size = new Size(168, 34);
            lblCameraStatus.TabIndex = 2;
            lblCameraStatus.Text = "● 相机未连接";
            lblCameraStatus.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblCameraHint
            //
            lblCameraHint.Font = new Font("Microsoft YaHei UI", 8.5F);
            lblCameraHint.ForeColor = Color.FromArgb(148, 163, 184);
            lblCameraHint.Location = new Point(12, 122);
            lblCameraHint.Name = "lblCameraHint";
            lblCameraHint.Size = new Size(168, 20);
            lblCameraHint.TabIndex = 3;
            lblCameraHint.Text = "海康 GigE · Mono8 连续取流";
            lblCameraHint.TextAlign = ContentAlignment.MiddleCenter;
            //
            // grpPlc
            //
            grpPlc.BackColor = Color.FromArgb(15, 23, 42);
            grpPlc.Controls.Add(btnConnectPLC);
            grpPlc.Controls.Add(btnDisconnectPLC);
            grpPlc.Controls.Add(btnStart);
            grpPlc.Controls.Add(btnStop);
            grpPlc.Controls.Add(lblPLCStatus);
            grpPlc.Controls.Add(lblPlcAddress);
            grpPlc.Font = new Font("Microsoft YaHei UI", 9.5F, FontStyle.Bold);
            grpPlc.ForeColor = Color.FromArgb(125, 211, 252);
            grpPlc.Location = new Point(12, 196);
            grpPlc.Name = "grpPlc";
            grpPlc.Size = new Size(192, 286);
            grpPlc.TabIndex = 1;
            grpPlc.TabStop = false;
            grpPlc.Text = "PLC S7-1500";
            //
            // btnConnectPLC
            //
            btnConnectPLC.Location = new Point(12, 34);
            btnConnectPLC.Name = "btnConnectPLC";
            btnConnectPLC.Size = new Size(80, 38);
            btnConnectPLC.TabIndex = 0;
            btnConnectPLC.Text = "连接 PLC";
            btnConnectPLC.Click += btnConnectPLC_Click;
            //
            // btnDisconnectPLC
            //
            btnDisconnectPLC.Enabled = false;
            btnDisconnectPLC.Location = new Point(100, 34);
            btnDisconnectPLC.Name = "btnDisconnectPLC";
            btnDisconnectPLC.Size = new Size(80, 38);
            btnDisconnectPLC.TabIndex = 1;
            btnDisconnectPLC.Text = "断开 PLC";
            btnDisconnectPLC.Click += btnDisconnectPLC_Click;
            //
            // btnStart
            //
            btnStart.Enabled = false;
            btnStart.Location = new Point(12, 84);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(80, 38);
            btnStart.TabIndex = 2;
            btnStart.Text = "▶ 启动";
            btnStart.Click += btnStart_Click;
            //
            // btnStop
            //
            btnStop.Enabled = false;
            btnStop.Location = new Point(100, 84);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(80, 38);
            btnStop.TabIndex = 3;
            btnStop.Text = "■ 停止";
            btnStop.Click += btnStop_Click;
            //
            // lblPLCStatus
            //
            lblPLCStatus.BackColor = Color.FromArgb(69, 10, 10);
            lblPLCStatus.Font = new Font("Microsoft YaHei UI", 9.5F, FontStyle.Bold);
            lblPLCStatus.ForeColor = Color.FromArgb(252, 165, 165);
            lblPLCStatus.Location = new Point(12, 134);
            lblPLCStatus.Name = "lblPLCStatus";
            lblPLCStatus.Size = new Size(168, 34);
            lblPLCStatus.TabIndex = 4;
            lblPLCStatus.Text = "● PLC 未连接";
            lblPLCStatus.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblPlcAddress
            //
            lblPlcAddress.Font = new Font("Consolas", 8.5F);
            lblPlcAddress.ForeColor = Color.FromArgb(148, 163, 184);
            lblPlcAddress.Location = new Point(12, 182);
            lblPlcAddress.Name = "lblPlcAddress";
            lblPlcAddress.Size = new Size(168, 92);
            lblPlcAddress.TabIndex = 5;
            lblPlcAddress.TextAlign = ContentAlignment.TopLeft;
            //
            // lblFlowHint
            //
            lblFlowHint.Font = new Font("Microsoft YaHei UI", 8.5F);
            lblFlowHint.ForeColor = Color.FromArgb(148, 163, 184);
            lblFlowHint.Location = new Point(12, 494);
            lblFlowHint.Name = "lblFlowHint";
            lblFlowHint.Size = new Size(192, 58);
            lblFlowHint.TabIndex = 2;
            lblFlowHint.Text = "触发 → 取图 → HALCON 检测\r\n→ 结果回写 PLC → 记录入库";
            lblFlowHint.TextAlign = ContentAlignment.MiddleCenter;
            //
            // picPreview
            //
            picPreview.BackColor = Color.FromArgb(2, 6, 23);
            picPreview.BorderStyle = BorderStyle.FixedSingle;
            picPreview.Location = new Point(240, 12);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(640, 480);
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.TabIndex = 1;
            picPreview.TabStop = false;
            //
            // grpResult
            //
            grpResult.BackColor = Color.FromArgb(30, 41, 59);
            grpResult.Controls.Add(lbResult);
            grpResult.Controls.Add(lbTime);
            grpResult.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold);
            grpResult.ForeColor = Color.FromArgb(226, 232, 240);
            grpResult.Location = new Point(240, 504);
            grpResult.Name = "grpResult";
            grpResult.Size = new Size(640, 74);
            grpResult.TabIndex = 2;
            grpResult.TabStop = false;
            grpResult.Text = "检测结果";
            //
            // lbResult
            //
            lbResult.Font = new Font("Microsoft YaHei UI", 28F, FontStyle.Bold);
            lbResult.ForeColor = Color.FromArgb(148, 163, 184);
            lbResult.Location = new Point(24, 16);
            lbResult.Name = "lbResult";
            lbResult.Size = new Size(180, 46);
            lbResult.TabIndex = 0;
            lbResult.Text = "--";
            lbResult.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lbTime
            //
            lbTime.Font = new Font("Microsoft YaHei UI", 11F);
            lbTime.ForeColor = Color.FromArgb(203, 213, 225);
            lbTime.Location = new Point(220, 26);
            lbTime.Name = "lbTime";
            lbTime.Size = new Size(396, 30);
            lbTime.TabIndex = 1;
            lbTime.TextAlign = ContentAlignment.MiddleLeft;
            //
            // grpLog
            //
            grpLog.BackColor = Color.FromArgb(30, 41, 59);
            grpLog.Controls.Add(txtLog);
            grpLog.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold);
            grpLog.ForeColor = Color.FromArgb(226, 232, 240);
            grpLog.Location = new Point(892, 12);
            grpLog.Name = "grpLog";
            grpLog.Size = new Size(384, 566);
            grpLog.TabIndex = 3;
            grpLog.TabStop = false;
            grpLog.Text = "运行日志";
            //
            // txtLog
            //
            txtLog.BackColor = Color.FromArgb(2, 6, 23);
            txtLog.BorderStyle = BorderStyle.None;
            txtLog.Font = new Font("Consolas", 9F);
            txtLog.ForeColor = Color.FromArgb(167, 243, 208);
            txtLog.Location = new Point(10, 30);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(364, 526);
            txtLog.TabIndex = 0;
            //
            // grpDetail
            //
            grpDetail.BackColor = Color.FromArgb(30, 41, 59);
            grpDetail.Controls.Add(dgvRecord);
            grpDetail.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold);
            grpDetail.ForeColor = Color.FromArgb(226, 232, 240);
            grpDetail.Location = new Point(12, 590);
            grpDetail.Name = "grpDetail";
            grpDetail.Size = new Size(1264, 199);
            grpDetail.TabIndex = 4;
            grpDetail.TabStop = false;
            grpDetail.Text = "检测明细";
            //
            // dgvRecord
            //
            dgvRecord.AllowUserToAddRows = false;
            dgvRecord.AllowUserToDeleteRows = false;
            dgvRecord.AllowUserToResizeRows = false;
            dgvRecord.BackgroundColor = Color.FromArgb(15, 23, 42);
            dgvRecord.BorderStyle = BorderStyle.None;
            dgvRecord.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvRecord.ColumnHeadersHeight = 36;
            dgvRecord.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRecord.Columns.AddRange(new DataGridViewColumn[] { colItem, colValue, colJudge });
            dgvRecord.EnableHeadersVisualStyles = false;
            dgvRecord.GridColor = Color.FromArgb(51, 65, 85);
            dgvRecord.Location = new Point(12, 32);
            dgvRecord.MultiSelect = false;
            dgvRecord.Name = "dgvRecord";
            dgvRecord.ReadOnly = true;
            dgvRecord.RowHeadersVisible = false;
            dgvRecord.RowTemplate.Height = 34;
            dgvRecord.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecord.Size = new Size(1240, 155);
            dgvRecord.TabIndex = 0;
            //
            // colItem
            //
            colItem.HeaderText = "检测项目";
            colItem.Name = "colItem";
            colItem.ReadOnly = true;
            colItem.Width = 240;
            //
            // colValue
            //
            colValue.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colValue.HeaderText = "测量值";
            colValue.Name = "colValue";
            colValue.ReadOnly = true;
            //
            // colJudge
            //
            colJudge.HeaderText = "判定";
            colJudge.Name = "colJudge";
            colJudge.ReadOnly = true;
            colJudge.Width = 180;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(1288, 801);
            Controls.Add(grpDevices);
            Controls.Add(picPreview);
            Controls.Add(grpResult);
            Controls.Add(grpLog);
            Controls.Add(grpDetail);
            Font = new Font("Microsoft YaHei UI", 9.5F);
            ForeColor = Color.FromArgb(226, 232, 240);
            MinimumSize = new Size(1304, 840);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "垫圈视觉检测系统 · Washer Vision Inspection";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            grpDevices.ResumeLayout(false);
            grpCamera.ResumeLayout(false);
            grpPlc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            grpResult.ResumeLayout(false);
            grpLog.ResumeLayout(false);
            grpDetail.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecord).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpDevices;
        private GroupBox grpCamera;
        private Button btnConnectCamera;
        private Button btnDisconnectCamera;
        private Label lblCameraStatus;
        private Label lblCameraHint;
        private GroupBox grpPlc;
        private Button btnConnectPLC;
        private Button btnDisconnectPLC;
        private Button btnStart;
        private Button btnStop;
        private Label lblPLCStatus;
        private Label lblPlcAddress;
        private Label lblFlowHint;
        private PictureBox picPreview;
        private GroupBox grpResult;
        private Label lbResult;
        private Label lbTime;
        private GroupBox grpLog;
        private TextBox txtLog;
        private GroupBox grpDetail;
        private DataGridView dgvRecord;
        private DataGridViewTextBoxColumn colItem;
        private DataGridViewTextBoxColumn colValue;
        private DataGridViewTextBoxColumn colJudge;
    }
}
