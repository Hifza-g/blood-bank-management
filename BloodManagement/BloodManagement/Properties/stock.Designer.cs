namespace BloodManagement.Properties
{
    partial class stock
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(stock));
            dataGridView1 = new DataGridView();
            btnclose = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(36, 79);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(773, 332);
            dataGridView1.TabIndex = 22;
            // 
            // btnclose
            // 
            btnclose.FlatStyle = FlatStyle.Popup;
            btnclose.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnclose.Image = (Image)resources.GetObject("btnclose.Image");
            btnclose.ImageAlign = ContentAlignment.MiddleLeft;
            btnclose.Location = new Point(668, 431);
            btnclose.Name = "btnclose";
            btnclose.Size = new Size(75, 34);
            btnclose.TabIndex = 21;
            btnclose.Text = "close";
            btnclose.UseVisualStyleBackColor = true;
            btnclose.Click += btnclose_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(330, 32);
            label1.Name = "label1";
            label1.Size = new Size(105, 21);
            label1.TabIndex = 18;
            label1.Text = "StockDetails";
            // 
            // stock
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Resources.all_page_background_image;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(844, 501);
            Controls.Add(dataGridView1);
            Controls.Add(btnclose);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "stock";
            Text = "stock";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btnclose;
        private Label label1;
    }
}