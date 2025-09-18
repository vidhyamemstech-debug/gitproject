namespace AutoUpdate
{
	partial class HwFirmUpdate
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
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.pgBar = new AutoUpdate.CustomProgressBar();
			this.btnGO = new System.Windows.Forms.Button();
			this.lblExVer = new System.Windows.Forms.Label();
			this.lblNewVer = new System.Windows.Forms.Label();
			this.tableLayoutPanel1.SuspendLayout();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(4, 1);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(238, 50);
			this.label1.TabIndex = 0;
			this.label1.Text = "Existing Version";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(4, 52);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(238, 50);
			this.label2.TabIndex = 1;
			this.label2.Text = "New Version";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// tableLayoutPanel1
			// 
			this.tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
			this.tableLayoutPanel1.ColumnCount = 3;
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.00001F));
			this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
			this.tableLayoutPanel1.Controls.Add(this.lblNewVer, 1, 1);
			this.tableLayoutPanel1.Controls.Add(this.lblExVer, 1, 0);
			this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
			this.tableLayoutPanel1.Controls.Add(this.pgBar, 0, 2);
			this.tableLayoutPanel1.Controls.Add(this.btnGO, 2, 2);
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 3;
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
			this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
			this.tableLayoutPanel1.Size = new System.Drawing.Size(644, 149);
			this.tableLayoutPanel1.TabIndex = 2;
			// 
			// pgBar
			// 
			this.tableLayoutPanel1.SetColumnSpan(this.pgBar, 2);
			this.pgBar.CustomText = null;
			this.pgBar.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pgBar.Location = new System.Drawing.Point(4, 106);
			this.pgBar.Name = "pgBar";
			this.pgBar.Size = new System.Drawing.Size(484, 39);
			this.pgBar.TabIndex = 2;
			// 
			// btnGO
			// 
			this.btnGO.Dock = System.Windows.Forms.DockStyle.Fill;
			this.btnGO.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnGO.Location = new System.Drawing.Point(495, 106);
			this.btnGO.Name = "btnGO";
			this.btnGO.Size = new System.Drawing.Size(145, 39);
			this.btnGO.TabIndex = 3;
			this.btnGO.Text = "Update";
			this.btnGO.UseVisualStyleBackColor = true;
			this.btnGO.Click += new System.EventHandler(this.btnGO_Click);
			// 
			// lblExVer
			// 
			this.lblExVer.AutoSize = true;
			this.tableLayoutPanel1.SetColumnSpan(this.lblExVer, 2);
			this.lblExVer.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lblExVer.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblExVer.Location = new System.Drawing.Point(249, 1);
			this.lblExVer.Name = "lblExVer";
			this.lblExVer.Size = new System.Drawing.Size(391, 50);
			this.lblExVer.TabIndex = 4;
			this.lblExVer.Text = "Ver: 0.6, Apr  7 2022 16:42:34";
			this.lblExVer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblNewVer
			// 
			this.lblNewVer.AutoSize = true;
			this.tableLayoutPanel1.SetColumnSpan(this.lblNewVer, 2);
			this.lblNewVer.Dock = System.Windows.Forms.DockStyle.Fill;
			this.lblNewVer.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNewVer.Location = new System.Drawing.Point(249, 52);
			this.lblNewVer.Name = "lblNewVer";
			this.lblNewVer.Size = new System.Drawing.Size(391, 50);
			this.lblNewVer.TabIndex = 6;
			this.lblNewVer.Text = "Ver: 0.7, Apr  8 2022 16:42:34";
			this.lblNewVer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// HwFirmUpdate
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(644, 149);
			this.Controls.Add(this.tableLayoutPanel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.MaximizeBox = false;
			this.Name = "HwFirmUpdate";
			this.Text = "Firmware Update";
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
		private System.Windows.Forms.Label lblNewVer;
		private System.Windows.Forms.Label lblExVer;
		private CustomProgressBar pgBar;
		private System.Windows.Forms.Button btnGO;
	}
}