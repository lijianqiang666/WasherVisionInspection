using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using HaspDemo.Application;
using HaspDemo.Core.Constants;
using HaspDemo.Core.Entities;
using HaspDemo.Core.Enums;
using HaspDemo.Core.Interfaces;

namespace HaspDemo.UI
{
    public partial class MainForm : Form
    {
        // 深色工业风配色（与 Designer 中的底色保持一致）
        private static readonly Color Accent = Color.FromArgb(8, 145, 178);      // 连接类按钮
        private static readonly Color Neutral = Color.FromArgb(51, 65, 85);      // 断开类按钮
        private static readonly Color StartGreen = Color.FromArgb(22, 163, 74);  // 启动
        private static readonly Color StopRed = Color.FromArgb(220, 38, 38);     // 停止
        private static readonly Color DisabledBack = Color.FromArgb(30, 41, 59);
        private static readonly Color DisabledFore = Color.FromArgb(100, 116, 139);
        private static readonly Color OkFore = Color.FromArgb(74, 222, 128);
        private static readonly Color OkBack = Color.FromArgb(5, 46, 22);
        private static readonly Color NgFore = Color.FromArgb(248, 113, 113);
        private static readonly Color NgBack = Color.FromArgb(69, 10, 10);

        private readonly DetectionService _detection = null!;
        private readonly ILogService _log = null!;
        private readonly AppSettings _settings = new AppSettings();

        public MainForm()
        {
            InitializeComponent();
            ApplyTheme();
        }

        public MainForm(DetectionService detection, ILogService log, AppSettings settings) : this()
        {
            _detection = detection;
            _log = log;
            _settings = settings ?? new AppSettings();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblPlcAddress.Text =
                $"触发  {PlcAddress.Trigger}\r\n" +
                $"产品ID {PlcAddress.ProductId}\r\n" +
                $"结果  {PlcAddress.ResultOk}\r\n" +
                $"错误码 {PlcAddress.ErrorCode}";

            if (_detection == null || _log == null)
                return; // 设计器预览时不订阅事件

            _log.OnLog += AppendLog;
            _detection.Camera.StatusChanged += _ => BeginInvoke(new Action(RefreshUI));
            _detection.PLC.StatusChanged += _ => BeginInvoke(new Action(RefreshUI));
            _detection.Camera.FrameArrived += OnFrameArrived;
            _detection.DetectionCompleted += OnDetectionCompleted;

            RefreshUI();
            _log.Info("系统启动完成");
        }

        // ==================== 主题 ====================

        private void ApplyTheme()
        {
            StyleButton(btnConnectCamera, Accent);
            StyleButton(btnConnectPLC, Accent);
            StyleButton(btnDisconnectCamera, Neutral);
            StyleButton(btnDisconnectPLC, Neutral);
            StyleButton(btnStart, StartGreen);
            StyleButton(btnStop, StopRed);
            StyleGrid();
        }

        private static void StyleButton(Button button, Color baseColor)
        {
            button.Tag = baseColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Microsoft YaHei UI", 9.5F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            button.EnabledChanged += (_, _) => RefreshButtonColor(button);
            RefreshButtonColor(button);
        }

        private static void RefreshButtonColor(Button button)
        {
            if (button.Enabled)
            {
                button.BackColor = (Color)button.Tag;
                button.ForeColor = Color.White;
            }
            else
            {
                button.BackColor = DisabledBack;
                button.ForeColor = DisabledFore;
            }
        }

