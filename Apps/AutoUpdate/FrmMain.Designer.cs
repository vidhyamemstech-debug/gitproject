namespace AutoUpdate
{
    partial class FrmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
			this.components = new System.ComponentModel.Container();
			this.lblSrv = new System.Windows.Forms.Label();
			this.lblLocal = new System.Windows.Forms.Label();
			this.btnUpd = new System.Windows.Forms.Button();
			this.pgBar = new AutoUpdate.CustomProgressBar();
			this.timer1 = new System.Windows.Forms.Timer(this.components);
			this.btnLaunch = new System.Windows.Forms.Button();
			this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
			this.firmwareUpdateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
			this.contextMenuStrip1.SuspendLayout();
			this.SuspendLayout();
			// 
			// lblSrv
			// 
			this.lblSrv.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblSrv.ContextMenuStrip = this.contextMenuStrip1;
			this.lblSrv.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblSrv.Location = new System.Drawing.Point(10, 9);
			this.lblSrv.Name = "lblSrv";
			this.lblSrv.Size = new System.Drawing.Size(274, 46);
			this.lblSrv.TabIndex = 0;
			this.lblSrv.Text = "Server Version";
			this.lblSrv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblLocal
			// 
			this.lblLocal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblLocal.ContextMenuStrip = this.contextMenuStrip1;
			this.lblLocal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblLocal.Location = new System.Drawing.Point(10, 67);
			this.lblLocal.Name = "lblLocal";
			this.lblLocal.Size = new System.Drawing.Size(274, 45);
			this.lblLocal.TabIndex = 0;
			this.lblLocal.Text = "Local Version";
			this.lblLocal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// btnUpd
			// 
			this.btnUpd.ContextMenuStrip = this.contextMenuStrip1;
			this.btnUpd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnUpd.Location = new System.Drawing.Point(290, 9);
			this.btnUpd.Name = "btnUpd";
			this.btnUpd.Size = new System.Drawing.Size(123, 103);
			this.btnUpd.TabIndex = 1;
			this.btnUpd.Text = "Update";
			this.btnUpd.UseVisualStyleBackColor = true;
			this.btnUpd.Click += new System.EventHandler(this.btnUpd_Click);
			// 
			// pgBar
			// 
			this.pgBar.ContextMenuStrip = this.contextMenuStrip1;
			this.pgBar.CustomText = null;
			this.pgBar.Location = new System.Drawing.Point(10, 119);
			this.pgBar.Name = "pgBar";
			this.pgBar.Size = new System.Drawing.Size(274, 36);
			this.pgBar.TabIndex = 0;
			// 
			// timer1
			// 
			this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
			// 
			// btnLaunch
			// 
			this.btnLaunch.ContextMenuStrip = this.contextMenuStrip1;
			this.btnLaunch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLaunch.Location = new System.Drawing.Point(290, 118);
			this.btnLaunch.Name = "btnLaunch";
			this.btnLaunch.Size = new System.Drawing.Size(123, 37);
			this.btnLaunch.TabIndex = 2;
			this.btnLaunch.Text = "Launch";
			this.btnLaunch.UseVisualStyleBackColor = true;
			this.btnLaunch.Click += new System.EventHandler(this.btnLaunch_Click);
			// 
			// contextMenuStrip1
			// 
			this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
			this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.firmwareUpdateToolStripMenuItem});
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new System.Drawing.Size(211, 56);
			// 
			// firmwareUpdateToolStripMenuItem
			// 
			this.firmwareUpdateToolStripMenuItem.Name = "firmwareUpdateToolStripMenuItem";
			this.firmwareUpdateToolStripMenuItem.Size = new System.Drawing.Size(210, 24);
			this.firmwareUpdateToolStripMenuItem.Text = "Firmware Update";
			this.firmwareUpdateToolStripMenuItem.Click += new System.EventHandler(this.firmwareUpdateToolStripMenuItem_Click);
			// 
			// FrmMain
			// 
			this.AcceptButton = this.btnUpd;
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(421, 160);
			this.ContextMenuStrip = this.contextMenuStrip1;
			this.Controls.Add(this.btnLaunch);
			this.Controls.Add(this.pgBar);
			this.Controls.Add(this.btnUpd);
			this.Controls.Add(this.lblLocal);
			this.Controls.Add(this.lblSrv);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.Name = "FrmMain";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "AL ECU Diag Auto Update";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmMain_FormClosing);
			this.Load += new System.EventHandler(this.FrmMain_Load);
			this.contextMenuStrip1.ResumeLayout(false);
			this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblSrv;
        private System.Windows.Forms.Label lblLocal;
        private System.Windows.Forms.Button btnUpd;
        private CustomProgressBar pgBar;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnLaunch;
		private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
		private System.Windows.Forms.ToolStripMenuItem firmwareUpdateToolStripMenuItem;
	}
}

