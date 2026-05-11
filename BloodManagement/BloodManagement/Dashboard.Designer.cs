namespace BloodManagement
{
    partial class Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            label5 = new Label();
            menuStrip1 = new MenuStrip();
            donarToolStripMenuItem = new ToolStripMenuItem();
            addDonarToolStripMenuItem = new ToolStripMenuItem();
            updateDonarToolStripMenuItem = new ToolStripMenuItem();
            allDonarDeatilsToolStripMenuItem = new ToolStripMenuItem();
            stockToolStripMenuItem = new ToolStripMenuItem();
            increaseToolStripMenuItem = new ToolStripMenuItem();
            decreaseToolStripMenuItem = new ToolStripMenuItem();
            detailsToolStripMenuItem = new ToolStripMenuItem();
            deleteDonarToolStripMenuItem = new ToolStripMenuItem();
            deleteDonarToolStripMenuItem1 = new ToolStripMenuItem();
            logOutToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.RosyBrown;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(958, 0);
            label5.Name = "label5";
            label5.Size = new Size(19, 21);
            label5.TabIndex = 13;
            label5.Text = "x";
            label5.TextAlign = ContentAlignment.TopRight;
            label5.Click += label5_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.FromArgb(255, 128, 128);
            menuStrip1.Items.AddRange(new ToolStripItem[] { donarToolStripMenuItem, stockToolStripMenuItem, deleteDonarToolStripMenuItem, logOutToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(978, 58);
            menuStrip1.TabIndex = 14;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // donarToolStripMenuItem
            // 
            donarToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { addDonarToolStripMenuItem, updateDonarToolStripMenuItem, allDonarDeatilsToolStripMenuItem });
            donarToolStripMenuItem.Image = Properties.Resources.Donor;
            donarToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            donarToolStripMenuItem.Name = "donarToolStripMenuItem";
            donarToolStripMenuItem.Size = new Size(101, 54);
            donarToolStripMenuItem.Text = "Donar";
            // 
            // addDonarToolStripMenuItem
            // 
            addDonarToolStripMenuItem.Image = Properties.Resources.Add_new;
            addDonarToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            addDonarToolStripMenuItem.Name = "addDonarToolStripMenuItem";
            addDonarToolStripMenuItem.Size = new Size(184, 26);
            addDonarToolStripMenuItem.Text = "Add Donar";
            addDonarToolStripMenuItem.Click += addDonarToolStripMenuItem_Click;
            // 
            // updateDonarToolStripMenuItem
            // 
            updateDonarToolStripMenuItem.Image = Properties.Resources.Update_details;
            updateDonarToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            updateDonarToolStripMenuItem.Name = "updateDonarToolStripMenuItem";
            updateDonarToolStripMenuItem.Size = new Size(184, 26);
            updateDonarToolStripMenuItem.Text = "Update Donar";
            updateDonarToolStripMenuItem.Click += updateDonarToolStripMenuItem_Click;
            // 
            // allDonarDeatilsToolStripMenuItem
            // 
            allDonarDeatilsToolStripMenuItem.Image = Properties.Resources.Details;
            allDonarDeatilsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            allDonarDeatilsToolStripMenuItem.Name = "allDonarDeatilsToolStripMenuItem";
            allDonarDeatilsToolStripMenuItem.Size = new Size(184, 26);
            allDonarDeatilsToolStripMenuItem.Text = "All Donar Deatils";
            allDonarDeatilsToolStripMenuItem.Click += allDonarDeatilsToolStripMenuItem_Click;
            // 
            // stockToolStripMenuItem
            // 
            stockToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { increaseToolStripMenuItem, decreaseToolStripMenuItem, detailsToolStripMenuItem });
            stockToolStripMenuItem.Image = Properties.Resources.stock;
            stockToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            stockToolStripMenuItem.Name = "stockToolStripMenuItem";
            stockToolStripMenuItem.Size = new Size(98, 54);
            stockToolStripMenuItem.Text = "Stock";
            // 
            // increaseToolStripMenuItem
            // 
            increaseToolStripMenuItem.Image = Properties.Resources.Inc;
            increaseToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            increaseToolStripMenuItem.Name = "increaseToolStripMenuItem";
            increaseToolStripMenuItem.Size = new Size(184, 26);
            increaseToolStripMenuItem.Text = "Increase";
            increaseToolStripMenuItem.Click += increaseToolStripMenuItem_Click;
            // 
            // decreaseToolStripMenuItem
            // 
            decreaseToolStripMenuItem.Image = Properties.Resources.Dec;
            decreaseToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            decreaseToolStripMenuItem.Name = "decreaseToolStripMenuItem";
            decreaseToolStripMenuItem.Size = new Size(184, 26);
            decreaseToolStripMenuItem.Text = "Decrease";
            decreaseToolStripMenuItem.Click += decreaseToolStripMenuItem_Click;
            // 
            // detailsToolStripMenuItem
            // 
            detailsToolStripMenuItem.Image = Properties.Resources.Details1;
            detailsToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            detailsToolStripMenuItem.Name = "detailsToolStripMenuItem";
            detailsToolStripMenuItem.Size = new Size(184, 26);
            detailsToolStripMenuItem.Text = "Details";
            detailsToolStripMenuItem.Click += detailsToolStripMenuItem_Click;
            // 
            // deleteDonarToolStripMenuItem
            // 
            deleteDonarToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { deleteDonarToolStripMenuItem1 });
            deleteDonarToolStripMenuItem.Image = Properties.Resources.delete_donor;
            deleteDonarToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            deleteDonarToolStripMenuItem.Name = "deleteDonarToolStripMenuItem";
            deleteDonarToolStripMenuItem.Size = new Size(137, 54);
            deleteDonarToolStripMenuItem.Text = "Delete Donar";
            // 
            // deleteDonarToolStripMenuItem1
            // 
            deleteDonarToolStripMenuItem1.Image = (Image)resources.GetObject("deleteDonarToolStripMenuItem1.Image");
            deleteDonarToolStripMenuItem1.ImageScaling = ToolStripItemImageScaling.None;
            deleteDonarToolStripMenuItem1.Name = "deleteDonarToolStripMenuItem1";
            deleteDonarToolStripMenuItem1.Size = new Size(184, 26);
            deleteDonarToolStripMenuItem1.Text = "Delete Donar";
            deleteDonarToolStripMenuItem1.Click += deleteDonarToolStripMenuItem1_Click;
            // 
            // logOutToolStripMenuItem
            // 
            logOutToolStripMenuItem.Image = Properties.Resources.Logout;
            logOutToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            logOutToolStripMenuItem.Name = "logOutToolStripMenuItem";
            logOutToolStripMenuItem.Size = new Size(79, 54);
            logOutToolStripMenuItem.Text = "LogOut";
            logOutToolStripMenuItem.Click += logOutToolStripMenuItem_Click;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.login_background_final;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(978, 479);
            Controls.Add(label5);
            Controls.Add(menuStrip1);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            MainMenuStrip = menuStrip1;
            Name = "Dashboard";
            Text = "Dashboard";
            WindowState = FormWindowState.Maximized;
            Load += Dashboard_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem donarToolStripMenuItem;
        private ToolStripMenuItem stockToolStripMenuItem;
        private ToolStripMenuItem deleteDonarToolStripMenuItem;
        private ToolStripMenuItem logOutToolStripMenuItem;
        private ToolStripMenuItem addDonarToolStripMenuItem;
        private ToolStripMenuItem updateDonarToolStripMenuItem;
        private ToolStripMenuItem allDonarDeatilsToolStripMenuItem;
        private ToolStripMenuItem increaseToolStripMenuItem;
        private ToolStripMenuItem decreaseToolStripMenuItem;
        private ToolStripMenuItem detailsToolStripMenuItem;
        private ToolStripMenuItem deleteDonarToolStripMenuItem1;
    }
}