        private void StyleGrid()
        {
            dgvRecord.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.FromArgb(226, 232, 240),
                Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                SelectionBackColor = Color.FromArgb(30, 41, 59),
                SelectionForeColor = Color.FromArgb(226, 232, 240)
            };
            dgvRecord.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.FromArgb(226, 232, 240),
                Font = new Font("Microsoft YaHei UI", 10F),
                SelectionBackColor = Color.FromArgb(14, 116, 144),
                SelectionForeColor = Color.White
            };
            dgvRecord.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.FromArgb(226, 232, 240),
                SelectionBackColor = Color.FromArgb(14, 116, 144),
                SelectionForeColor = Color.White
            };
        }

        // ==================== 状态刷新 ====================

        private void AppendLog(string msg)
        {
            if (txtLog.InvokeRequired)
            {
                BeginInvoke(new Action(() => AppendLog(msg)));
                return;
            }
            txtLog.AppendText(msg + Environment.NewLine);
        }

        /// <summary>所有按钮可用状态与设备状态灯的唯一刷新入口。</summary>
        private void RefreshUI()
        {
            bool cam = _detection.CameraStatus == DeviceStatus.Connected;
            bool plc = _detection.PLCStatus == DeviceStatus.Connected;

            SetStatusLabel(lblCameraStatus, "相机", cam);
            SetStatusLabel(lblPLCStatus, "PLC", plc);

            btnConnectCamera.Enabled = !cam;
            btnDisconnectCamera.Enabled = cam;
            btnConnectPLC.Enabled = !plc;
            btnDisconnectPLC.Enabled = plc;
            btnStart.Enabled = cam && plc && !_detection.IsRunning;
            btnStop.Enabled = _detection.IsRunning;
        }

        private static void SetStatusLabel(Label label, string deviceName, bool connected)
        {
            label.Text = connected ? $"● {deviceName}已连接" : $"● {deviceName}未连接";
            label.ForeColor = connected ? OkFore : NgFore;
            label.BackColor = connected ? OkBack : NgBack;
        }

        // ==================== 图像与结果 ====================

        private void OnFrameArrived(ImageData img)
        {
            if (IsDisposed) return;
            BeginInvoke(new Action(() =>
            {
                picPreview.Image?.Dispose();
                picPreview.Image = ToBitmap(img);
            }));
        }

        /// <summary>Mono8 像素数组转灰度 Bitmap（仅供 UI 显示）。</summary>
        private static Bitmap ToBitmap(ImageData data)
        {
            var bmp = new Bitmap(data.Width, data.Height, PixelFormat.Format8bppIndexed);
            var palette = bmp.Palette;
            for (int i = 0; i < 256; i++)
                palette.Entries[i] = Color.FromArgb(i, i, i);
            bmp.Palette = palette;

            var rect = new Rectangle(0, 0, data.Width, data.Height);
            var bits = bmp.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format8bppIndexed);
            try
            {
                Marshal.Copy(data.Pixels, 0, bits.Scan0, data.Pixels.Length);
            }
            finally
            {
                bmp.UnlockBits(bits);
            }
            return bmp;
        }

        private void OnDetectionCompleted(InspectionResult result, ushort productId, string imagePath)
        {
            if (IsDisposed) return;
            BeginInvoke(new Action(() =>
            {
                bool ok = result.IsAllOk;
                lbResult.Text = ok ? "OK" : "NG";
                lbResult.ForeColor = ok ? OkFore : NgFore;
                grpResult.BackColor = ok ? OkBack : NgBack;
                lbTime.Text = $"ProductID: {productId}    耗时: {result.ElapsedMs:F0} ms";

                dgvRecord.Rows.Clear();
                foreach (var item in result.Items)
                {
                    int row = dgvRecord.Rows.Add(item.Name, item.Value, item.IsOk ? "√ OK" : "× NG");
                    if (!item.IsOk)
                    {
                        dgvRecord.Rows[row].DefaultCellStyle.BackColor = Color.FromArgb(127, 29, 29);
                        dgvRecord.Rows[row].DefaultCellStyle.ForeColor = Color.White;
                    }
                }
            }));
        }

        // ==================== 相机 ====================

        private async void btnConnectCamera_Click(object sender, EventArgs e)
        {
            btnConnectCamera.Enabled = false;
            _log.Info("正在连接相机...");
            try
            {
                await _detection.Camera.ConnectAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "相机连接失败");
                _log.Error("相机连接失败", ex);
            }
            finally
            {
                RefreshUI();
            }
        }

        private async void btnDisconnectCamera_Click(object sender, EventArgs e)
        {
            btnDisconnectCamera.Enabled = false;
            await _detection.Camera.DisconnectAsync();
            _log.Info("相机已断开");
            RefreshUI();
        }

        // ==================== PLC ====================

        private async void btnConnectPLC_Click(object sender, EventArgs e)
        {
            btnConnectPLC.Enabled = false;
            _log.Info($"正在连接 PLC {_settings.PlcIp} rack={_settings.PlcRack} slot={_settings.PlcSlot} ...");
            try
            {
                await _detection.PLC.ConnectAsync(_settings.PlcIp, _settings.PlcRack, _settings.PlcSlot);
                _log.Info("PLC 已连接");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "PLC 连接失败");
                _log.Error("PLC 连接失败", ex);
            }
            finally
            {
                RefreshUI();
            }
        }

        private async void btnDisconnectPLC_Click(object sender, EventArgs e)
        {
            btnDisconnectPLC.Enabled = false;
            await _detection.PLC.DisconnectAsync();
            _log.Info("PLC 已断开");
            RefreshUI();
        }

        // ==================== 检测流程 ====================

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (_detection.CameraStatus != DeviceStatus.Connected)
            {
                MessageBox.Show("请先连接相机");
                return;
            }
            if (_detection.PLCStatus != DeviceStatus.Connected)
            {
                MessageBox.Show("请先连接 PLC");
                return;
            }

            _detection.StartPolling(_settings.PlcIp, _settings.PlcRack, _settings.PlcSlot);
            RefreshUI();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            _detection.StopPolling();
            RefreshUI();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_detection == null) return;
            _detection.StopPolling();
            _ = _detection.Camera.DisconnectAsync();
            _ = _detection.PLC.DisconnectAsync();
        }
    }
}
